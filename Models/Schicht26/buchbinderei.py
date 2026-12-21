"""Bound registers for the Sammelstelle and Registratur. Metric. The z axis follows the spine.
Closed cover hinge 44.8 mm over the table. The loose leaf slides up the binding as it turns."""
import sys
from pathlib import Path
src=Path(__file__).resolve().parent
sys.path.insert(0,str(src))
from kit23 import *
for name,h,k in [('leder','53271e',9),('tuch','334944',6),('leim','8c5c37',9),
    ('kattun','80332a',6),('zinn','ada286',3),('leinen','ae935e',6),('aufzug','e9d8ae',5),
    ('bogen','ebdbb3',5),('rille','412a20',9),('faden','ad8353',6),('raster','aeaa8e',5),
    ('karmin','984432',5),('graph','4f4940',5),('buchgold','d4a961',4),('zunge','455d68',6)]:
    newmat(name,h,k)

def block():
    o=Model()
    o.box('leder',(.112,.003,0),(.235,.006,.326),.0025,wear=.64,seg=4)
    o.box('kraft',(.112,.007,0),(.227,.002,.318),.00055)
    o.box('paper',(.112,.0235,0),(.225,.031,.315),.001,wear=.02)
    # Highlight each folded section and vary the cut by a fraction of a millimetre.
    for i in range(19):
        h=.0085+i*.00164
        o.box(('kraft','paper','creamPaper','aufzug')[i%4],(.112,h,0),
            (.225+random.random()*.00193,.00054,.3152+random.random()*.00212),.00016,wear=.035,seg=1)
    o.box('bogen',(.112,.03961,0),(.224,.00114,.316),.00045,wear=.025)
    # Raised ribbed half-leather back with hand-bound end bands at head and foot.
    o.rod('leder',(-.001,.0232,0),Z,.3258,.0228,42,.0012,.58)
    for z in [-.132,-.084,.084,.132]:
        o.rod('rille',(-.001,.0232,z),Z,.0068,.02374,32,.001,.63)
        for t in [-1,1]:o.rod('faden',(-.001,.0232,z+t*.0033),Z,.00084,.02325,30,.00026,.45)
    for s in (-1,1):
        for i in range(15):
            x=.0026*i
            o.rod('leinen' if i%2 else 'tape',(-.009+x,.033,s*.1591),X,.00257,.00312,10,.00034)
    # Blue ruling, the two narrow red lines at the margin, and small printer's register marks.
    for i in range(10):
        o.box('raster',(.124,.040237,.074-i*.0206),(.171,.000106,.00043),0)
    for x in [.034,.036]:o.box('karmin',(x,.040243,-.016),(.00043,.000108,.215),0)
    for s in (-1,1):
        o.box('raster',(.124,.040249,.0806+s*.00105),(.171,.000116,.00048),0)
    o.box('raster',(.124,.040239,-.123),(.171,.000109,.00051),0)
    # Book tape hanging out at the fore-edge, tucked behind the last gathering.
    def tape(u,v):
        x=.067+.013*(u-.5)+.011*v*v
        return x,.0237-.019*v*v,-.148-.057*v+.0033*v*abs(2*u-1)
    patch(o,'zunge',tape,6,16,.013,.057,.00092)
    for u in (.12,.88):seam(o,'faden',lambda v:tape(u,v),.00036,15,5)
    o.finish('Buchblock26',(0,.8,0),True,True)
def cover(name,cloth,pos):
    o=Model()
    o.box('leder',(.112,0,0),(.236,.006,.326),.0026,wear=.64,seg=4)
    o.box(cloth,(.128,.00275,0),(.202,.0013,.320),.00062,wear=.16)
    o.box('leder',(.016,.0024,0),(.047,.0031,.324),.0014,wear=.68)
    o.box('rille',(.03,.00395,0),(.0011,.00038,.315),.0001)
    for i in range(46):
        o.box('faden',(.035,.00408,.00341*(2*i-45)),(.00064,.00036,.0042),.00016,wear=.26,seg=1)
    for s in (-1,1):
        # Angled brass corner plates with peened fixings.
        z=.163*s
        def corner(u,v):
            x=.194+.035*u
            return x,.0044,z-s*(.001+(.009+.026*u)*v)
        patch(o,'bronze' if s>0 else 'brass',corner,4,3,.035,.025,.00085)
        o.screw((.222,.0046,.153*s),Y,.00236,'brass')
        for d in (0,.0024):
            o.box('buchgold',(.128,.00352,s*(.137-d)),(.166-2*d,.00034,.00065),0,wear=.93)
            o.box('buchgold',(.128+s*(.083-d),.00352,0),(.00065,.00034,.274-2*d),0,wear=.95)
    o.box('rille',(.128,.0039,.036),(.149,.0013,.098),.00051)
    o.box('aufzug',(.128,.00468,.036),(.142,.0008,.091),.0003,wear=.07)
    for s in [-1,1]:
        o.box('karmin',(.128,.00515,.036+s*.039),(.131,.000115,.00069),0)
        o.box('karmin',(.128+s*.0655,.00515,.036),(.00069,.000115,.078),0)
    # Inside cover with a lined borrower's pocket, rounded corners and a glued cloth joint.
    o.box('kraft',(.118,-.00318,0),(.21,.00058,.305),.00025)
    o.box('aufzug',(.123,-.0037,.027),(.141,.00052,.165),.00021,rot('Y',-.036))
    o.box('tuch',(.121,-.00422,-.063),(.166,.00074,.118),.00029)
    o.box('leinen',(.121,-.00469,-.011),(.166,.00053,.008),.00022)
    o.box('leinen',(.017,-.00381,0),(.017,.00086,.314),.00032)
    o.finish(name,pos,True,True)

def leaf():
    o=Model()
    # Quads at five millimetre intervals deform around the hinge in the player.
    def page(u,v):
        x=.003+.221*u
        z=.158-.316*v
        dogear=max(0,(u+v-1.865)*7.4)
        return x,.00034+dogear*dogear*.00196+.00018*u**8*sin(tau*v*3.1),z
    patch(o,'bogen',page,44,42,.221,.316,.00068,.015)
    # Separate closed ruled strips, tessellated at the same intervals as the sheet.
    for i in range(10):
        z=.074-i*.0206
        patch(o,'raster',lambda u,v:(.032+.173*u,-.00039,z+.00043*v),34,1,.173,.00043,.000067)
    for x in [.198,.2]:
        patch(o,'karmin',lambda u,v:(x+.00043*u,-.00046,-.123+.205*v),1,38,.00043,.205,.000063)
    for z in [.0806,.0826,-.123]:
        patch(o,'raster',lambda u,v:(.032+.173*u,-.00039,z+.00051*v),34,1,.173,.00051,.000067)
    for z in (.083,.076,.069,-.101,-.109):
        patch(o,'raster',lambda u,v:(.029+.166*u,.00047,z-.0005*v),33,1,.166,.0005,.000066)
    # Folded linen tab projects beyond the fore-edge.
    o.box('zunge',(.220,0,.105),(.028,.0019,.034),.00058,wear=.12)
    o.box('leinen',(.231,0,.105),(.0011,.00207,.033),.0004)
    o.finish('Umschlagblatt26',(0,.84195,0),False,True)
block()
cover('Dienstdecke26','tuch',(0,.8448,0))
cover('Registerdecke26','kattun',(.382,.8448,0))
leaf()
commit('Buchbinderei26')
