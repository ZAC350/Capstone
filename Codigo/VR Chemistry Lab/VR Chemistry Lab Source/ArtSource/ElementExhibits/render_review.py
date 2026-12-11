import bpy, math
from pathlib import Path
from mathutils import Vector
P=Path(__file__).resolve().parent
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
for i,symbol in enumerate(['C','K','Ti','Cu','Ar','Bi']):
    for j,kind in enumerate(['Pure','Everyday']):
        with bpy.data.libraries.load(str(P/'Blender'/kind/(symbol+'.blend')),link=False) as (src,dst):dst.objects=src.objects
        offset=Vector(((i%3)*2.6+j*1.05-3.15,(i//3)*2.35,0))
        for o in dst.objects:
            if o is not None and o.type=='MESH':bpy.context.collection.objects.link(o);o.location+=offset
    bpy.ops.object.text_add(location=((i%3)*2.6-2.65,(i//3)*2.35-.65,.02))
    t=bpy.context.object;t.data.body=symbol+'   /   PURE + APPLICATION';t.data.align_x='CENTER';t.data.size=.11
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.035));floor=bpy.context.object
m=bpy.data.materials.new('Backdrop');m.diffuse_color=(.06,.08,.11,1);m.use_nodes=True;m.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(.025,.035,.05,1);m.node_tree.nodes.get('Principled BSDF').inputs['Roughness'].default_value=.65;floor.data.materials.append(m)
bpy.ops.object.camera_add(location=(.1,-9,8.3));cam=bpy.context.object
cam.rotation_euler=(Vector((0,1,.35))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=8.4;bpy.context.scene.camera=cam
for pos,power,size in [((-3,-4,7),1500,5),((5,1,5),1200,4),((0,6,5),1800,3)]:
    bpy.ops.object.light_add(type='AREA',location=pos);o=bpy.context.object;o.data.energy=power;o.data.shape='DISK';o.data.size=size;o.rotation_euler=(Vector((0,1,.3))-o.location).to_track_quat('-Z','Y').to_euler()
s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.samples=20;s.cycles.use_denoising=True;s.render.threads_mode='FIXED';s.render.threads=4
s.world.color=(.2,.2,.2);s.render.resolution_x=1800;s.render.resolution_y=1200;s.render.resolution_percentage=100;s.render.image_settings.file_format='PNG';s.render.filepath=str(P/'model-review.png')
bpy.ops.render.render(write_still=True)
