import bpy, math, os
from mathutils import Vector
base=r"C:\Projects\LOST ISLAND\Art\Environment\PortableWC"
os.makedirs(base,exist_ok=True)
col=bpy.data.collections.new("ENV_Coast_PortableWC")
bpy.context.scene.collection.children.link(col)
def mat(name,c):
    m=bpy.data.materials.new(name);m.diffuse_color=(*c,1);m.use_nodes=True
    p=next(n for n in m.node_tree.nodes if n.type=="BSDF_PRINCIPLED")
    p.inputs["Base Color"].default_value=(*c,1);p.inputs["Roughness"].default_value=.76
    return m
blue=mat("WC_Cobalt",(.045,.25,.86))
door=mat("WC_DoorBlue",(.055,.30,.94))
dark=mat("WC_Charcoal",(.13,.14,.19))
roof=mat("WC_StoneWhite",(.90,.84,.87))
trim=mat("WC_Trim",(.65,.62,.70))
white=mat("WC_SignWhite",(.87,.89,.91))
def move(o,name,m):
    for c in list(o.users_collection): c.objects.unlink(o)
    col.objects.link(o);o.name=name;o.data.materials.append(m)
    return o
def box(name,loc,dim,m,bevel=.035):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc)
    o=bpy.context.object;o.scale=dim
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    move(o,name,m)
    if bevel:
        b=o.modifiers.new("Edge bevel","BEVEL");b.width=bevel;b.segments=1
        bpy.ops.object.modifier_apply(modifier=b.name)
    return o
def cyl(name,loc,r,depth,m):
    bpy.ops.mesh.primitive_cylinder_add(vertices=10,radius=r,depth=depth,location=loc)
    return move(bpy.context.object,name,m)
# Front faces toward negative Y
box("Base",(0,0,.10),(1.35,1.38,.20),dark)
for x in (-.58,.58):
    for y in (-.59,.59):box("Foot",(x,y,.13),(.23,.23,.26),dark,.045)
box("Cabin",(0,0,1.25),(1.22,1.24,2.18),blue,.07)
for x in (-.56,.56):
    for y in (-.58,.58):box("CornerPost",(x,y,1.25),(.13,.14,2.17),door,.025)
def arch(name,width,low,shoulder,rise,y,depth,m):
    pts=[(-width/2,low),(width/2,low)]
    for j in range(9):
        a=math.pi*j/8
        pts.append((width/2*math.cos(a),shoulder+rise*math.sin(a)))
    verts=[(x,yy,z) for yy in (y-depth/2,y+depth/2) for x,z in pts]
    n=len(pts);faces=[tuple(range(n-1,-1,-1)),tuple(range(n,2*n))]
    faces += [(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]
    me=bpy.data.meshes.new(name);me.from_pydata(verts,[],faces);me.update()
    o=bpy.data.objects.new(name,me);col.objects.link(o);me.materials.append(m)
arch("Roof",1.42,2.25,2.31,.32,0,1.43,roof)
box("RoofEave",(0,0,2.28),(1.47,1.46,.13),trim)
arch("DoorFrame",1.04,.19,2.03,.25,-.645,.12,roof)
arch("Door",.89,.22,1.99,.20,-.717,.055,door)
box("LowerPanel",(0,-.76,.63),(.62,.045,.49),blue,.065)
box("SignBorder",(0,-.765,1.60),(.51,.05,.56),trim,.045)
box("Sign",(0,-.80,1.60),(.45,.025,.50),blue,.025)
def text(body,loc,size,m):
    cu=bpy.data.curves.new("Lettering","FONT");cu.body=body;cu.size=size;cu.align_x="CENTER";cu.extrude=.001
    o=bpy.data.objects.new("WC_Letters",cu);col.objects.link(o);o.location=loc;o.rotation_euler=(math.pi/2,0,0);cu.materials.append(m)
    bpy.ops.object.select_all(action="DESELECT");o.select_set(True);bpy.context.view_layer.objects.active=o
    bpy.ops.object.convert(target="MESH")
text("WC",(0,-.82,1.66),.23,white)
for x in (-.11,.11):
    o=cyl("PersonHead",(x,-.825,1.58),.035,.012,white);o.rotation_euler.x=math.pi/2
    box("PersonBody",(x,-.83,1.48),(.065,.018,.13),white,.012)
    for dx in (-.021,.021):box("PersonLeg",(x+dx,-.83,1.40),(.024,.018,.07),white,.005)
box("Handle",(.32,-.80,1.15),(.12,.10,.21),dark,.025)
for z in (.55,1.82):box("Hinge",(-.46,-.76,z),(.10,.08,.15),dark,.015)
box("VentInset",(-.623,0,1.83),(.035,.64,.37),dark,.015)
for j in range(4):box("VentSlat",(-.65,0,1.70+j*.085),(.045,.57,.035),trim,.008)
box("SidePanel",(-.625,0,.87),(.045,.74,.80),blue,.055)
cyl("VentStack",(.25,.37,2.65),.10,.30,dark)
cyl("VentCap",(.25,.37,2.82),.14,.09,dark)
bpy.ops.object.select_all(action="DESELECT")
for o in col.objects:o.select_set(True)
bpy.context.view_layer.objects.active=next(iter(col.objects))
bpy.data.libraries.write(os.path.join(base,"ENV_Coast_PortableWC.blend"),{col})
bpy.ops.export_scene.fbx(filepath=os.path.join(base,"ENV_Coast_PortableWC.fbx"),use_selection=True,add_leaf_bones=False)
print("WC saved",len(col.objects))
