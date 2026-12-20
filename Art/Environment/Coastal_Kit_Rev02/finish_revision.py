import bpy, os
root=r"C:\Projects\LOST ISLAND\Art\Environment\Coastal_Kit_Rev02"
scene=bpy.context.scene
coll=bpy.data.collections["ENV_Coast_SandShore"]
ob=next(iter(coll.objects))
for p in ob.data.polygons:
    p.material_index=2 if p.index%5==0 else (1 if p.index%5==1 else 0)
scene.collection.children.link(coll)
bpy.context.view_layer.update()
bpy.ops.object.select_all(action="DESELECT")
ob.select_set(True)
bpy.context.view_layer.objects.active=ob
bpy.ops.export_scene.fbx(filepath=os.path.join(root,"FBX",coll.name+".fbx"),
    use_selection=True,object_types={"MESH"},apply_unit_scale=True,use_mesh_modifiers=True,
    axis_forward="-Z",axis_up="Y",path_mode="COPY",embed_textures=True)
ob.select_set(False)
scene.collection.children.unlink(coll)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(root,"Coastal_Kit_Rev02.blend"))
bpy.ops.render.render(write_still=True)
print("Final sand bands saved")
