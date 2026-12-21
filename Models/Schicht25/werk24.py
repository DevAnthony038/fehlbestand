"""Maintenance shop. Local -Z faces the room. Metric bench, vise, parts and fitted relief line."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
newmat('weathered','565f5b',3)
newmat('soot','363a36',3)
newmat('machine','38655f',2)
newmat('hazel','85633c',1)

def bench():
    o=Model()
    for i in range(5):o.box(['oak','end','hazel','oak','walnut'][i],(0,.846,-.328+i*.164),(2.764,.084,.162),.004,grain=0)
    for s in [-1,1]:
        o.box('iron',(s*1.371,.836,0),(.035,.107,.817),.005)
        o.box('green',(0,.751,s*.367),(2.665,.114,.044),.004)
        for a in range(11):o.bolt(((a-5)*.251,.748,.392*s),(0,0,s),.009)
        for x in (-1.196,1.196):
            o.box('field',(x,.413,s*.325),(.092,.793,.074),.005)
            o.box('iron',(x,.017,s*.325),(.168,.034,.142),.004)
            for k in (-1,1):o.bolt((x+.067*k,.033,s*.325),Y,.009)
        o.box('green',(s*1.196,.248,.007),(.082,.069,.691),.004)
        o.beam('weathered',(s*1.196,.284,.315),(s*.56,.722,.315),.056,.032,.003)
        o.box('iron',(s*1.196,.782,0),(.094,.046,.773),.003)
    for j in range(4):o.box('walnut' if j%2 else 'end',(0,.303,-.213+.15*j),(2.299,.041,.148),.003)
    o.box('iron',(0,.272,-.254),(2.472,.047,.044),.003)
    o.box('walnut',(0,.951,.383),(2.692,.137,.049),.005)
    for x in (-1.306,-.434,.434,1.306):o.bolt((x,.947,.355),NZ,.008)
    # Pitting is concentrated on the replaceable striking plate, and along the leading edge.
    o.box('cold',(.687,.891,-.017),(.941,.006,.697),.003)
    for i in range(4):
        for j in range(2):o.screw((.266+i*.281,.8951,-.314+.59*j),Y,.005,'iron')
    for j in range(24):
        x=-.93+random.random()*1.04
        o.box('dark',(x,.885,-.4086),(.009+.028*random.random(),.0016,.001),0,rot('Z',random.uniform(-.07,.06)))
    o.finish('Werkbank24',(0,0,0),True)
    o=Model()
    o.turn('machine',(0,0,0),Y,[(0,.13),(.017,.132),(.027,.123),(.03,.095),(.064,.087),(.083,.066)],32)
    for j in range(4):o.bolt((.105*cos(tau*j/4),.027,.105*sin(tau*j/4)),Y,.011)
    o.ring('iron',(0,.06,0),Y,.019,.082,.101,26)
    o.box('machine',(0,.111,.063),(.125,.107,.223),.023,seg=4)
    o.box('cold',(0,.104,-.032),(.099,.047,.326),.009,seg=3)
    for side,z in [(1,.049),(-1,-.062)]:
        o.box('machine',(0,.145,z),(.124,.127,.067),.019,seg=4)
        o.box('machine',(0,.191,z),(.169,.047,.069),.008)
        o.box('iron',(0,.211,z),(.175,.032,.065),.003)
        o.box('steel',(0,.208,z-.032*side),(.174,.032,.009),.001)
        for x in (-.065,.065):o.screw((x,.211,z+.034*side),(0,0,side),.006)
    o.rod('black',(0,.122,-.158),Z,.161,.027,16)
    o.rod('steel',(0,.122,-.247),Z,.072,.036,24,.005)
    o.rod('iron',(0,.122,-.278),Z,.031,.024,20)
    a=V((.662,.75,0)).normalized();p=V((0,.122,-.244))
    o.rod('steel',p+a*.023,a,.293,.008,16)
    for j in (-1,1):o.rod('cold',p+a*(.023+j*.147),a,.03,.017,16,.005)
    # Captured copper riser. Both jaws meet the outside wall.
    o.ring('copper',(.014,.22,-.0065),X,.402,.015,.019,20,.0012)
    for j in (-1,1):o.ring('bronze',(.014+.195*j,.22,-.0065),X,.027,.015,.026,16,.0015)
    o.finish('Schraubstock24',(.747,.895,-.232),True,True)
    o=Model()
    # Rag, removed flange, gasket and eight studs grouped on the clean end.
    o.ring('weathered',(0,.019,0),Y,.038,.071,.149,36,.002)
    o.ring('cold',(0,.048,0),Y,.034,.069,.086,32,.002)
    for j in range(8):
        v=V((cos(tau*j/8),0,sin(tau*j/8)))
        o.rod('gap',v*.124+V((0,.0382,0)),Y,.0009,.011,14,.00024)
        if j<3:
            o.rod('steel',v*.124+V((0,.066,0)),Y,.057,.007,12)
            o.rod('iron',v*.124+V((0,.046,0)),Y,.012,.014,6)
    o.ring('oxide',(-.332,.003,.026),Y,.005,.089,.147,36,.0011)
    for j in range(8):
        a=tau*j/8
        o.rod('gap',(-.332+.123*cos(a),.0055,.026+.123*sin(a)),Y,.00072,.01,12,.00016)
    for j in range(5):
        d=V((cos(.194*j),0,sin(.194*j)))
        c=V((-.049+j*.059,.013,-.254+.013*cos(j)))
        o.rod('cold',c,d,.09,.007,10)
        o.rod('iron',c+d*.04,d,.016,.014,6)
    o.finish('Dichtungssatz24',(-.343,.889,.066),True,True)

def relief():
    o=Model()
    # One spring relief, not a fourth puzzle wheel. Center is 300 mm from side wall, 560 from end wall.
    for a,b in [(0,.75),(.818,1.30),(1.63,2.25),(2.318,3)]:
        o.tube('machine',(0,a,0),(0,b,0),.059,22,.002)
    def joint(center,axis,r=.113):
        p=V(center);n=V(axis).normalized();a,b,_=axisframe(n)
        o.rod('rubber',p,n,.014,r-.006,24)
        for k in (-1,1):
            o.rod('weathered',p+n*(.018*k),n,.028,r,24,.002)
            o.rod('machine',p+n*(.041*k),n,.024,r*.696,24,.002)
        for j in range(8):
            v=(a*cos(j*tau/8)+b*sin(j*tau/8))*r*.816
            o.rod('steel',p+v,n,.095,.0068,10)
            for s in (-1,1):o.bolt(p+v+n*.032*s,n*s,.011)
    for y in (.784,2.284):joint((0,y,0),Y)
    for y,s in [(.012,1),(2.988,-1)]:
        o.rod('iron',(0,y,0),Y,.024,.145,32,.003)
        o.rod('field',(0,y+s*.03,0),Y,.054,.091,24)
        for j in range(6):o.bolt((.118*cos(j*tau/6),y+s*.012,.118*sin(j*tau/6)),(0,s,0))
    for h in (.376,2.668):
        o.box('iron',(0,h,.284),(.196,.137,.032),.004)
        o.rod('iron',(0,h,.164),Z,.236,.024,16)
        o.ring('black',(0,h,0),Y,.061,.057,.07,24)
        o.ring('steel',(0,h,0),Y,.044,.069,.075,24)
        for x in (-.072,.072):o.bolt((x,h,.266),NZ,.011)
    o.turn('machine',(0,1.46,0),Y,[(-.198,.071),(-.137,.079),(-.105,.12),(-.064,.122),(.043,.123),(.103,.109),(.124,.078),(.199,.074)],28)
    o.rod('machine',(-.311,1.455,0),X,.493,.045,22,.003)
    joint((-.349,1.455,0),X,.091)
    o.rod('black',(-.548,1.455,0),X,.024,.116,28,.002)
    o.rod('iron',(-.521,1.455,0),X,.043,.074,24,.003)
    # Fitted brass bonnet and guarded spindle, no loose valve hovering over the wall.
    o.turn('bronze',(0,1.461,0),NZ,[(.074,.074),(.146,.086),(.153,.092),(.172,.092),(.183,.054),(.264,.047),(.274,.041)],24)
    o.rod('steel',(0,1.461,-.329),Z,.127,.018,16)
    o.rod('bronze',(0,1.461,-.289),Z,.045,.045,6)
    o.box('primer',(0,1.461,-.372),(.284,.034,.036),.009,rot('Z',.43))
    o.rod('cold',(0,1.461,-.397),Z,.023,.029,6)
    o.box('black',(0,1.876,-.074),(.363,.141,.032),.007)
    o.box('cream',(0,1.876,-.094),(.343,.118,.008),.003)
    for s in [-1,1]:o.screw((s*.152,1.876,-.099),NZ,.008)
    o.finish('Ueberdruck24',(-2,0,0),True,True)
bench()
relief()
commit('Schlosserei24')
