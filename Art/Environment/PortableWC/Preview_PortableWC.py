import bpy
from mathutils import Vector
s=bpy.context.scene
for ob in list(s.objects):
    bpy.data.objects.remove(ob,do_unlink=True)
with bpy.data.libraries.load(r"C:\Projects\LOST ISLAND\Art\Environment\PortableWC\ENV_Coast_PortableWC.blend") as (src,dst):
    dst.collections=["ENV_Coast_PortableWC"]
s.collection.children.link(dst.collections[0])
data=bpy.data.cameras.new("Preview")
cam=bpy.data.objects.new("Preview",data);s.collection.objects.link(cam)
cam.location=(-4,-6,4.2)
cam.rotation_euler=(Vector((0,0,1.35))-cam.location).to_track_quat("-Z","Y").to_euler()
data.type="ORTHO";data.ortho_scale=3.8;s.camera=cam
s.render.engine="BLENDER_WORKBENCH"
s.display.shading.light="STUDIO";s.display.shading.color_type="MATERIAL"
s.display.shading.show_shadows=True;s.display.shading.show_cavity=True
s.display.shading.background_type="VIEWPORT";s.display.shading.background_color=(.72,.76,.78)
s.render.resolution_x=800;s.render.resolution_y=800;s.render.resolution_percentage=100
s.render.image_settings.file_format="PNG"
s.render.filepath=r"C:\Projects\LOST ISLAND\Art\Environment\PortableWC\PortableWC_Preview.png"
bpy.ops.render.render(write_still=True)
