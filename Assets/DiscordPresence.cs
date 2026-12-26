#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Process = System.Diagnostics.Process;

internal static class DiscordPresence
{
    const string ApplicationId = "1584342419435028482";
    const string Activity = "{\"type\":0,\"state\":\"Investigating Bau 17\"}";
    static CancellationTokenSource lifetime;
    static Task worker;

    [Serializable]
    sealed class Reply
    {
        public string cmd;
        public string evt;
        public string nonce;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Start()
    {
        var args = Environment.GetCommandLineArgs();
        bool automatedSurvey = Array.IndexOf(args, "-surveyQA") >= 0 &&
            Array.IndexOf(args, "-local23") < 0;
        if (Application.isBatchMode || automatedSurvey || Array.IndexOf(args, "-publicPresence") < 0)
            return;

        int pid;
        using (var process = Process.GetCurrentProcess()) pid = process.Id;
        lifetime = new CancellationTokenSource();
        var token = lifetime.Token;
        worker = Task.Run(() => Run(pid, token));
        Application.quitting += Stop;
    }

    static void Stop()
    {
        lifetime.Cancel();
        // Let the background worker clear presence before Windows closes its pipe.
        try { worker.Wait(350); }
        catch (AggregateException) { }
    }

    static async Task Run(int pid, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            for (int i = 0; i < 10 && !token.IsCancellationRequested; i++)
            {
                using (var pipe = new NamedPipeClientStream(".", "discord-ipc-" + i,
                    PipeDirection.InOut, PipeOptions.Asynchronous))
                {
                    bool sent = false;
                    try
                    {
                        await pipe.ConnectAsync(70, token);
                        using (var handshake = CancellationTokenSource.CreateLinkedTokenSource(token))
                        {
                            handshake.CancelAfter(3000);
                            await Send(pipe, 0, Encoding.UTF8.GetBytes("{\"v\":1,\"client_id\":\"" + ApplicationId + "\"}"), handshake.Token);
                            await WaitFor(pipe, null, handshake.Token);
                            string nonce = Guid.NewGuid().ToString("N");
                            await SendActivity(pipe, pid, Activity, nonce, handshake.Token);
                            sent = true;
                            await WaitFor(pipe, nonce, handshake.Token);
                        }
                        Debug.Log("Discord Rich Presence accepted.");
                        // Keep the connection open and respond to pings; reconnect if Discord exits.
                        while (!token.IsCancellationRequested) await Receive(pipe, token);
                    }
                    catch (TimeoutException) { }
                    catch (OperationCanceledException) { }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                    finally
                    {
                        if (sent && token.IsCancellationRequested && pipe.IsConnected)
                        {
                            try
                            {
                                using (var clear = new CancellationTokenSource(230))
                                {
                                    string nonce = Guid.NewGuid().ToString("N");
                                    await SendActivity(pipe, pid, "null", nonce, clear.Token);
                                    await WaitFor(pipe, nonce, clear.Token);
                                    Debug.Log("Discord Rich Presence cleared.");
                                }
                            }
                            catch (IOException) { }
                            catch (OperationCanceledException) { }
                        }
                    }
                    if (sent) break;
                }
            }

            try { await Task.Delay(TimeSpan.FromSeconds(10), token); }
            catch (OperationCanceledException) { return; }
        }
    }

    static Task SendActivity(Stream pipe, int pid, string activity, string nonce, CancellationToken token)
    {
        string json = "{\"cmd\":\"SET_ACTIVITY\",\"nonce\":\"" + nonce + "\",\"args\":{\"pid\":" +
            pid.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",\"activity\":" + activity + "}}";
        return Send(pipe, 1, Encoding.UTF8.GetBytes(json), token);
    }

    static async Task WaitFor(Stream pipe, string nonce, CancellationToken token)
    {
        while (true)
        {
            var json = await Receive(pipe, token);
            if (json == null) continue;
            Reply reply;
            try { reply = JsonUtility.FromJson<Reply>(json); }
            catch (ArgumentException) { throw new IOException("Malformed Discord RPC response."); }
            if (reply == null) continue;
            if (reply.evt == "ERROR" && (nonce == null || reply.nonce == nonce))
                throw new IOException("Discord rejected the RPC request.");
            if (nonce == null ? reply.cmd == "DISPATCH" && reply.evt == "READY" :
                reply.cmd == "SET_ACTIVITY" && reply.nonce == nonce) return;
        }
    }

    static async Task<string> Receive(Stream pipe, CancellationToken token)
    {
        var header = new byte[8];
        await Read(pipe, header, token);
        int opcode = BitConverter.ToInt32(header, 0);
        int length = BitConverter.ToInt32(header, 4);
        if (length < 0 || length > 65536) throw new IOException("Invalid Discord RPC frame length.");
        var payload = new byte[length];
        await Read(pipe, payload, token);
        if (opcode == 2) throw new IOException("Discord closed its RPC connection.");
        if (opcode == 3) await Send(pipe, 4, payload, token);
        return opcode == 1 ? Encoding.UTF8.GetString(payload) : null;
    }

    static async Task Read(Stream pipe, byte[] bytes, CancellationToken token)
    {
        for (int at = 0; at < bytes.Length;)
        {
            int read = await pipe.ReadAsync(bytes, at, bytes.Length - at, token);
            if (read == 0) throw new EndOfStreamException();
            at += read;
        }
    }

    static Task Send(Stream pipe, int opcode, byte[] payload, CancellationToken token)
    {
        var frame = new byte[8 + payload.Length];
        Buffer.BlockCopy(BitConverter.GetBytes(opcode), 0, frame, 0, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(payload.Length), 0, frame, 4, 4);
        Buffer.BlockCopy(payload, 0, frame, 8, payload.Length);
        return pipe.WriteAsync(frame, 0, frame.Length, token);
    }
}
#endif
