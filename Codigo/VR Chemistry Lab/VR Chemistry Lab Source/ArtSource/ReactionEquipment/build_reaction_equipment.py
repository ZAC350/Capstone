"""Build editable, metre-scale reaction props and Unity FBX exports with Blender.
Run: blender --background --python ArtSource/ReactionEquipment/build_reaction_equipment.py
Coordinates in helpers are Unity-style (x, up, depth); converted to Blender Z-up.
No cameras, lights, text, collision meshes or reaction particles are exported.
"""
import bpy
import math
import json
from pathlib import Path
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Assets/ChemistryVRLab/Quizzes/Resources/ReactionModels'
SOURCE = Path(__file__).resolve().parent
OUT.mkdir(parents=True, exist_ok=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)

COLORS = {
    'Ceramic': (.63, .69, .70, 1),
    'Steel': (.28, .36, .39, 1),
    'Graphite': (.055, .075, .09, 1),
    'Teal': (.10, .57, .60, 1),
    'Amber': (.72, .43, .15, 1),
    'Glass': (.46, .68, .72, .09),
}
MATS = {}
for name, color in COLORS.items():
    mat = bpy.data.materials.new('Lab_' + name)
    mat.diffuse_color = color
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get('Principled BSDF')
    bsdf.inputs['Base Color'].default_value = color
    bsdf.inputs['Metallic'].default_value = .55 if name == 'Steel' else .08
    bsdf.inputs['Roughness'].default_value = .32
    if name == 'Glass':
        bsdf.inputs['Alpha'].default_value = .13
        if hasattr(mat, 'surface_render_method'):
            mat.surface_render_method = 'DITHERED'
    MATS[name] = mat

parts = []
assets = {}
stats = {}

def v(p):
    return (p[0], -p[2], p[1])

def finish(obj, name, mat, bevel=0):
    obj.name = name
    obj.data.materials.append(MATS[mat])
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel:
        mod = obj.modifiers.new('Machined edges', 'BEVEL')
        mod.width = bevel
        mod.segments = 2
        bpy.ops.object.modifier_apply(modifier=mod.name)
        normals = obj.modifiers.new('Weighted normals', 'WEIGHTED_NORMAL')
        normals.keep_sharp = True
        bpy.ops.object.modifier_apply(modifier=normals.name)
    parts.append(obj)
    return obj

def box(name, p, size, mat='Steel', bevel=.015):
    bpy.ops.mesh.primitive_cube_add(size=1, location=v(p))
    obj = bpy.context.object
    obj.scale = (size[0], size[2], size[1])
    return finish(obj, name, mat, min(bevel, min(size)*.2))

def lathe(name, profile, mat, segments=40):
    # Profile proceeds around the cross-section; closed profile gives a hollow shell.
    verts = []
    for radius, height in profile:
        for i in range(segments):
            angle = math.tau * i / segments
            verts.append((radius*math.cos(angle), radius*math.sin(angle), height))
    faces = []
    for row in range(len(profile)-1):
        for i in range(segments):
            j = (i+1) % segments
            faces.append((row*segments+i, row*segments+j, (row+1)*segments+j, (row+1)*segments+i))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    for poly in mesh.polygons:
        poly.use_smooth = True
    return finish(obj, name, mat)

def collar(name, y, outer, inner, height, mat):
    return lathe(name, [(inner,y-height/2),(outer-.008,y-height/2),
        (outer,y-height/2+.008),(outer,y+height/2-.008),
        (outer-.008,y+height/2),(inner,y+height/2),(inner,y-height/2)], mat)

def export(name):
    global parts
    # Merge by material to keep imported draw calls and object counts bounded.
    combined = []
    groups = {material.name: [o for o in parts if o.data.materials[0] == material] for material in MATS.values()}
    for material in MATS.values():
        group = groups[material.name]
        if not group:
            continue
        bpy.ops.object.select_all(action='DESELECT')
        for obj in group:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = group[0]
        if len(group) > 1:
            bpy.ops.object.join()
        obj = bpy.context.object
        obj.name = name + '_' + material.name
        bpy.context.scene.cursor.location = (0,0,0)
        bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
        combined.append(obj)
    bpy.ops.object.select_all(action='DESELECT')
    for obj in combined:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = combined[0]
    bpy.ops.export_scene.fbx(filepath=str(OUT/(name+'.fbx')), use_selection=True,
        object_types={'MESH'}, axis_forward='-Z', axis_up='Y',
        apply_unit_scale=True, bake_space_transform=True, bake_anim=False,
        use_mesh_modifiers=True, mesh_smooth_type='FACE', add_leaf_bones=False)
    tris = 0
    for obj in combined:
        obj.data.calc_loop_triangles()
        tris += len(obj.data.loop_triangles)
    stats[name] = {'triangles': tris, 'material_sections': len(combined)}
    assets[name] = combined
    parts = []

# Sealed canister: origin and envelope match the existing grab collider.
lathe('Rounded canister', [(.0,-.23),(.15,-.23),(.188,-.205),(.197,-.17),
    (.197,.12),(.188,.155),(.14,.20),(.092,.23),(.092,.267),(.0,.267)], 'Ceramic', 32)
collar('Shock base', -.207, .204, .17, .045, 'Graphite')
collar('Shoulder band', .147, .191, .15, .028, 'Steel')
lathe('Sealed lid', [(0,.26),(.105,.26),(.121,.274),(.121,.313),(.105,.325),(0,.325)], 'Graphite', 32)
collar('Cap status stripe', .294, .123, .115, .019, 'Teal')
for i in range(12):
    angle = math.tau*i/12
    rib = box('Lid grip', (.121*math.cos(angle), .293, .121*math.sin(angle)), (.013,.038,.013), 'Steel', .003)
for side in (-1, 1):
    box('Inset label surround', (0,0,side*.19), (.407,.285,.046), 'Steel', .025)
    box('Label recess', (0,0,side*.216), (.377,.254,.012), 'Graphite', .012)
    box('Bottle identifier bar', (0,-.16,side*.197), (.19,.015,.012), 'Teal', .003)
export('ReagentCanister')

# Hollow, open-topped vessel. Interior leaves space for existing reaction animation.
lathe('Double wall glass', [(.615,-.565),(.674,-.565),(.685,-.54),(.685,.75),
    (.675,.785),(.65,.785),(.635,.755),(.635,-.51),(.615,-.51),(.615,-.565)], 'Glass', 48)
lathe('Vessel shoe', [(0,-.65),(.66,-.65),(.728,-.625),(.74,-.595),
    (.72,-.562),(.63,-.55),(0,-.55)], 'Graphite', 48)
collar('Lower alloy ring', -.565, .713, .625, .045, 'Steel')
collar('Rolled lip', .775, .706, .634, .045, 'Steel')
collar('Lower identity stripe', -.615, .734, .71, .016, 'Teal')
for side in (-1, 1):
    box('Handle spine', (side*.77,.22,0), (.055,.64,.11), 'Ceramic', .013)
    for y in (-.09,.53):
        box('Handle attachment', (side*.717,y,0), (.15,.065,.11), 'Steel', .012)
export('ReactionVessel')

# Open containment frame: chamfered rails, inset trims, rear service plate, bolts.
box('Machined base', (0,0,0), (1.8,.07,1.3), 'Graphite', .025)
box('Base deck', (0,.044,0), (1.63,.028,1.14), 'Steel', .015)
box('Upper shroud', (0,1.34,0), (1.8,.12,1.3), 'Ceramic', .04)
box('Dark lid inset', (0,1.41,0), (1.56,.022,1.06), 'Graphite', .015)
for x in (-.85,.85):
    for z in (-.6,.6):
        box('Frame column', (x,.67,z), (.075,1.34,.075), 'Steel', .013)
        for y in (.15,1.17):
            box('Column boot', (x,y,z), (.13,.24,.13), 'Ceramic', .018)
        box('Embedded status rail', (x,.68,z-.04), (.016,.72,.009), 'Teal', .002)
for x in (-.55,.55):
    box('Service module', (x,.36,.58), (.26,.52,.13), 'Graphite', .025)
    for i in range(5):
        box('Module vent', (x,.20+i*.06,.505), (.18,.014,.013), 'Steel', .003)
    box('Module indicator', (x,.56,.505), (.1,.025,.015), 'Amber', .004)
for x in (-.74,.74):
    for z in (-.48,.48):
        box('Recessed fastener', (x,.065,z), (.035,.009,.035), 'Graphite', .006)
export('ContainmentFrame')

# Dock collar fits around the existing invisible snapping socket.
collar('Dock rim', .045, .235, .214, .07, 'Steel')
collar('Dock base', .008, .25, .0, .016, 'Graphite')
for x in (-.23,.23):
    box('Guide jaw', (x,.07,0), (.035,.095,.12), 'Ceramic', .008)
box('Dock marker', (0,.025,-.24), (.13,.014,.017), 'Teal', .003)
export('ReagentDock')

# Presentation scene, saved separately from game exports.
layout = {'ReagentCanister':(-2.2, .69, 0), 'ReactionVessel':(0,.65,0),
          'ContainmentFrame':(2.6,.08,0), 'ReagentDock':(-1.1,.09,-1.2)}
for name, objects in assets.items():
    collection = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(collection)
    for obj in objects:
        for old in list(obj.users_collection):
            old.objects.unlink(obj)
        collection.objects.link(obj)
        obj.location = v(layout[name])
        if name == 'ReagentCanister':
            obj.scale = (3,3,3)

floor = box('Preview floor - not exported', (0,-.07,0), (200,.1,200), 'Graphite', .01)
bpy.ops.object.camera_add(location=(6,-10,5.2))
cam = bpy.context.object
cam.name = 'Preview camera - not exported'
direction = Vector((.3,0,.85))-cam.location
cam.rotation_euler = direction.to_track_quat('-Z','Y').to_euler()
cam.data.type = 'ORTHO'
cam.data.ortho_scale = 8.8
bpy.context.scene.camera = cam
for p, power, size in [((1,-4,7),1800,6),((-5,-2,4),1100,4),((4,5,5),2200,5)]:
    bpy.ops.object.light_add(type='AREA',location=p)
    light = bpy.context.object
    light.name = 'Preview light - not exported'
    light.data.energy = power
    light.data.shape = 'DISK'
    light.data.size = size
    light.rotation_euler = (Vector((0,0,.5))-light.location).to_track_quat('-Z','Y').to_euler()
scene = bpy.context.scene
scene.render.engine = 'CYCLES'
scene.cycles.samples = 32
scene.cycles.use_denoising = True
scene.render.resolution_x = 1400
scene.render.resolution_y = 900
scene.render.resolution_percentage = 100
scene.world.color = (.15,.15,.15)
scene.render.image_settings.file_format = 'PNG'
scene.render.filepath = str(SOURCE/'ReactionEquipment-preview.png')
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE/'ReactionEquipment.blend'))
(SOURCE/'mesh-stats.json').write_text(json.dumps(stats,indent=2))
bpy.ops.render.render(write_still=True)
print('REACTION_EQUIPMENT_EXPORT_COMPLETE', json.dumps(stats))
