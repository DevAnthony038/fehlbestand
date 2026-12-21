"""Portal, horizontal brass furniture, recessed panels and screw-fixed knuckle hinges."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
newmat('eiche','765033',1)
newmat('kamin','503325',1)
newmat('falz','40281e',1)
newmat('loa','57402b',3)
o=Model()
# A close detail of the inside of a panelled staff-room door.
o.box('gap',(0,1.14,.085),(5.32,2.77,.152),.004,wear=.02)
for i in [-1,1]:
    for j in range(9):
        x=i*(.715+j*.196)
        o.box(['eiche','walnut','dark','kamin'][j%4],(x,1.14,.047),(.195,2.706,.084),.004,wear=.174)
        o.box('dark',(x+i*.081,1.14,.005),(.013,2.699,.016),.0025,wear=.223)
    for h in (.168,.956,2.05):
        o.box('dark',(i*1.6,h,-.024),(2.018,.123,.064),.004,wear=.214)
        o.box('kamin',(i*1.6,h+.052,-.057),(2.018,.021,.011),.0026,wear=.311)
        o.box('eiche',(i*1.6,h-.05,-.055),(2.018,.013,.024),.003,wear=.26)
    for j,(d,width,z) in enumerate([(.536,.11,-.043),(.594,.039,-.049),(.629,.038,-.039),(.655,.023,-.026)]):
        o.box(['dark','kamin','eiche','kamin'][j],(i*d,1.194,z),(width,2.5,.1),.006,wear=.301)
    o.box('eiche',(i*.404,1.154,-.031),(.14,2.274,.079),.006,wear=.39)
for h in [.092,.999,1.952,2.207]:
    o.box('dark',(0,h,-.033),(.682,.132,.075),.003,wear=.249)
for y,l in [(1.478,.82),(.545,.777),(2.08,.122)]:
    o.box('kamin',(0,y,-.021),(.672,l,.052),.012,wear=.131)
    for j,(a,b,depth,off) in enumerate([(.329,.016,.018,-.064),(.305,.031,.034,-.066),(.282,.016,.029,-.059),(.265,.022,.021,-.054)]):
        c=['kamin','dark','eiche','kamin'][j]
        for s in (-1,1):
            o.box(c,(s*a,y,off),(b,max(.014,l-(.327-a)*2),depth),.005,wear=.308)
            o.box(c,(0,y+max(.021,l*.5-(.327-a))*s,off),(a*2-b,b,depth),.005,wear=.322)
for h in [.244,1.023,1.817]:
    x=-.481
    o.rod('loa',(x,h,-.115),Y,.178,.017,20,.003)
    for s in (-1,1):
        o.box('loa',(x+.052*s,h,-.094),(.09,.094,.013),.004,wear=.62)
        o.rod('bronze',(x,h+s*.096,-.115),Y,.025,.02,20,.004)
        for k in (-1,1):o.screw((x+.073*s,h+.026*k,-.103),NZ,.007,'brass')
        for d in (-1,1):o.ring('bronze',(x,h+d*.043,-.115),Y,.009,.016,.019)
o.finish('Kanzleituer25',(0,0,0),True)
commit('Kanzleituer25')
