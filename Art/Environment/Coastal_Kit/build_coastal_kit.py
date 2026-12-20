import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

ROOT=r"C:\Projects\LOST ISLAND\Art\Environment\Coastal_Kit"
BASE=r"C:\Projects\LOST ISLAND\Art\Environment"
os.makedirs(os.path.join(ROOT,"FBX"),exist_ok=True)
random.seed(42)
scene=bpy.data.scenes.new("LOST ISLAND | Coastal Kit")
bpy.context.window.scene=scene
groups=[]
current=None

def group(name):
    global current
    current=bpy.data.collections.new(name)
    scene.collection.children.link(current)
    groups.append(current)
    return current

def lin(c):
    c=c/255
    return c/12.92 if c<.04045 else ((c+.055)/1.055)**2.4
def material(name,rgb,rough=.72):
    m=bpy.data.materials.new(name)
    m.diffuse_color=tuple(lin(c) for c in rgb)+(1,)
    m.use_nodes=True
    bs=next(n for n in m.node_tree.nodes if n.type=="BSDF_PRINCIPLED")
    bs.inputs["Base Color"].default_value=m.diffuse_color
    bs.inputs["Roughness"].default_value=rough
    return m
wood=[material("Coast | Timber %s"%i,c) for i,c in enumerate([(153,93,49),(170,108,59),(139,82,43)])]
end=material("Coast | Dark timber",(99,59,34))
red=material("Coast | Lighthouse vermilion",(185,53,32),.59)
ivory=material("Coast | Chalk white",(231,220,192))
blue=material("Coast | Painted blue",(48,89,126))
glass=material("Coast | Lantern glass",(67,143,154),.29)
gold=material("Coast | Brass",(183,125,46),.42)
rock=[material("Coast | Rock %s"%i,c) for i,c in enumerate([(117,108,105),(142,128,115),(100,96,99),(155,141,125)])]
sand=[material("Coast | Sand %s"%i,c) for i,c in enumerate([(220,186,125),(230,199,140),(208,174,115)])]
grass=material("Coast | Islet turf",(111,139,58))
asphalt=material("Coast | Asphalt",(76,81,86))
curb=material("Coast | Curb",(159,151,135))

def mesh(name,v,f,mats,mi=None,bev=0):
    data=bpy.data.meshes.new(name+"_Mesh")
    data.from_pydata(v,[],f)
    data.update()
    ob=bpy.data.objects.new(name,data)
    current.objects.link(ob)
    for m in mats: data.materials.append(m)
    if mi:
        for p,i in zip(data.polygons,mi): p.material_index=i
    bm=bmesh.new()
    bm.from_mesh(data)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bm.to_mesh(data)
    bm.free()
    data.update()
    uv=data.uv_layers.new(name="UVMap")
    for p in data.polygons:
        axis=max(range(3),key=lambda i:abs(p.normal[i]))
        for li in p.loop_indices:
            co=data.vertices[data.loops[li].vertex_index].co
            u,w=(co.x,co.y) if axis==2 else ((co.x,co.z) if axis==1 else (co.y,co.z))
            uv.data[li].uv=(u/2,w/2)
    center=sum((p.co for p in data.vertices),Vector())/len(data.vertices)
    for p in data.vertices: p.co-=center
    ob.location=center
    if bev:
        mod=ob.modifiers.new("Edge bevel","BEVEL")
        mod.width=bev
        mod.segments=1
        mod=ob.modifiers.new("Weighted normals","WEIGHTED_NORMAL")
        mod.keep_sharp=True
    return ob

F=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
def box(name,c,d,m,bev=.015):
    x,y,z=c
    a,b,h=(k/2 for k in d)
    v=[(x+i*a,y+j*b,z+k*h) for k in (-1,1) for j in (-1,1) for i in (-1,1)]
    return mesh(name,v,F,[m],bev=bev)

def lathe(name,xy,profile,mats,n=12,band=None):
    x,y=xy
    v=[(x+r*math.cos(2*math.pi*j/n),y+r*math.sin(2*math.pi*j/n),z)
       for z,r in profile for j in range(n)]
    f=[]; ids=[]
    for i in range(len(profile)-1):
        for j in range(n):
            f.append((i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j))
            ids.append(band[i] if band else 0)
    f.extend([tuple(range(n-1,-1,-1)),tuple((len(profile)-1)*n+j for j in range(n))])
    ids.extend([0,0])
    return mesh(name,v,f,mats,ids)

def beam(name,a,b,width,m):
    a,b=Vector(a),Vector(b)
    q=(b-a).to_track_quat("Z","Y")
    mid=(a+b)/2
    h=(b-a).length/2
    t=width/2
    v=[tuple(mid+q@Vector((i*t,j*t,k*h))) for k in (-1,1) for j in (-1,1) for i in (-1,1)]
    return mesh(name,v,F,[m],bev=.008)

def boulder(name,x,y,z,rx,ry,h):
    n=7
    angles=[2*math.pi*i/n+random.uniform(-.10,.10) for i in range(n)]
    v=[]
    for zz,rad in [(0,.83),(.20,1),(.78,.70),(1,.39)]:
        for a in angles:
            r=rad*random.uniform(.86,1.12)
            v.append((x+rx*r*math.cos(a),y+ry*r*math.sin(a),z+h*zz))
    f=[]; ids=[]
    for k in range(3):
        for j in range(n):
            f.append((k*n+j,k*n+(j+1)%n,(k+1)*n+(j+1)%n,(k+1)*n+j))
            ids.append(random.randrange(4))
    f.extend([tuple(range(n-1,-1,-1)),tuple(3*n+j for j in range(n))])
    ids.extend([0,1])
    mesh(name,v,f,rock,ids)

def ring_rail(name,x,y,z,r,thick,m,n=12):
    v=[]
    for zz,rr in [(z-thick/2,r-thick/2),(z-thick/2,r+thick/2),(z+thick/2,r+thick/2),(z+thick/2,r-thick/2)]:
        v.extend((x+rr*math.cos(2*math.pi*j/n),y+rr*math.sin(2*math.pi*j/n),zz) for j in range(n))
    f=[(k*n+j,k*n+(j+1)%n,((k+1)%4)*n+(j+1)%n,((k+1)%4)*n+j) for k in range(4) for j in range(n)]
    mesh(name,v,f,[m])

# 01 Lighthouse and its rocky island.
group("ENV_Coast_Lighthouse")
boulder("Lighthouse_Island",0,0,-.6,3.5,3.1,1.8)
for i in range(9):
    a=2*math.pi*i/9
    boulder("Island_Rock_%02d"%i,2.8*math.cos(a),2.5*math.sin(a),-.55,.85,.78,random.uniform(.85,1.6))
lathe("Island_Turf",(0,0),[(1.08,2.30),(1.30,2.15)],[grass],12)
lathe("Tower_Foot",(0,0),[(1.25,1.02),(1.52,1.02),(1.66,.87)],[ivory])
lathe("Tower_Bands",(0,0),[(1.60,.86),(2.65,.79),(3.62,.72),(4.56,.66),(5.46,.59),(5.72,.59)],
      [ivory,red],12,[0,1,0,1,0])
box("Tower_Door",(0,-.80,2.06),(.42,.13,.78),end)
lathe("Gallery_Deck",(0,0),[(5.58,.60),(5.77,1.02),(5.91,1.02)],[ivory])
for i in range(12):
    a=2*math.pi*i/12
    box("Gallery_Post_%02d"%i,(.91*math.cos(a),.91*math.sin(a),6.13),(.055,.055,.45),end,.005)
ring_rail("Gallery_Rail",0,0,6.34,.91,.065,end)
lathe("Lantern_Plinth",(0,0),[(5.91,.60),(6.05,.60)],[gold])
lathe("Lantern_Panes",(0,0),[(6.05,.52),(6.88,.52)],[glass],8)
for i in range(8):
    a=2*math.pi*i/8
    box("Lantern_Frame_%02d"%i,(.53*math.cos(a),.53*math.sin(a),6.47),(.055,.055,.86),end,.005)
lathe("Lantern_Roof",(0,0),[(6.88,.70),(7.03,.70),(7.34,.50),(7.53,.23),(7.57,.08)],[red],12)
lathe("Lantern_Finial",(0,0),[(7.55,.085),(7.92,.035)],[gold],8)

# Helpers for small buildings.
def roof_gable(name,w,d,z,rise,roofmat):
    for side in (-1,1):
        x=side*w/2
        top=[(0,-d/2,z+rise),(x,-d/2,z),(0,d/2,z+rise),(x,d/2,z)]
        v=[(a,b,c-.12) for a,b,c in top]+top
        mesh(name+"_Slope",v,F,[roofmat],bev=.018)
        for row in range(4):
            for col in range(6):
                xa=side*(w/2)*row/4
                xb=side*(w/2)*(row+1)/4
                ya=-d/2+d*col/6+.012
                yb=-d/2+d*(col+1)/6-.012
                za=z+rise*(1-abs(xa)/(w/2))+.07
                zb=z+rise*(1-abs(xb)/(w/2))+.10
                top=[(xa,ya,za),(xb,ya,zb),(xa,yb,za),(xb,yb,zb)]
                mesh(name+"_Tile",[(a,b,c-.06) for a,b,c in top]+top,F,[roofmat],bev=.008)
def gable_wall(name,w,d,z,rise,m):
    for y in (-d/2,d/2):
        v=[(x,yy,zz) for yy in (y-.07,y+.07) for x,zz in [(-w/2,z),(w/2,z),(0,z+rise)]]
        mesh(name,v,[(0,1,2),(3,5,4),(0,3,4,1),(1,4,5,2),(2,5,3,0)],[m])
def small_hut(name,w=1.55,d=1.75):
    box(name+"_Base",(0,0,.12),(w+.18,d+.18,.24),rock[1])
    box(name+"_Wall",(0,0,1.12),(w,d,1.88),ivory)
    gable_wall(name+"_Gable",w,d,2.06,.70,ivory)
    roof_gable(name+"_Roof",w+.3,d+.3,2.06,.78,red)
    box(name+"_Door",(0,-d/2-.04,.94),(.52,.12,1.45),blue)
    box(name+"_Sill",(0,-d/2-.12,.22),(.70,.28,.12),rock[1])
group("ENV_Coast_ServiceHut")
small_hut("Hut")

# Append the already made house and boat without changing their source files.
def append_collection(path,name):
    existing=bpy.data.collections.get(name)
    if existing:
        coll=bpy.data.collections.new(name+"_Copy")
        for ob in existing.objects:
            coll.objects.link(ob.copy())
        scene.collection.children.link(coll)
        return coll
    with bpy.data.libraries.load(path,link=False) as (src,dst):
        if name not in src.collections: raise RuntimeError("Missing collection "+name)
        dst.collections=[name]
    coll=dst.collections[0]
    scene.collection.children.link(coll)
    return coll
house=append_collection(os.path.join(BASE,"Village","House_A","ENV_Village_House_A.blend"),"ENV_Village_House_A_Asset")
house.name="ENV_Village_BrownRoofCottage"
groups.append(house)
boat=append_collection(os.path.join(BASE,"Coastal","Rowboat","ENV_Coast_Rowboat.blend"),"ENV_Coast_Rowboat_Asset")
boat.name="ENV_Coast_BlueRowboat"
groups.append(boat)

# A warm red-roof cottage uses the same modular house geometry.
redroof=material("Coast | Red roof tiles",(183,69,37))
def variant(src,name,roof):
    global current
    current=group(name)
    for ob in src.objects:
        cp=ob.copy()
        cp.data=ob.data.copy()
        current.objects.link(cp)
        if "Tiles" in ob.name or "Ridge" in ob.name:
            cp.data.materials.clear()
            cp.data.materials.append(roof)
    return current
variant(house,"ENV_Village_RedRoofCottage",redroof)

# Two-storey blue hip-roof house.
group("ENV_Village_BlueRoofHouse")
box("BlueHouse_Foundation",(0,0,.18),(3.75,4.15,.36),rock[1])
box("BlueHouse_Walls",(0,0,2.28),(3.45,3.85,3.88),ivory)
box("BlueHouse_Door",(0,-1.96,1.19),(.84,.13,1.67),blue)
box("BlueHouse_Step",(0,-2.17,.23),(1.18,.65,.24),rock[1])
for z in (1.50,3.32):
    for x in (-1.02,1.02):
        box("BlueHouse_FrontFrame",(x,-1.95,z),(.65,.13,.86),blue)
        box("BlueHouse_FrontGlass",(x,-2.025,z),(.47,.055,.66),glass)
    for side in (-1,1):
        for y in (-1.10,1.10):
            box("BlueHouse_SideFrame",(side*1.75,y,z),(.13,.66,.86),blue)
            box("BlueHouse_SideGlass",(side*1.83,y,z),(.055,.47,.66),glass)
box("BlueHouse_Eaves",(0,0,4.22),(3.95,4.35,.18),blue)
v=[(-2.04,-2.23,4.30),(2.04,-2.23,4.30),(2.04,2.23,4.30),(-2.04,2.23,4.30),
   (0,-.66,5.48),(0,.66,5.48)]
mesh("BlueHouse_HipRoof",v,[(0,1,4),(1,2,5,4),(2,3,5),(3,0,4,5),(3,2,1,0)],[blue])
for side in (-1,1):
    for k in range(1,4):
        t=k/4
        x=side*2.04*(1-t)
        z=4.30+1.18*t
        beam("BlueHouse_RoofSeam",(x,-2.23+1.57*t,z+.015),(x,2.23-1.57*t,z+.015),.045,blue)

# Wooden pier, with structural supports and broad deck boards.
group("ENV_Coast_WoodenPier")
for x in (-1.02,1.02):
    box("Pier_LongBeam",(x,0,.62),(.22,6.1,.30),end)
    for y in (-2.75,-.95,.95,2.75):
        box("Pier_Pile",(x,y,.22),(.24,.24,1.55),wood[0])
        box("Pier_Cap",(x,y,1.04),(.32,.32,.13),wood[1])
for i in range(16):
    box("Pier_Plank_%02d"%i,(0,-2.86+i*.38,.86),(2.40,.36,.16),wood[i%3],.016)
for y in (-2.75,-.95,.95,2.75):
    box("Pier_CrossBeam",(0,y,.48),(2.35,.18,.19),end)

# Narrow wooden canoe, with pointed ends.
group("ENV_Coast_WoodenCanoe")
stations=[(-2.05,.03,.77,.39),(-1.55,.43,.66,.19),(-.8,.57,.62,.10),
          (0,.60,.62,.08),(.8,.57,.62,.10),(1.55,.43,.66,.19),(2.05,.03,.77,.39)]
v=[]
for x,w,h,k in stations:
    v.extend([(x,-w,h),(x,-w*.75,k+.12),(x,0,k),(x,w*.75,k+.12),(x,w,h),
              (x,w*.83,h-.04),(x,w*.48,k+.16),(x,-w*.48,k+.16),(x,-w*.83,h-.04)])
f=[]; mi=[]
for i in range(len(stations)-1):
    for j in range(9):
        f.append((i*9+j,i*9+(j+1)%9,(i+1)*9+(j+1)%9,(i+1)*9+j))
        mi.append(0 if j<4 else 1)
f.extend([tuple(range(8,-1,-1)),tuple(54+j for j in range(9))]); mi.extend([0,0])
mesh("Canoe_Hull",v,f,[wood[0],wood[1]],mi)
for x in (-.80,.80):
    box("Canoe_Seat",(x,0,.54),(.27,.96,.10),wood[1])

group("ENV_Coast_FenceGate")
for x in (-2,-.65,.65,2):
    box("Fence_Post",(x,0,.59),(.17,.17,1.18),wood[0])
    box("Fence_Cap",(x,0,1.19),(.22,.22,.10),wood[1])
for z in (.40,.88):
    for a,b in [(-2,-.65),(.65,2)]:
        box("Fence_Rail",((a+b)/2,0,z),(b-a,.10,.12),wood[0])
    box("Gate_Rail",(0,-.04,z),(1.12,.11,.12),wood[1])
beam("Gate_Brace",(-.52,-.06,.36),(.52,-.06,.91),.085,wood[0])

group("ENV_Coast_SupplyCrate")
box("Crate_Body",(0,0,.47),(.92,.92,.94),wood[0])
for z in (.12,.82):
    for y in (-.48,.48): box("Crate_Band",(0,y,z),(1.0,.09,.14),wood[1])
    for x in (-.48,.48): box("Crate_Band",(x,0,z),(.09,.90,.14),wood[1])
beam("Crate_Brace",(-.37,-.51,.20),(.37,-.51,.74),.11,wood[1])

group("ENV_Coast_Barrel")
lathe("Barrel_Staves",(0,0),[(0,.34),(.12,.38),(.43,.44),(.75,.38),(.86,.34)],[wood[0]],12)
for z,r in ((.17,.395),(.68,.395)):
    lathe("Barrel_Hoop",(0,0),[(z-.055,r),(z+.055,r)],[rock[2]],12)
lathe("Barrel_Lid",(0,0),[(.85,.33),(.89,.33)],[wood[1]],12)

group("ENV_Coast_RockCluster")
boulder("Rock_Main",0,0,0,1.05,.84,1.20)
boulder("Rock_Left",-.86,-.20,0,.57,.60,.69)
boulder("Rock_Right",.83,.08,0,.58,.51,.62)
boulder("Rock_Front",.10,-.69,0,.45,.39,.44)

group("ENV_Coast_SandShore")
# Curved sand module, with a clean seaward edge.
v=[]
for i in range(13):
    x=-4+8*i/12
    edge=-2.5+.45*math.sin(i*.48)+.18*math.sin(i*.91)
    v.extend([(x,edge,-.18),(x,edge,.04),(x,-.8,.19),(x,2.5,.25),(x,2.5,-.18)])
f=[]; ids=[]
for i in range(12):
    for j in range(5):
        f.append((i*5+j,i*5+(j+1)%5,(i+1)*5+(j+1)%5,(i+1)*5+j))
        ids.append(1 if j==1 else (0 if j==2 else 2))
f.extend([tuple(range(4,-1,-1)),tuple(60+j for j in range(5))]); ids.extend([2,2])
mesh("Shore_Sand",v,f,sand,ids)

group("ENV_Coast_RoadCurve")
def ribbon(name,rad0,rad1,z,mat):
    v=[]
    for i in range(25):
        a=math.radians(25+100*i/24)
        v.extend([(rad0*math.cos(a)-2,rad0*math.sin(a)-4,z),
                  (rad1*math.cos(a)-2,rad1*math.sin(a)-4,z)])
    f=[(2*i,2*i+1,2*i+3,2*i+2) for i in range(24)]
    mesh(name,v,f,[mat])
ribbon("Road_Curb",4.05,6.85,.08,curb)
ribbon("Road_Asphalt",4.28,6.62,.095,asphalt)
for i in range(7):
    a=math.radians(30+i*14)
    b=math.radians(35+i*14)
    v=[(r*math.cos(t)-2,r*math.sin(t)-4,.105) for t in (a,b) for r in (5.41,5.49)]
    mesh("Road_Mark",v,[(0,1,3,2)],[ivory])

planter_helpers={}
with open(os.path.join(ROOT,"add_planter.py"),encoding="utf-8") as f:
    exec(f.read(),planter_helpers)
groups.append(planter_helpers["make_planter"](scene))

# Export each unique asset at its original scale and origin.
for coll in groups:
    for ob in bpy.context.selected_objects: ob.select_set(False)
    meshes=[ob for ob in coll.all_objects if ob.type=="MESH"]
    for ob in meshes: ob.select_set(True)
    bpy.context.view_layer.objects.active=meshes[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(ROOT,"FBX",coll.name+".fbx"),
        use_selection=True,object_types={"MESH"},apply_unit_scale=True,use_mesh_modifiers=True,
        axis_forward="-Z",axis_up="Y",path_mode="COPY",embed_textures=True)

# Arrange collection instances for a readable catalog in the Blender source.
for coll in groups:
    scene.collection.children.unlink(coll)
catalog=bpy.data.collections.new("Catalog Preview Only")
scene.collection.children.link(catalog)
for i,coll in enumerate(groups):
    bounds=[ob.matrix_world@Vector(p) for ob in coll.all_objects if ob.type=="MESH" for p in ob.bound_box]
    lo=Vector(tuple(min(p[k] for p in bounds) for k in range(3)))
    hi=Vector(tuple(max(p[k] for p in bounds) for k in range(3)))
    size=hi-lo
    scale=min(5.6/max(size.x,.01),5.5/max(size.y,.01),5.7/max(size.z,.01),2.4)
    x=(i%4-1.5)*9
    y=(1.5-i//4)*12
    ob=bpy.data.objects.new("Catalog_"+coll.name,None)
    catalog.objects.link(ob)
    ob.instance_type="COLLECTION"
    ob.instance_collection=coll
    ob.scale=(scale,)*3
    rotation=Matrix.Rotation(math.radians(28),3,"Z")
    ob.rotation_euler.z=math.radians(28)
    ob.location=Vector((x,y+.45,0))-rotation@Vector(((lo.x+hi.x)*scale/2,(lo.y+hi.y)*scale/2,lo.z*scale))
    label=bpy.data.curves.new("Label","FONT")
    label.body=coll.name.replace("ENV_Coast_","").replace("ENV_Village_","")
    label.align_x="CENTER"
    label.size=.48
    label.materials.append(ivory)
    text=bpy.data.objects.new("Label_"+coll.name,label)
    catalog.objects.link(text)
    text.location=(x,y-4.2,.04)
floor=bpy.data.meshes.new("Catalog Floor")
floor.from_pydata([(-22,-22,-.04),(22,-22,-.04),(22,22,-.04),(-22,22,-.04)],[],[(0,1,2,3)])
floor.update()
ob=bpy.data.objects.new("Catalog Floor",floor)
catalog.objects.link(ob)
ob.scale=(2,2,1)
floor.materials.append(material("Catalog Background",(48,67,77)))
def rig(data,name,loc,target):
    ob=bpy.data.objects.new(name,data)
    catalog.objects.link(ob)
    ob.location=loc
    ob.rotation_euler=(Vector(target)-ob.location).to_track_quat("-Z","Y").to_euler()
    return ob
cam=rig(bpy.data.cameras.new("Catalog Camera"),"Catalog Camera",(0,-30,48),(0,0,0))
cam.data.type="ORTHO"
cam.data.ortho_scale=54
scene.camera=cam
for name,loc,power,size in [("Key",(0,-12,24),8000,18),("Fill",(-16,4,16),5000,15),("Rim",(12,12,20),6500,14)]:
    l=bpy.data.lights.new(name,"AREA")
    l.energy=power
    l.shape="DISK"
    l.size=size
    rig(l,name,loc,(0,0,0))
scene.world=bpy.data.worlds.new("Catalog World")
scene.world.use_nodes=True
bg=next(n for n in scene.world.node_tree.nodes if n.type=="BACKGROUND")
bg.inputs["Color"].default_value=(.38,.46,.53,1)
bg.inputs["Strength"].default_value=.65
scene.render.engine="CYCLES"
scene.cycles.samples=16
scene.cycles.use_denoising=True
scene.render.resolution_x=1800
scene.render.resolution_y=1900
scene.render.resolution_percentage=100
scene.render.image_settings.file_format="PNG"
scene.render.filepath=os.path.join(ROOT,"Coastal_Kit_Preview.png")
bpy.data.libraries.write(os.path.join(ROOT,"Coastal_Kit.blend"),{scene},fake_user=True,path_remap="RELATIVE")
print("Coastal kit saved:",len(groups),"assets")
