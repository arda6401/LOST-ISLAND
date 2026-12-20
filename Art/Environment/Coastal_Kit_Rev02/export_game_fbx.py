import bpy, os
root=r"C:\Projects\LOST ISLAND\Art\Environment\Coastal_Kit_Rev02"
scene=bpy.context.scene
assets=[c for c in bpy.data.collections if c.name.startswith(("ENV_Coast_","ENV_Village_"))]
temp=bpy.data.collections.new("Temporary export")
scene.collection.children.link(temp)
for coll in assets:
    scene.collection.children.link(coll)
    bpy.context.view_layer.update()
    deps=bpy.context.evaluated_depsgraph_get()
    copies=[]
    for ob in coll.all_objects:
        if ob.type!="MESH": continue
        evaluated=ob.evaluated_get(deps)
        data=bpy.data.meshes.new_from_object(evaluated,preserve_all_data_layers=True,depsgraph=deps)
        data.transform(ob.matrix_world)
        cp=bpy.data.objects.new("Export part",data)
        temp.objects.link(cp)
        copies.append(cp)
    scene.collection.children.unlink(coll)
    bpy.ops.object.select_all(action="DESELECT")
    for cp in copies: cp.select_set(True)
    bpy.context.view_layer.objects.active=copies[0]
    bpy.ops.object.join()
    joined=bpy.context.view_layer.objects.active
    joined.name=coll.name
    bpy.ops.export_scene.fbx(filepath=os.path.join(root,"FBX",coll.name+".fbx"),
        use_selection=True,object_types={"MESH"},apply_unit_scale=True,use_mesh_modifiers=False,
        axis_forward="-Z",axis_up="Y",path_mode="COPY",embed_textures=True)
    bpy.data.objects.remove(joined,do_unlink=True)
    for data in list(bpy.data.meshes):
        if data.users==0: bpy.data.meshes.remove(data)
bpy.data.collections.remove(temp)
print("Game FBX exports:",len(assets))
