import bpy, os
from mathutils import Vector
root=r"C:\Projects\LOST ISLAND\Art\Environment\Coastal_Kit_Rev02\FBX"
for name in sorted(os.listdir(root)):
    if not name.endswith(".fbx"): continue
    before=set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(root,name))
    added=set(bpy.data.objects)-before
    meshes=[o for o in added if o.type=="MESH"]
    assert len(meshes)==1,(name,len(meshes))
    ob=meshes[0]
    assert len(ob.data.polygons)>0,name
    print("OK",name,len(ob.data.polygons),"faces",len(ob.data.materials),"materials")
    for ob in added: bpy.data.objects.remove(ob,do_unlink=True)
