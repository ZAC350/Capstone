"""Blender 5: build all 118 pure samples and 118 application props.
Original assets are retained. Export mesh-only FBX; material names carry the
Unity shader parameters so editor and Android use the same authored surfaces.
Run blender --background --python ArtSource/ElementExhibits/build_elements.py
"""
import bpy, math, json, random, importlib.util, sys
from pathlib import Path
from mathutils import Vector
ROOT=Path(__file__).resolve().parents[2]
SOURCE=Path(__file__).resolve().parent
OUT=ROOT/'Assets/ChemistryVRLab/Resources/ElementExhibits'
OUT.mkdir(parents=True,exist_ok=True)
sys.dont_write_bytecode=True
spec=importlib.util.spec_from_file_location('legacy',ROOT/'Assets/models/scripts/generate_everyday_element_items.py')
legacy=importlib.util.module_from_spec(spec);spec.loader.exec_module(legacy)
MATS={}; stats={}

def mat(name,c,metallic=0,roughness=.38,alpha=1,emission=0):
    rgba=tuple(c[:3])+(alpha,)
    # Encode authored parameters independently of Blender's FBX material conversion.
    code=''.join(f'{round(max(0,min(1,v))*255):02X}' for v in rgba)
    key=f'EX_{code}_{round(metallic*100):03d}_{round(roughness*100):03d}'
    if key in MATS:return MATS[key]
    m=bpy.data.materials.new(key);m.use_nodes=True;m.diffuse_color=rgba
    p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=rgba
    p.inputs['Metallic'].default_value=metallic;p.inputs['Roughness'].default_value=roughness
    p.inputs['Alpha'].default_value=alpha
    MATS[key]=m;return m

def palette():
    return [mat('steel',(.56,.61,.65),.72,.29),mat('dark',(.038,.052,.065),.12,.4),mat('white',(.79,.83,.82),0,.34),mat('teal',(.06,.55,.59),.15,.3),mat('gold',(.83,.55,.16),.75,.23)]

def smooth(o):
    for f in o.data.polygons:f.use_smooth=True
    return o

def bevel(o,w=.025):
    bpy.context.view_layer.objects.active=o
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    m=o.modifiers.new('Edge highlights','BEVEL');m.width=min(w,min(o.dimensions)*.19);m.segments=2
    return o

def box(name,p,s,m,w=.025):
    bpy.ops.mesh.primitive_cube_add(size=1,location=p);o=bpy.context.object;o.name=name;o.dimensions=s
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(m)
    if w:bevel(o,w)
    return o

def sphere(name,p,s,m):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=12,radius=1,location=p)
    o=bpy.context.object;o.name=name;o.scale=(s,s,s) if isinstance(s,(int,float)) else s;o.data.materials.append(m);return smooth(o)

def cyl(name,p,r,h,m,n=32):
    bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=h,location=p)
    o=bpy.context.object;o.name=name;o.data.materials.append(m);bevel(o,.012)
    for f in o.data.polygons:f.use_smooth=len(f.vertices)==4
    return o

def lathe(name,profile,m,n=40):
    verts=[(r*math.cos(i*math.tau/n),r*math.sin(i*math.tau/n),z) for r,z in profile for i in range(n)]
    faces=[(j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i) for j in range(len(profile)-1) for i in range(n)]
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update()
    o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o);o.data.materials.append(m);return smooth(o)

def tube(name,points,r,m):
    curve=bpy.data.curves.new(name,'CURVE');curve.dimensions='3D';curve.resolution_u=1
    curve.bevel_depth=r;curve.bevel_resolution=2
    sp=curve.splines.new('POLY');sp.points.add(len(points)-1)
    for p,co in zip(sp.points,points):p.co=(*co,1)
    o=bpy.data.objects.new(name,curve);bpy.context.collection.objects.link(o);o.data.materials.append(m);return o

def torus(name,p,r,t,m):
    bpy.ops.mesh.primitive_torus_add(major_segments=40,minor_segments=8,location=p,major_radius=r,minor_radius=t)
    o=bpy.context.object;o.name=name;o.data.materials.append(m);return smooth(o)

def rod(name,a,b,r,m):return tube(name,[a,b],r,m)

def text(label,p,size,m):
    bpy.ops.object.text_add(location=p,rotation=(math.pi/2,0,0));o=bpy.context.object;o.name='Mark '+label
    o.data.body=label;o.data.align_x='CENTER';o.data.size=size;o.data.extrude=.0005;o.data.resolution_u=2;o.data.materials.append(m);return o

def glass():return mat('glass',(.64,.82,.88),.05,.15,.16)

def jar(height=1.1,r=.34):
    steel,dark,white,teal,gold=palette()
    lathe('Hollow glass vessel',[(0,0),(r,0),(r,.03),(r,height),(r-.025,height),(r-.025,.05),(0,.05)],glass(),32)
    cyl('Threaded closure',(0,0,height+.065),r+.025,.13,steel)
    for i in range(16):
        a=i*math.tau/16;box('Cap grip',(math.cos(a)*(r+.023),math.sin(a)*(r+.023),height+.06),(.025,.025,.09),dark,.004)
    return height

def label_plate(symbol,title,z=.55,width=.52):
    steel,dark,white,teal,gold=palette();box('Identifier',(0,-.352,z),(width,.018,.3),white,.008)
    text(symbol,(0,-.365,z+.035),.14,dark);text(title,(0,-.365,z-.08),.043,dark)

def research(symbol):
    steel,dark,white,teal,gold=palette()
    box('Sealed research cartridge',(0,0,.48),(.85,.48,.96),steel,.06)
    box('Inset face',(0,-.25,.48),(.72,.025,.76),dark,.018)
    text(symbol,(0,-.27,.59),.22,white);text('RESEARCH',(0,-.27,.43),.08,teal)
    text('REPRESENTATION',(0,-.27,.31),.043,white)
    for x in [-.31,.31]:
        for z in [.18,.78]:sphere('Fastener',(x,-.27,z),.025,gold)
    box('Cartridge lid',(0,0,.99),(.9,.52,.1),dark)

def crystal(name,p,scale,m,seed=0):
    rng=random.Random(seed);n=6;verts=[]
    for z,r in [(0,.65),(.6,1),(1,.65)]:
        for i in range(n):
            a=i*math.tau/n;rr=r*(.8+rng.random()*.3);verts.append((p[0]+math.cos(a)*rr*scale[0],p[1]+math.sin(a)*rr*scale[1],p[2]+z*scale[2]))
    verts.append((p[0]+.15*scale[0],p[1],p[2]+scale[2]*1.27))
    faces=[tuple(range(n-1,-1,-1))]
    for j in range(2):
        for i in range(n):faces.append((j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i))
    for i in range(n):faces.append((12+i,12+(i+1)%n,18))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update();o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o);o.data.materials.append(m)
    return o

def pure(symbol,z):
    steel,dark,white,teal,gold=palette()
    if z>=95 or symbol in {'At','Fr'}:research(symbol);return
    if symbol in {'H','He','N','O','F','Ne','Cl','Ar','Kr','Xe','Rn'}:
        # Actual gas appearance: most colorless; no glowing colored atom clouds.
        jar(1.15,.34);label_plate(symbol,'GAS / SEALED')
        if symbol in {'Cl','F'}:
            color=(.65,.73,.17) if symbol=='Cl' else (.85,.83,.48)
            cyl('Gas tint',(0,0,.56),.30,1.04,mat('gas',color,0,.6,.12))
        return
    if symbol in {'Br','Hg'}:
        jar(.95,.34)
        m=mat('liquid',(.28,.045,.017) if symbol=='Br' else (.68,.72,.75),.0 if symbol=='Br' else .88,.2 if symbol=='Br' else .12)
        lathe('Liquid meniscus',[(0,.05),(.30,.05),(.305,.47),(.29,.455),(0,.455)],m)
        label_plate(symbol,'LIQUID / SEALED',.70);return
    colors={'Cu':(.72,.32,.12),'Au':(.88,.61,.20),'Ag':(.75,.79,.82),'C':(.055,.062,.07),'S':(.86,.69,.035),'P':(.36,.07,.055),'I':(.13,.08,.17),'Si':(.22,.27,.34),'Ge':(.28,.32,.37),'B':(.16,.13,.14),'Se':(.27,.28,.31),'Bi':(.54,.44,.59)}
    color=colors.get(symbol,(.47+(z%5)*.025,.51+(z%4)*.02,.54+(z%3)*.025))
    nonmetal=symbol in {'C','S','P','I','B','Se'}
    sample=mat('specimen',color,0.18 if nonmetal else .75,.5 if nonmetal else .28)
    # Shallow specimen tray, not an oversized presentation pedestal.
    cyl('Specimen dish',(0,0,.035),.62,.07,dark,40);torus('Dish lip',(0,0,.076),.60,.018,steel)
    if symbol=='Bi':
        for j in range(7):
            a=.42-j*.047;h=.13+j*.085
            tint=mat('oxide',[(.52,.30,.42),(.33,.46,.58),(.66,.48,.23)][j%3],.65,.26)
            for x in [-a,a]:box('Hopper crystal',(x,0,h),(.045,a*2,.07),tint,.005)
            for y in [-a,a]:box('Hopper crystal',(0,y,h),(a*2,.045,.07),tint,.005)
    elif symbol in {'S','Si','Ge','B','As','Sb','Te','Se','I'}:
        for i in range(5):
            a=i*2.4;crystal('Crystal facet',(.27*math.cos(a),.24*math.sin(a),.08),(.17,.16,.36+(i%3)*.1),sample,z*10+i)
    elif symbol=='C':
        for i in range(5):
            o=box('Layered graphite',(0,0,.12+i*.075),(.78-i*.05,.58-i*.025,.065),sample,.014);o.rotation_euler.z=.08*i
    else:
        # Tapered cast specimen with edge highlights and two naturally faceted chips.
        verts=[(-.37,-.22,.08),(.37,-.22,.08),(.37,.22,.08),(-.37,.22,.08),(-.29,-.16,.37),(.29,-.16,.37),(.29,.16,.37),(-.29,.16,.37)]
        mesh=bpy.data.meshes.new('Cast specimen');mesh.from_pydata(verts,[],[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)]);mesh.update()
        o=bpy.data.objects.new('Cast metal sample',mesh);bpy.context.collection.objects.link(o);o.data.materials.append(sample);bevel(o,.025)
        for i in range(2):crystal('Metal fracture',(-.25+i*.45,-.36,.09),(.10,.11,.14),sample,z+i)
    if symbol in {'Li','Na','K','Rb','Cs','Ca','Sr','Ba'} or (z>=84):
        lathe('Sealed specimen cover',[(.63,.07),(.63,.78),(.61,.83),(0,.83)],glass(),40)
        torus('Cover seal',(0,0,.08),.63,.023,teal)

# Purpose-built application models. Z is up, -Y is the readable face.
def bulb():
    steel,dark,white,teal,gold=palette()
    lathe('Bulb envelope',[(0,.29),(.18,.29),(.19,.48),(.33,.62),(.43,.82),(.43,1.02),(.32,1.2),(.14,1.29),(0,1.30)],glass())
    cyl('Screw base',(0,0,.20),.18,.26,steel)
    for i in range(5):torus('Thread',(0,0,.10+i*.044),.18,.018,steel)
    cyl('Insulator',(0,0,.055),.14,.05,dark);sphere('Contact',(0,0,.025),(.07,.07,.023),gold)
    for x in [-.12,.12]:rod('Filament support',(x*.3,0,.34),(x,0,.86),.009,steel)
    tube('Coiled filament',[(-.12+i*.24/50,.016*math.cos(i*.9),.86+.016*math.sin(i*.9)) for i in range(51)],.006,gold)

def pencil():
    steel,dark,white,teal,gold=palette();yellow=mat('lacquer',(.87,.53,.04),0,.3);wood=mat('wood',(.64,.40,.19),0,.65)
    cyl('Hexagonal lacquer',(0,0,.70),.105,1.1,yellow,6)
    bpy.ops.mesh.primitive_cone_add(vertices=6,radius1=.105,radius2=0,depth=.3,location=(0,0,1.40));bpy.context.object.data.materials.append(wood)
    bpy.ops.mesh.primitive_cone_add(vertices=12,radius1=.033,radius2=0,depth=.10,location=(0,0,1.51));bpy.context.object.data.materials.append(dark)
    cyl('Ferrule',(0,0,.12),.108,.17,steel)
    for h in [.07,.16]:torus('Ferrule groove',(0,0,h),.109,.007,dark)
    cyl('Eraser',(0,0,.015),.103,.08,mat('eraser',(.65,.24,.24),0,.75))
    text('GRAPHITE',(0,-.096,.38),.055,dark)

def banana():
    yellow=mat('peel',(.88,.66,.07),0,.5);brown=mat('stem',(.19,.105,.035),0,.8)
    verts=[];rings=18;sides=8
    for i in range(rings):
        t=i/(rings-1);a=-1.1+2.2*t;r=.035+.15*math.sin(math.pi*t)**.65
        for j in range(sides):
            b=j*math.tau/sides;verts.append((.78*math.sin(a)+r*math.sin(a)*math.cos(b),r*math.sin(b),.85-.58*math.cos(a)-r*math.cos(a)*math.cos(b)))
    faces=[(i*sides+j,i*sides+(j+1)%sides,(i+1)*sides+(j+1)%sides,(i+1)*sides+j) for i in range(rings-1) for j in range(sides)]
    faces += [tuple(range(sides-1,-1,-1)),tuple((rings-1)*sides+j for j in range(sides))]
    mesh=bpy.data.meshes.new('Continuous banana peel');mesh.from_pydata(verts,[],faces);mesh.update();o=bpy.data.objects.new('Curved banana',mesh);bpy.context.collection.objects.link(o);o.data.materials.append(yellow);smooth(o)
    rod('Stem',(.70,0,.59),(.78,0,.76),.036,brown);sphere('Blossom',(-.70,0,.59),.035,brown)

def glasses():
    steel,dark,white,teal,gold=palette()
    for side in [-1,1]:
        pts=[(side*.35+.29*math.cos(i*math.tau/40),0,.6+.20*math.sin(i*math.tau/40)) for i in range(41)]
        tube('Titanium rim',pts,.016,steel)
        rod('Temple',(side*.64,0,.6),(side*.64,.65,.55),.016,steel)
        tube('Ear tip',[(side*.64,.65,.55),(side*.63,.78,.48),(side*.60,.81,.42)],.022,dark)
    tube('Bridge',[(-.06,0,.63),(0,0,.66),(.06,0,.63)],.016,steel)

def can(tin=False):
    steel,dark,white,teal,gold=palette()
    lathe('Drawn can',[(0,.02),(.32,.02),(.36,.08),(.38,.18),(.38,1.03),(.34,1.12),(.34,1.17),(0,1.17)],steel)
    for h in [.065,1.17]:torus('Rolled seam',(0,0,h),.34,.022,steel)
    if tin:
        for h in [.30,.45,.60,.75,.90]:torus('Can rib',(0,0,h),.38,.01,steel)
    else:
        sleeve=mat('printed teal',(.04,.34,.39),.25,.35)
        lathe('Printed body',[(.381,.23),(.381,.96)],sleeve)
        text('SODA',(0,-.386,.66),.145,white);text('ALUMINIUM',(0,-.386,.48),.05,white)
        sphere('Opening',(.09,0,1.175),(.105,.15,.008),dark)
        tab=torus('Pull tab',(-.07,0,1.19),.095,.024,steel);tab.scale=(.68,1.35,.4)

def bag(fertilizer=False):
    steel,dark,white,teal,gold=palette();color=teal if fertilizer else mat('package',(.74,.25,.06),.1,.4)
    box('Pillow package',(0,0,.65),(.85,.32,1.05),color,.13)
    for h in [.10,1.20]:
        box('Heat seal',(0,0,h),(.9,.10,.09),white,.008)
        for i in range(15):box('Crimp',(-.40+i*.057,-.057,h),(.012,.01,.065),steel,.001)
    box('Front label',(0,-.17,.67),(.64,.015,.5),white,.025)
    text('PLANT' if fertilizer else 'CRISPS',(0,-.19,.76),.12,dark)
    text('NUTRIENTS' if fertilizer else 'FRESH PACK',(0,-.19,.59),.055,dark)

def battery(symbol):
    steel,dark,white,teal,gold=palette()
    if symbol in {'Mn','Ni','Cd'}:
        cyl('Cell',(0,0,.60),.23,1.1,steel);lathe('Printed sleeve',[(.232,.16),(.232,1.02)],dark)
        cyl('Positive terminal',(0,0,1.18),.09,.08,steel);torus('Shoulder',(0,0,1.12),.22,.015,teal)
        text('+',(0,-.242,.93),.16,white);text('CELL',(0,-.242,.54),.10,white)
    elif symbol=='Pb':
        box('Lead battery',(0,0,.43),(1.1,.64,.8),dark,.04);box('Battery lid',(0,0,.85),(1.16,.68,.12),steel)
        for x,m in [(-.38,teal),(.38,mat('red',(.66,.07,.04)))]:cyl('Terminal',(x,0,.97),.07,.13,m)
        box('Label',(0,-.33,.45),(.74,.02,.40),white);text('12 V',(0,-.35,.45),.19,dark)
    else:
        box('Lithium pouch',(0,0,.55),(.74,.14,1.06),steel,.035)
        box('Cell wrapper',(0,-.08,.55),(.68,.025,.94),dark,.025)
        for x in [-.22,.22]:box('Contact tab',(x,0,1.13),(.12,.06,.16),gold,.005)
        text('Li-ion',(0,-.1,.75),.14,white);text('3.7 V',(0,-.1,.55),.09,teal)
        for i in range(6):box('Barcode',(-.2+i*.07,-.10,.30),(.025,.004,.12),white,.001)

def wire():
    steel,dark,white,teal,gold=palette();copper=mat('copper',(.78,.34,.13),.8,.25)
    pts=[(.43*math.cos(i*.13),.43*math.sin(i*.13),.1+i*.0016) for i in range(240)]
    tube('Copper winding',pts,.022,copper)
    tube('Insulated cable',[(-.65,-.2,.1),(-.5,-.4,.16),(0,-.5,.22),(.5,-.4,.3),(.6,0,.42)],.055,teal)
    rod('Exposed conductor',(.6,0,.42),(.6,.25,.48),.03,copper)

def skillet():
    steel,dark,white,teal,gold=palette();iron=mat('cast iron',(.07,.078,.085),.45,.63)
    lathe('Hollow pan',[(0,.07),(.52,.07),(.62,.13),(.66,.28),(.63,.30),(.59,.15),(0,.15)],iron)
    box('Handle',(.96,0,.22),(.75,.15,.08),iron,.04)
    torus('Handle eye',(1.32,0,.22),.07,.025,iron)
    tube('Helper handle',[(-.61,-.19,.22),(-.77,-.17,.22),(-.79,.17,.22),(-.61,.19,.22)],.035,iron)

def chip():
    steel,dark,white,teal,gold=palette();green=mat('PCB',(.035,.22,.12),0,.44)
    box('Substrate',(0,0,.11),(1.1,.95,.10),green,.025);box('Processor package',(0,0,.20),(.65,.62,.14),dark,.025)
    for side in [-1,1]:
        for i in range(10):
            t=-.43+i*.095;box('Contact',(t,side*.52,.09),(.045,.19,.025),gold,.004)
            box('Trace',(t,side*.37,.17),(.012,.13,.005),gold,.001)
    box('Heat spreader',(0,0,.29),(.51,.47,.025),steel,.012)
    for x in [-.44,.44]:
        for y in [-.26,0,.26]:box('SMD',(x,y,.19),(.065,.10,.05),dark,.006)

def vial(symbol):
    jar(.95,.25);steel,dark,white,teal,gold=palette()
    lathe('Sample solution',[(0,.03),(.22,.03),(.22,.4),(0,.4)],mat('solution',(.40,.62,.65),0,.3,.5),24)
    box('Vial label',(0,-.25,.6),(.38,.015,.28),white,.008)
    text(symbol,(0,-.27,.64),.13,dark);text('LAB',(0,-.27,.53),.05,dark)

def optical():
    steel,dark,white,teal,gold=palette()
    cyl('Lens barrel',(0,0,.42),.43,.77,dark)
    for h in [.08,.15,.66,.76]:torus('Focus ring',(0,0,h),.435,.025,steel)
    for i in range(32):
        a=i*math.tau/32;box('Focus grip',(.43*math.cos(a),.43*math.sin(a),.42),(.025,.025,.32),dark,.003)
    sphere('Coated optic',(0,0,.82),(.36,.36,.045),mat('optical coating',(.08,.19,.26),.4,.12))

def display(symbol):
    steel,dark,white,teal,gold=palette()
    box('Display housing',(0,0,.65),(1.1,.10,.8),dark,.045)
    color={'Y':(.65,.04,.03),'Eu':(.65,.04,.03),'Tb':(.05,.60,.14)}.get(symbol,(.06,.35,.46))
    screen=mat('screen',color,.15,.23)
    box('Glass screen',(0,-.06,.65),(1.0,.012,.69),screen,.015)
    for i in range(6):box('Pixel trace',(-.40+i*.16,-.07,.65),(.005,.004,.59),steel,.001)
    box('Stand',(0,.02,.16),(.10,.14,.22),steel);box('Foot',(0,-.02,.045),(.55,.35,.07),dark)

def tool(kind):
    steel,dark,white,teal,gold=palette()
    if kind=='drill':
        cyl('Shank',(0,0,.20),.09,.4,steel)
        for phase in [0,math.pi]:tube('Helical flute',[(.09*math.cos(i*.23+phase),.09*math.sin(i*.23+phase),.4+i*.009) for i in range(90)],.032,steel)
        bpy.ops.mesh.primitive_cone_add(vertices=16,radius1=.10,radius2=0,depth=.13,location=(0,0,1.27));bpy.context.object.data.materials.append(steel)
    else:
        box('Forged wrench',(0,0,.55),(.20,.10,.9),steel,.04)
        tube('Open jaw',[(-.19,0,1.21),(-.23,0,1.04),(-.13,0,.94),(.13,0,.94),(.23,0,1.04),(.19,0,1.21)],.065,steel)
        ring=torus('Box end',(0,0,.12),.15,.06,steel);ring.rotation_euler.x=math.pi/2
        box('Handle inset',(0,-.056,.57),(.09,.012,.48),dark,.012)

def bike():
    steel,dark,white,teal,gold=palette()
    for x in [-.58,.58]:
        o=torus('Tyre',(x,0,.38),.34,.028,dark);o.rotation_euler.x=math.pi/2
        for i in range(12):
            a=i*math.tau/12;rod('Spoke',(x,0,.38),(x+.32*math.cos(a),0,.38+.32*math.sin(a)),.004,steel)
    a=(-.58,0,.38);b=(-.24,0,.86);c=(.04,0,.38);d=(.48,0,.84);e=(.58,0,.38)
    for p,q in [(a,b),(b,c),(c,a),(b,d),(d,c),(d,e)]:rod('Alloy frame',p,q,.023,teal)
    box('Saddle',(-.25,0,.93),(.24,.10,.05),dark);tube('Handlebar',[(.46,0,.88),(.45,0,1.01),(.58,-.12,1.02)],.02,steel)


def technical(symbol):
    steel,dark,white,teal,gold=palette()
    if symbol=='Pu':
        cyl('RTG core',(0,0,.56),.30,1.0,steel)
        for i in range(8):
            a=i*math.tau/8;o=box('Radiator fin',(.35*math.cos(a),.35*math.sin(a),.56),(.35,.025,.92),dark,.006);o.rotation_euler.z=a
        for z in [.08,1.04]:cyl('End plate',(0,0,z),.34,.08,steel)
    elif symbol=='Lu':
        for x in range(4):
            for y in range(4):box('Detector crystal',((x-1.5)*.16,(y-1.5)*.16,.40),(.145,.145,.65),mat('scintillator',(.48,.68,.71),.15,.22),.008)
        box('Detector base',(0,0,.05),(.75,.75,.10),dark)
    elif symbol=='Ir':
        cyl('Threaded shell',(0,0,.25),.15,.32,steel)
        for i in range(7):torus('Screw thread',(0,0,.10+i*.045),.15,.014,steel)
        cyl('Hex nut',(0,0,.46),.21,.16,steel,6)
        cyl('Insulator',(0,0,.77),.12,.47,white)
        for i in range(5):torus('Ceramic rib',(0,0,.66+i*.065),.13,.018,white)
        cyl('Terminal',(0,0,1.08),.065,.16,steel)
        tube('Ground electrode',[(.13,0,.12),(.13,0,.015),(0,0,.015)],.024,steel)
    elif symbol=='Xe':
        box('Flash body',(0,0,.72),(.85,.28,.65),dark,.065)
        box('Reflector',(0,-.15,.77),(.72,.03,.40),steel,.02)
        box('Flash lens',(0,-.172,.77),(.65,.015,.33),white,.015)
        for x in range(12):box('Fresnel ridge',(-.29+x*.053,-.185,.77),(.009,.012,.30),glass(),.002)
        box('Tilt neck',(0,.02,.29),(.22,.22,.25),dark);box('Hot shoe',(0,0,.14),(.32,.28,.05),steel)
    elif symbol=='Re':
        verts=[(-.18,-.05,.1),(.18,-.05,.1),(.18,.05,.1),(-.18,.05,.1),(-.20,-.09,.95),(.15,.06,1.12),(.12,.14,1.12),(-.23,-.01,.95)]
        mesh=bpy.data.meshes.new('Twisted turbine airfoil');mesh.from_pydata(verts,[],[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)]);mesh.update();o=bpy.data.objects.new('Turbine blade',mesh);bpy.context.collection.objects.link(o);o.data.materials.append(steel);bevel(o,.02)
        for h,w in [(.04,.34),(-.02,.28),(-.08,.22)]:box('Fir tree root',(0,0,h),(w,.20,.07),steel,.009)
    else:
        box('Instrument chassis',(0,0,.40),(.95,.65,.65),white,.045)
        box('Control face',(0,-.34,.43),(.82,.025,.48),dark,.025)
        box('Status display',(-.13,-.36,.49),(.42,.015,.23),teal,.008)
        for x in [.17,.31]:sphere('Control knob',(x,-.38,.39),.045,steel)
        for i in range(5):box('Vent',(-.31+i*.13,.334,.4),(.055,.01,.31),dark,.004)
        tube('Optical cable',[(.35,-.35,.25),(.65,-.55,.10),(.72,-.22,.08),(.65,.10,.12)],.025,dark)
        rod('Handpiece',(.65,.10,.12),(.4,.45,.14),.055,steel)

def personal(symbol):
    steel,dark,white,teal,gold=palette()
    if symbol=='F':
        lathe('Toothpaste tube',[(0,.05),(.15,.05),(.18,.18),(.17,.80),(.10,.98),(.065,1.03),(0,1.03)],white,32)
        box('Crimp',(0,0,.08),(.39,.08,.065),steel,.006)
        cyl('Screw cap',(0,0,1.09),.095,.15,teal)
        box('Printed stripe',(0,-.18,.50),(.17,.012,.40),teal,.012)
        text('F',(0,-.196,.48),.17,white)
    elif symbol=='O':
        # Single contoured shell and continuous flexible oxygen tube.
        o=sphere('Mask shell',(0,0,.55),(.32,.18,.43),glass())
        tube('Face seal',[(.31*math.cos(i*math.tau/40),.06,.55+.40*math.sin(i*math.tau/40)) for i in range(41)],.022,teal)
        tube('Head strap',[(-.30,.05,.58),(-.34,.4,.58),(0,.52,.58),(.34,.4,.58),(.30,.05,.58)],.012,dark)
        tube('Oxygen hose',[(0,-.15,.28),(0,-.34,.16),(.30,-.44,.10),(.54,-.25,.10),(.54,.10,.17)],.025,teal)
        for side in [-1,1]:cyl('Vent',(side*.22,-.08,.55),.038,.025,steel,16).rotation_euler.x=math.pi/2
    else:
        box('Milk carton',(0,0,.56),(.64,.48,1.05),white,.018)
        verts=[(-.32,-.24,1.08),(.32,-.24,1.08),(.32,.24,1.08),(-.32,.24,1.08),(-.32,0,1.33),(.32,0,1.33)]
        mesh=bpy.data.meshes.new('Folded gable');mesh.from_pydata(verts,[],[(0,1,5,4),(3,4,5,2),(0,4,3),(1,2,5)]);mesh.update();o=bpy.data.objects.new('Carton gable',mesh);bpy.context.collection.objects.link(o);o.data.materials.append(white)
        box('Fold seam',(0,0,1.35),(.64,.04,.06),teal,.008)
        box('Milk label',(0,-.25,.63),(.56,.015,.65),teal,.015);text('MILK',(0,-.267,.70),.13,white)
        text('CALCIUM',(0,-.267,.49),.055,white)


def finishing_props(symbol):
    steel,dark,white,teal,gold=palette()
    if symbol=='Ag':
        # Double-sided concave bowl, rather than a ball on a stick.
        n=32;verts=[]
        for r,h in [(0,.10),(.65,.14),(1,.24),(.96,.26),(.62,.17),(0,.14)]:
            for i in range(n):a=i*math.tau/n;verts.append((.30+r*.28*math.cos(a),r*.20*math.sin(a),h))
        faces=[(j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i) for j in range(5) for i in range(n)]
        me=bpy.data.meshes.new('Concave spoon');me.from_pydata(verts,[],faces);me.update();o=bpy.data.objects.new('Silver spoon bowl',me);bpy.context.collection.objects.link(o);o.data.materials.append(steel);smooth(o)
        tube('Handle',[(.05,0,.23),(-.15,0,.22),(-.5,0,.18),(-.75,0,.18)],.034,steel)
        sphere('Handle end',(-.75,0,.18),(.09,.05,.025),steel)
    elif symbol=='Zn':
        cyl('Nail shaft',(0,0,.56),.035,.93,steel,20);cyl('Flat nail head',(0,0,1.05),.10,.045,steel,24)
        bpy.ops.mesh.primitive_cone_add(vertices=16,radius1=0,radius2=.035,depth=.17,location=(0,0,.035));bpy.context.object.data.materials.append(steel)
    elif symbol=='Zr':
        box('Knife grip',(-.40,0,.2),(.50,.15,.13),dark,.045)
        verts=[(-.12,-.025,.25),(.65,-.025,.25),(.83,-.025,.13),(-.12,-.025,.08),(-.12,.025,.25),(.65,.025,.25),(.83,.025,.13),(-.12,.025,.08)]
        me=bpy.data.meshes.new('Tapered ceramic blade');me.from_pydata(verts,[],[(0,1,2,3),(4,7,6,5),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)]);me.update();o=bpy.data.objects.new('Ceramic blade',me);bpy.context.collection.objects.link(o);o.data.materials.append(white);bevel(o,.008)
        for x in [-.54,-.30]:sphere('Rivet',(x,-.078,.2),.02,steel)
    elif symbol=='Bi':
        pink=mat('medicine',(.73,.27,.40),0,.36)
        lathe('Medicine bottle',[(0,.02),(.28,.02),(.31,.08),(.31,.77),(.24,.90),(.19,.94),(.19,1.02),(0,1.02)],pink)
        cyl('Child resistant cap',(0,0,1.06),.22,.15,white)
        for i in range(20):a=i*math.tau/20;box('Cap flute',(.218*math.cos(a),.218*math.sin(a),1.06),(.012,.012,.11),steel,.002)
        box('Medicine label',(0,-.312,.49),(.42,.015,.42),white,.02)
        text('Bi',(0,-.33,.55),.16,dark);text('STOMACH RELIEF',(0,-.33,.41),.038,dark)
    elif symbol=='Hg':
        box('Thermometer scale',(0,0,.72),(.25,.06,1.4),white,.07)
        rod('Glass capillary',(0,-.048,.16),(0,-.048,1.31),.022,glass())
        rod('Mercury column',(0,-.075,.16),(0,-.075,.93),.009,steel)
        sphere('Mercury reservoir',(0,-.05,.13),(.055,.025,.06),steel)
        for i in range(17):box('Graduation',(.065,-.036,.28+i*.06),(.06 if i%4==0 else .035,.004,.007),dark,.001)
        text('C',(-.06,-.04,1.20),.06,dark)
    elif symbol=='Br':
        cyl('Film cartridge',(-.35,0,.4),.23,.72,dark)
        for z in [.06,.76]:cyl('Cartridge cap',(-.35,0,z),.25,.045,steel)
        cyl('Spindle',(-.35,0,.83),.06,.10,dark)
        film=mat('film',(.22,.10,.035),0,.4)
        box('Film strip',(.25,-.08,.41),(.85,.018,.5),film,.004)
        for i in range(7):
            for z in [.20,.62]:box('Sprocket hole',(-.08+i*.11,-.092,z),(.045,.004,.05),dark,.003)
        for x in [.02,.29,.56]:box('Exposed frame',(x,-.092,.41),(.23,.005,.27),dark,.003)
    elif symbol in {'Rh','Pd'}:
        body=lathe('Converter shell',[(.13,0),(.13,.16),(.30,.34),(.30,.95),(.13,1.14),(.13,1.3)],steel,32)
        body.rotation_euler.y=math.pi/2
        for x in [.34,.95]:
            o=torus('Weld seam',(x,0,0),.30,.012,dark);o.rotation_euler.y=math.pi/2
        for x in [0,1.3]:
            o=torus('Flange',(x,0,0),.15,.04,steel);o.rotation_euler.y=math.pi/2
    elif symbol in {'Mg','Ce'}:
        cyl('Firesteel',(0,0,.63),.055,.75,steel,24);box('Grip',(0,0,.16),(.19,.15,.32),dark,.045)
        tube('Lanyard',[(-.05,0,.05),(-.27,0,.05),(-.33,0,.26),(-.25,0,.38),(-.13,0,.35)],.012,teal)
        box('Striker',(.26,0,.43),(.13,.025,.52),steel,.01)
    elif symbol=='Cr':
        cyl('Mount',(0,0,.06),.20,.1,steel);cyl('Stem',(0,0,.28),.11,.4,steel)
        tube('Curved spout',[(.32*(1-math.cos(i*math.pi/24)),0,.46+.32*math.sin(i*math.pi/24)) for i in range(25)],.065,steel)
        box('Lever',(0,0,.54),(.40,.06,.04),steel,.015)
    elif symbol in {'Co','Pr'}:
        colored=mat('colored glass',(.025,.12,.65) if symbol=='Co' else (.10,.45,.15),.05,.18,.85)
        if symbol=='Co':torus('Glass bead',(0,0,.30),.23,.12,colored)
        else:lathe('Green drinking glass',[(0,.02),(.30,.02),(.34,.08),(.37,.8),(.34,.8),(.31,.08),(0,.08)],colored)
    elif symbol=='As':
        wood=mat('treated wood',(.39,.23,.10),0,.7);box('Wood specimen',(0,0,.15),(.9,.44,.22),wood,.015)
        for i in range(7):tube('Wood grain',[(-.42,-.18+i*.055,.264),(-.1,-.17+i*.055,.264),(.4,-.18+i*.055,.264)],.003,dark)
        box('Sealed case',(0,0,.20),(1.0,.54,.40),glass(),.02)
    elif symbol=='Ru':
        box('Drive chassis',(0,0,.06),(1.0,.72,.12),dark,.04)
        cyl('Polished platter',(-.13,0,.15),.32,.02,steel);cyl('Spindle',(-.13,0,.18),.09,.05,gold)
        tube('Actuator arm',[(.35,.2,.17),(.24,.02,.18),(.06,-.12,.18)],.027,steel)
        cyl('Pivot',(.35,.2,.15),.08,.06,steel)
    elif symbol=='P':
        box('Matchbox sleeve',(0,0,.12),(.9,.56,.20),mat('card',(.65,.17,.08)),.015)
        box('Drawer',(.16,0,.15),(.82,.48,.16),white,.012)
        for i in range(5):
            x=-.18+i*.12;rod('Match',(x,-.18,.25),(x,.18,.25),.012,mat('wood',(.64,.43,.22)))
            sphere('Match head',(x,.18,.25),.025,mat('head',(.42,.07,.04)))
        box('Striker',(0,-.285,.12),(.73,.015,.10),dark,.003)
    elif symbol=='Sr':
        red=mat('paper',(.65,.06,.035));cyl('Rocket',(0,0,.66),.13,.70,red,24)
        bpy.ops.mesh.primitive_cone_add(vertices=24,radius1=.17,radius2=0,depth=.25,location=(0,0,1.13));bpy.context.object.data.materials.append(red)
        rod('Guide stick',(.10,0,-.2),(.10,0,.65),.016,mat('wood',(.55,.32,.13)))
        tube('Fuse',[(0,0,.3),(-.12,0,.20),(-.16,0,.25)],.012,dark)
    elif symbol=='Ba':
        lathe('Contrast cup',[(0,.02),(.28,.02),(.34,.68),(.32,.68),(.26,.06),(0,.06)],white)
        lathe('Contrast liquid',[(0,.08),(.28,.08),(.30,.5),(0,.5)],mat('contrast',(.74,.72,.67),0,.6))
        text('BaSO4',(0,-.31,.33),.08,dark)
    elif symbol=='Rn':
        box('Radon monitor',(0,0,.43),(.70,.22,.82),white,.08);box('Readout',(0,-.12,.53),(.52,.015,.26),dark,.015)
        text('RADON',(0,-.14,.53),.08,teal)
        for i in range(7):box('Air vent',(-.24+i*.08,-.12,.23),(.025,.015,.14),dark,.004)
    elif symbol=='Sb':
        box('Plastic housing',(0,0,.30),(.80,.54,.55),mat('polymer',(.35,.39,.43)),.05)
        for i in range(6):box('Moulded vent',(-.27+i*.11,-.28,.34),(.045,.012,.25),dark,.006)
        for x in [-.29,.29]:sphere('Fixing',(x,-.28,.10),.022,steel)
    elif symbol=='Th':
        cyl('Lantern base',(0,0,.08),.31,.15,dark);jar(.85,.27)
        lathe('Mantle',[(0,.22),(.12,.22),(.16,.35),(.12,.6),(0,.63)],white,24)
        for side in [-1,1]:rod('Guard',(side*.30,0,.12),(side*.30,0,.95),.018,steel)
        o=torus('Carry loop',(0,0,1.10),.16,.016,steel);o.rotation_euler.x=math.pi/2
    else:return False
    return True

def everyday(symbol,item):
    steel,dark,white,teal,gold=palette()
    if finishing_props(symbol):pass
    elif symbol in {'Pu','Lu','Ir','Xe','Re','Ho','Er','Tm','Yb'}:technical(symbol)
    elif symbol in {'F','O','Ca'}:personal(symbol)
    elif symbol=='H':
        lathe('Continuous water drop',[(0,0),(.20,.05),(.36,.20),(.40,.40),(.34,.60),(.23,.78),(.10,1.0),(0,1.3)],mat('water',(.12,.48,.65),.1,.14,.8))
    elif symbol=='He':
        o=sphere('Latex balloon',(0,0,.92),(.40,.36,.52),mat('latex',(.68,.09,.24),0,.25))
        bpy.ops.mesh.primitive_cone_add(vertices=16,radius1=.055,radius2=.018,depth=.08,location=(0,0,.37));bpy.context.object.data.materials.append(o.data.materials[0])
        tube('Tied string',[(0,0,.34),(.04,0,.22),(-.06,0,.10),(-.10,0,-.10),(.03,0,-.26)],.006,white)
    elif symbol=='C':pencil()
    elif symbol=='K':banana()
    elif symbol=='Ti':glasses()
    elif symbol in {'Li','Mn','Ni','Cd','Pb'}:battery(symbol)
    elif symbol in {'Al','Sn'}:can(symbol=='Sn')
    elif symbol in {'N','S'}:bag(symbol=='S')
    elif symbol in {'Ar','Kr','W'}:bulb()
    elif symbol=='Cu':wire()
    elif symbol=='Fe':skillet()
    elif symbol in {'Si','Hf','Ga','Tl'}:chip()
    elif symbol in {'Ge','La'}:optical()
    elif symbol in {'In','Y','Eu','Tb'}:display(symbol)
    elif symbol=='Sc':bike()
    elif symbol in {'V','Mo'}:tool('drill' if symbol=='Mo' else 'wrench')
    elif 'research' in item or symbol in {'Cf'}:research(symbol)
    elif 'vial' in item:vial(symbol)
    elif symbol=='B':
        lathe('Hollow borosilicate cup',[(0,.02),(.35,.02),(.38,.07),(.38,.85),(.35,.85),(.35,.09),(0,.09)],glass())
        o=torus('Handle',(.40,0,.46),.22,.035,glass());o.rotation_euler.x=math.pi/2
        torus('Rolled rim',(0,0,.85),.365,.018,glass())
    elif symbol in {'Na','I'}:
        jar(.85,.28);cyl('Salt fill',(0,0,.27),.24,.45,white)
        for x in [-.11,0,.11]:sphere('Lid perforation',(x,0,.99),(.017,.017,.003),dark)
        text('SALT',(0,-.287,.62),.10,dark)
    elif symbol=='Ne':
        box('Sign backing',(0,.06,.62),(1.25,.10,.80),dark,.05)
        neon=mat('neon tube',(.95,.18,.035),0,.28)
        for x in [-.42,.04]:tube('Neon tubing',[(x,-.015,.34),(x,-.015,.87),(x+.30,-.015,.34),(x+.30,-.015,.87)],.018,neon)
        for x in [-.45,.45]:rod('Stand',(x,.07,.08),(x,.07,.3),.025,steel)
    elif symbol=='Cl':
        cyl('Pressed pool tablet',(0,0,.17),.46,.26,white)
        box('Score',(0,0,.305),(.75,.012,.006),steel,.001)
    elif symbol in {'Se','Te'}:
        box('Panel frame',(0,0,.12),(1.12,.80,.08),steel,.015);cell=mat('photovoltaic',(.025,.07,.18),.3,.25)
        for x in range(4):
            for y in range(3):box('Solar cell',(-.40+x*.265,-.25+y*.25,.17),(.25,.235,.015),cell,.005)
    elif symbol in {'Nd','Sm','Dy','Nb'}:
        torus('Magnet',(0,0,.30),.32,.13,steel);box('Keeper',(0,0,.06),(.7,.4,.05),dark)
    elif symbol in {'Rb','Cs','Pm','Ra'}:
        box('Instrument',(0,0,.53),(1.0,.38,.88),dark,.06);box('Bezel',(0,-.21,.58),(.88,.035,.54),steel)
        box('Display',(0,-.234,.58),(.77,.01,.43),mat('LCD',(.12,.23,.23)))
        text('12:00:00',(0,-.25,.57),.14,white)
        for x in [-.30,0,.30]:sphere('Control',(x,-.22,.23),.035,teal)
    else:legacy.make_generic(item,symbol)

# Upgrade remaining legacy recipes without their oversized plinths or scene lights.
legacy.mat=mat
legacy.cube=lambda n,p,s,m:box(n,p,s,m)
legacy.cyl=lambda n,p,r,h,m,vertices=32:cyl(n,p,r,h,m,min(vertices,40))
legacy.sphere=lambda n,p,r,m,segments=32:sphere(n,p,r,m)
legacy.torus=torus
legacy.bevel=lambda o,amount=.08,segments=2: o if o.modifiers else bevel(o,amount)
legacy.make_vial=lambda name='vial',glow=False:vial('LAB')
legacy.glass_capsule=lambda name='glass',radius=.4,height=1.2:lathe(name,[(0,0),(radius,0),(radius,height),(radius-.02,height),(radius-.02,.04),(0,.04)],glass(),32)

def export(symbol,kind):
    # Apply geometry, normalize object-only bounds, then combine material batches.
    meshes=[]
    for o in list(bpy.context.scene.objects):
        if o.type not in {'MESH','CURVE','FONT'}:continue
        bpy.ops.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o
        bpy.ops.object.convert(target='MESH');o=bpy.context.object
        for mod in list(o.modifiers):bpy.ops.object.modifier_apply(modifier=mod.name)
        meshes.append(o)
    points=[o.matrix_world@Vector(v) for o in meshes for v in o.bound_box]
    lo=Vector(tuple(min(p[i] for p in points) for i in range(3)));hi=Vector(tuple(max(p[i] for p in points) for i in range(3)))
    center=Vector(((lo.x+hi.x)/2,(lo.y+hi.y)/2,lo.z));scale=1/max(hi-lo)
    for o in meshes:
        o.location=(o.location-center)*scale;o.scale*=scale
        bpy.context.view_layer.objects.active=o;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    groups={}
    for o in meshes:groups.setdefault(o.data.materials[0].name,[]).append(o)
    combined=[]
    for key,objects in groups.items():
        bpy.ops.object.select_all(action='DESELECT')
        for o in objects:o.select_set(True)
        bpy.context.view_layer.objects.active=objects[0]
        if len(objects)>1:bpy.ops.object.join()
        o=bpy.context.object;o.name=kind+'_'+symbol+'_'+key
        bpy.context.scene.cursor.location=(0,0,0);bpy.ops.object.origin_set(type='ORIGIN_CURSOR');combined.append(o)
    bpy.ops.object.select_all(action='DESELECT')
    for o in combined:o.select_set(True)
    bpy.context.view_layer.objects.active=combined[0]
    dest=OUT/kind;dest.mkdir(exist_ok=True)
    bpy.ops.export_scene.fbx(filepath=str(dest/(symbol+'.fbx')),use_selection=True,object_types={'MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_space_transform=True,bake_anim=False,mesh_smooth_type='FACE',add_leaf_bones=False)
    tris=0
    for o in combined:o.data.calc_loop_triangles();tris+=len(o.data.loop_triangles)
    if tris>10000 or len(combined)>5:raise RuntimeError(f'Budget exceeded: {kind}/{symbol}: {tris} triangles, {len(combined)} sections')
    stats[kind+'/'+symbol]={'triangles':tris,'materials':len(combined)}
    # Editable source alongside exports; no Unity .blend importer dependency.
    folder=SOURCE/'Blender'/kind;folder.mkdir(parents=True,exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(folder/(symbol+'.blend')),compress=True)

wanted=set(sys.argv[sys.argv.index('--')+1:]) if '--' in sys.argv else set()
if wanted and (SOURCE/'mesh-stats.json').exists():stats=json.loads((SOURCE/'mesh-stats.json').read_text())
bpy.context.preferences.filepaths.save_version=0
if hasattr(bpy.context.preferences.filepaths,'file_preview_type'):bpy.context.preferences.filepaths.file_preview_type='NONE'
for z,(symbol,name,item,reason) in enumerate(legacy.ELEMENT_ITEMS,1):
    if wanted and symbol not in wanted:continue
    for kind in ['Pure','Everyday']:
        bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
        if kind=='Pure':pure(symbol,z)
        else:everyday(symbol,item)
        export(symbol,kind)
    print('ELEMENT_EXHIBIT_DONE',symbol,flush=True)
(SOURCE/'mesh-stats.json').write_text(json.dumps(stats,indent=2))
print('ELEMENT_EXHIBITS_COMPLETE',len(stats),flush=True)
