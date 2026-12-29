"""Write Import56's exact stream layout to a pristine project's single-submesh Unity 6 template."""
from pathlib import Path
import struct,json,re,hashlib,uuid,sys
root=Path(__file__).resolve().parent
r=root.parents[1]
src=Path(sys.argv[-1])
target=r/'Assets/R19/Mesh'
tpl=src.read_text()
meta=Path(str(src)+'.meta').read_text()
assert 'm_IndexFormat: 1' in tpl and 'm_MeshCompression: 0' in tpl
out=['Mesh\tGUID\tSHA256\tMaterial\tMatGUID\tPivotLocalXYZ_m\tRotationScale']
for p in json.loads((root/'Hof116-mesh.json').read_text())['parts']:
    name='Hof116-'+p['key']
    path=target/(name+'.asset')
    xyz,ns,uv,col,edge,idx=[p[k] for k in ('v','n','uv','c','edge','t')]
    n=len(col)
    data=b''.join(struct.pack('<6f4s4f',*xyz[3*i:3*i+3],*ns[3*i:3*i+3],c.to_bytes(4,'big',signed=True),*uv[2*i:2*i+2],edge[i],1.)for i,c in enumerate(col))
    tris=b''.join(struct.pack('<3I',a,d,b) for a,b,d in zip(*[iter(idx)]*3))
    assert len(tris)==4*len(idx) and len(data)==44*n and max(idx)<n
    box=[(min(xyz[i::3]),max(xyz[i::3]))for i in range(3)]
    def vector(v):return '{'+', '.join(a+': '+format(b,'.9g') for a,b in zip('xyz',v))+'}'
    values={'m_Name':name,'m_VertexCount':n,'vertexCount':n,'indexCount':len(idx),'m_DataSize':len(data),
    'm_Center':vector([(a+b)/2 for a,b in box]),'m_Extent':vector([(b-a)/2 for a,b in box]),
    'm_IndexBuffer':tris.hex(),'_typelessdata':data.hex()}
    body=tpl
    for key,value in values.items():
        body,count=re.subn(r'(?m)^([ ]*)'+key+': .*',lambda m:m[1]+key+': '+str(value),body)
        assert count==(2 if key in ['m_Center','m_Extent'] else 1),key
    path.write_bytes(body.encode('ascii'))
    mp=Path(str(path)+'.meta')
    guid=re.search('guid: (.*)',mp.read_text()).group(1) if mp.is_file() else uuid.uuid4().hex
    mp.write_text(re.sub('guid: .*','guid: '+guid,meta))
    # Read the serialized buffers back. Every emitted attribute is compared against the exporter.
    saved=path.read_text()
    record=bytes.fromhex(re.search('_typelessdata: (.*)',saved).group(1))
    indexes=bytes.fromhex(re.search('m_IndexBuffer: (.*)',saved).group(1))
    for i,rec in enumerate(struct.iter_unpack('<6f4s4f',record)):
        expected=xyz[3*i:3*i+3]+ns[3*i:3*i+3]+uv[2*i:2*i+2]+[edge[i],1]
        assert max(abs(a-b) for a,b in zip(rec[:6]+rec[7:],expected))<3.e-6,(name,i)
        assert rec[6]==col[i].to_bytes(4,'big',signed=True)
    for i,(a,b,c) in enumerate(struct.iter_unpack('<3I',indexes)):
        assert idx[3*i:3*i+3]==[a,c,b]
    sha=hashlib.sha256(path.read_bytes()).hexdigest()
    out.append('\t'.join([path.relative_to(r).as_posix(),guid,sha,'Assets/R19/Materials/Morgen24.mat','5df93dabc4e36034796cf70504eaef98','[0,6.82,0]','identity,1']))
    print(name,guid,n,len(idx)//3)
assert len(out)==2
(r/'Test~/Hof116-Bindung.tsv').write_text('\n'.join(out)+'\n')
