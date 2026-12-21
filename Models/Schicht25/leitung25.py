"""Fitted red return above the centre field, aligned to the archive section."""
import sys
from pathlib import Path
src=Path(__file__).parent
sys.path.insert(0,str(src))
from kit23 import *
newmat('rotlack','a2402b',2)
newmat('gehaeuse','554c42',3)
newmat('zinn','978d78',3)
o=Model()
# Origin on the wall under the ceiling. Exactly 0.24 metres down from ceiling.
pipe=[(-.818,.245,0),(-.818,.157,0)]
for j in range(12):
    a=pi*.5*j/11
    pipe.append((-.691-.127*cos(a),.127-.127*sin(a),0))
pipe.extend([(-.521,0,0),(-.031,0,0)])
o.curve('rotlack',pipe,.0615,32,False,.485)
for h,r,m in [(0,.128,'iron'),(.016,.117,'gehaeuse'),(.029,.086,'rotlack'),(.061,.074,'rotlack')]:
    o.rod(m,(-.818,.228-h,0),Y,.026,r,32,.003,.6)
    o.rod(m,(-.012-h,0,0),X,.026,r,32,.003,.6)
for i in range(8):
    a=tau*i/8
    o.bolt((-.818+.102*cos(a),.198,.102*sin(a)),NY,.0109,'zinn')
    o.bolt((-.042,.102*cos(a),.102*sin(a)),NX,.0109,'zinn')
o.turn('rotlack',(-.374,0,0),X,[(-.09,.061),(-.083,.076),(-.037,.08),(-.03,.099),(-.025,.105),(.026,.105),(.032,.096),(.041,.078),(.082,.074),(.091,.061)],36,.55)
o.ring('iron',(-.374,0,0),X,.008,.102,.107,36,.001,.63)
for i in range(8):
    a=tau*i/8
    y=.092*sin(a);z=.092*cos(a)
    o.rod('gehaeuse',(-.374,y,z),X,.083,.005,12,.0007)
    for s in (-1,1):o.bolt((-.374+.033*s,y,z),(s,0,0),.009,'zinn')
for d in (-.591,-.564,-.177):
    o.ring('cream',(d,0,0),X,.018,.061,.0625,32,.00053,.23)
o.finish('Rueckleitung25',(0,2.76,0),True)
commit('Rueckleitung25')
