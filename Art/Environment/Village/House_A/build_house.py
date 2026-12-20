import bpy, bmesh, math, os, random, struct, zlib
from mathutils import Vector

ROOT = r"C:\Projects\LOST ISLAND\Art\Environment\Village\House_A"
TEX = os.path.join(ROOT, "Textures")
os.makedirs(TEX, exist_ok=True)
random.seed(19)

def png(path, size, pixel):
    rows = bytearray()
    for y in range(size):
        rows.append(0)
        for x in range(size):
            rows.extend(max(0,min(255,int(c))) for c in pixel(x/size,y/size))
    def chunk(kind,data):
        return struct.pack(">I",len(data))+kind+data+struct.pack(">I",zlib.crc32(kind+data)&0xffffffff)
    with open(path,"wb") as f:
        f.write(b"\x89PNG\r\n\x1a\n"+chunk(b"IHDR",struct.pack(">IIBBBBB",size,size,8,2,0,0,0))+
                chunk(b"IDAT",zlib.compress(bytes(rows),9))+chunk(b"IEND",b""))

def plaster(u,v):
    q=2*math.pi
    d=1.8*math.sin(q*(u*2+v))+1.2*math.cos(q*(v*3-u))+0.6*math.sin(q*(u*7+v*5))
    return (231+d,215+d,181+d)
def clay(u,v):
    q=2*math.pi
    d=3*math.sin(q*(u*2+v))+2*math.cos(q*(v*3-u*2))
    return (112+d,59+d*.7,34+d*.5)
png(os.path.join(TEX,"House_Plaster.png"),256,plaster)
png(os.path.join(TEX,"House_Clay_Brown.png"),256,clay)

scene=bpy.data.scenes.new("ENV_Village_House_A")
bpy.context.window.scene=scene
asset=bpy.data.collections.new("ENV_Village_House_A_Asset")
scene.collection.children.link(asset)
preview=bpy.data.collections.new("House_Preview_Only")
scene.collection.children.link(preview)

def linear(c):
    c=c/255
    return c/12.92 if c<.04045 else ((c+.055)/1.055)**2.4
def mat(name,rgb,rough=.7,texture=None):
    m=bpy.data.materials.new(name)
    color=tuple(linear(c) for c in rgb)+(1,)
    m.diffuse_color=color
    m.use_nodes=True
    bs=next(n for n in m.node_tree.nodes if n.type=="BSDF_PRINCIPLED")
    bs.inputs["Base Color"].default_value=color
    bs.inputs["Roughness"].default_value=rough
    if texture:
        n=m.node_tree.nodes.new("ShaderNodeTexImage")
        n.image=bpy.data.images.load(os.path.join(TEX,texture),check_existing=True)
        n.image.pack()
        m.node_tree.links.new(n.outputs["Color"],bs.inputs["Base Color"])
    return m
wall=mat("House | Warm lime plaster",(231,215,181),.81,"House_Plaster.png")
clays=[mat("Roof | Clay %02d"%i,c,.74,"House_Clay_Brown.png" if i==0 else None)
       for i,c in enumerate([(112,59,34),(124,67,40),(104,53,31),(132,73,44)])]
blue=mat("Joinery | Coastal blue",(47,100,124),.59)
dark=mat("Joinery | Deep blue",(31,62,77),.67)
glass=mat("Windows | Blue glass",(71,135,151),.32)
stone=[mat("Foundation | Sandstone %02d"%i,c) for i,c in enumerate([(159,145,119),(174,159,131),(148,137,115)])]
trim=mat("Sills | Pale stone",(210,194,162))
metal=mat("Door | Bronze",(166,115,51),.39)

def mesh(name,verts,faces,mats,indices=None,bevel=0):
    data=bpy.data.meshes.new(name+"_Mesh")
    data.from_pydata(verts,[],faces)
    data.update()
    ob=bpy.data.objects.new(name,data)
    asset.objects.link(ob)
    for m in mats: data.materials.append(m)
    if indices:
        for p,idx in zip(data.polygons,indices): p.material_index=idx
    bm=bmesh.new()
    bm.from_mesh(data)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bm.to_mesh(data)
    bm.free()
    data.update()
    uv=data.uv_layers.new(name="UVMap")
    for p in data.polygons:
        axis=max(range(3),key=lambda i: abs(p.normal[i]))
        for li in p.loop_indices:
            co=data.vertices[data.loops[li].vertex_index].co
            u,v=(co.x,co.y) if axis==2 else ((co.x,co.z) if axis==1 else (co.y,co.z))
            uv.data[li].uv=(u/2,v/2)
    center=sum((v.co for v in data.vertices),Vector())/len(data.vertices)
    for v in data.vertices: v.co-=center
    ob.location=center
    if bevel:
        m=ob.modifiers.new("Edge bevel","BEVEL")
        m.width=bevel
        m.segments=1
        m=ob.modifiers.new("Weighted normals","WEIGHTED_NORMAL")
        m.keep_sharp=True
    return ob

F=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
def boxverts(c,d):
    x,y,z=c
    a,b,h=(v/2 for v in d)
    return [(x+i*a,y+j*b,z+k*h) for k in (-1,1) for j in (-1,1) for i in (-1,1)]
def box(name,c,d,m,b=.015):
    return mesh("ENV_House_"+name,boxverts(c,d),F,[m],bevel=b)

# Foundation and broad sandstone facing.
box("Foundation",(0,0,.18),(5.45,6.45,.36),stone[0],.035)
for side in (-1,1):
    for i in range(8):
        box("Stone_Side_%s_%02d"%(side,i),(side*2.71,-2.8+i*.80,.20),(.15,.775,.28),stone[(i+side)%3],.018)
    for i in range(7):
        box("Stone_End_%s_%02d"%(side,i),(-2.31+i*.77,side*3.20,.20),(.74,.16,.28),stone[(i+1)%3],.018)
box("Floor",(0,0,.38),(5.08,6.08,.12),trim)

# Wall panels are split around actual door and window openings.
z0,z1=.42,3.22
def wall_panels(label,axis,fixed,lo,hi,holes):
    us=sorted(set([lo,hi]+[v for h in holes for v in h[:2]]))
    zs=sorted(set([z0,z1]+[v for h in holes for v in h[2:]]))
    count=0
    for a,b in zip(us,us[1:]):
        for c,d in zip(zs,zs[1:]):
            u,z=(a+b)/2,(c+d)/2
            if any(l<u<r and bot<z<top for l,r,bot,top in holes): continue
            pos=(u,fixed,z) if axis=="Y" else (fixed,u,z)
            dim=(b-a,.22,d-c) if axis=="Y" else (.22,b-a,d-c)
            box(label+"_%02d"%count,pos,dim,wall,0)
            count+=1
wall_panels("Front","Y",-3.0,-2.6,2.6,[(-.58,.58,.42,2.52)])
wall_panels("Back","Y",3.0,-2.6,2.6,[])
for side in (-1,1):
    wall_panels("Side_%s"%side,"X",side*2.49,-2.89,2.89,
                [(-1.96,-.88,1.30,2.42),(.75,1.83,1.30,2.42)])

# Solid gable ends.
for side in (-1,1):
    yy=side*3
    v=[(x,y,z) for y in (yy-.11,yy+.11) for x,z in [(-2.6,3.22),(2.6,3.22),(0,4.70)]]
    mesh("ENV_House_Gable_%s"%side,v,[(0,1,2),(3,5,4),(0,3,4,1),(1,4,5,2),(2,5,3,0)],[wall])

# Blue corner boards and eave beams.
for x in (-2.58,2.58):
    for y in (-3.10,3.10):
        box("Corner",(x,y,1.82),(.15,.16,2.80),blue)
for x in (-2.62,2.62):
    box("EaveBeam",(x,0,3.13),(.20,6.32,.20),blue)

def front_window(label,x,y,z,w,h):
    # y is the exterior face, facing -Y.
    box(label+"_Recess",(x,y+.05,z),(w,.10,h),dark,0)
    box(label+"_Glass",(x,y-.015,z),(w-.15,.045,h-.15),glass,.008)
    for xx in (x-w/2,x+w/2):
        box(label+"_Jamb",(xx,y-.06,z),(.10,.13,h+.12),blue)
    for zz in (z-h/2,z+h/2):
        box(label+"_Rail",(x,y-.06,zz),(w+.10,.13,.10),blue)
    box(label+"_Mullion",(x,y-.08,z),(.065,.12,h-.08),blue)
    box(label+"_Sill",(x,y-.12,z-h/2-.09),(w+.24,.33,.12),trim)

front_window("Attic",0,-3.15,3.72,.74,.65)
for side in (-1,1):
    xx=side*2.60
    for j,y in enumerate((-1.42,1.29)):
        label="Window_%s_%s"%(side,j)
        box(label+"_Recess",(xx-side*.04,y,1.86),(.10,1.08,1.12),dark,0)
        box(label+"_Glass",(xx+side*.025,y,1.86),(.045,.93,.96),glass,.008)
        for yy in (y-.54,y+.54):
            box(label+"_Jamb",(xx+side*.065,yy,1.86),(.15,.10,1.24),blue)
        for zz in (1.30,2.42):
            box(label+"_Rail",(xx+side*.065,y,zz),(.15,1.18,.10),blue)
        box(label+"_Mullion",(xx+side*.08,y,1.86),(.14,.065,1.05),blue)
        box(label+"_Sill",(xx+side*.13,y,1.20),(.37,1.30,.12),trim)

# Entrance and two broad stone steps.
box("Door_Recess",(0,-3.04,1.47),(1.16,.12,2.10),dark)
box("Door",(0,-3.13,1.46),(1.02,.10,2.00),blue)
for x in (-.60,.60):
    box("Door_Jamb",(x,-3.17,1.48),(.14,.20,2.18),dark)
box("Door_Header",(0,-3.17,2.56),(1.34,.20,.16),dark)
for z,h in ((.94,.68),(1.94,.78)):
    box("Door_Panel",(0,-3.195,z),(.72,.055,h),blue,.025)
box("Latch",(.38,-3.24,1.39),(.12,.13,.12),metal,.025)
box("Step_Lower",(0,-3.67,.10),(1.78,1.05,.20),stone[1],.035)
box("Step_Upper",(0,-3.43,.29),(1.56,.62,.20),trim,.025)

# Sloped roof slabs and staggered, overlapping clay tiles.
eave, ridge, half, depth=3.20,4.83,2.94,3.37
def roof_z(x): return ridge-(ridge-eave)*abs(x)/half
def slab(name,x0,x1,y0,y1,thick,material,lift=0):
    top=[(x0,y0,roof_z(x0)+lift),(x1,y0,roof_z(x1)+lift),
         (x0,y1,roof_z(x0)+lift),(x1,y1,roof_z(x1)+lift)]
    v=[(x,y,z-thick) for x,y,z in top]+top
    return mesh("ENV_House_"+name,v,F,[material],bevel=.008)
for side in (-1,1):
    slab("Roof_Base_%s"%side,0,side*half,-depth,depth,.16,blue)
    # Combine tiles into one mesh per material to keep draw calls modest.
    batches=[([],[]) for _ in clays]
    for row in range(6):
        a=max(0,half*(row/6)-.025)
        b=min(half+.025,half*((row+1)/6)+.025)
        edges=[-depth]+[v for v in [-depth+(k+(0.5 if row%2 else 0))*2*depth/8 for k in range(1,9)] if -depth<v<depth]+[depth]
        for y0,y1 in zip(edges,edges[1:]):
            x0,x1=side*a,side*b
            top=[(x0,y0+.012,roof_z(x0)+.09),(x1,y0+.012,roof_z(x1)+.12),
                 (x0,y1-.012,roof_z(x0)+.09),(x1,y1-.012,roof_z(x1)+.12)]
            vv=[(x,y,z-.065) for x,y,z in top]+top
            idx=random.choices(range(4),weights=(5,3,2,1))[0]
            vs,fs=batches[idx]
            offset=len(vs)
            vs.extend(vv)
            fs.extend(tuple(offset+n for n in face) for face in F)
    for i,(v,f) in enumerate(batches):
        if v: mesh("ENV_House_Tiles_%s_%s"%(side,i),v,f,[clays[i]],bevel=.012)

# Faceted ridge caps.
for i in range(9):
    y0=-depth+i*(2*depth/9)+.008
    y1=-depth+(i+1)*(2*depth/9)-.008
    profile=[(-.21,ridge+.015),(-.13,ridge+.16),(0,ridge+.22),(.13,ridge+.16),(.21,ridge+.015)]
    v=[(x,y,z) for y in (y0,y1) for x,z in profile]
    f=[tuple(range(4,-1,-1)),tuple(range(5,10))]+[(j,j+1,j+6,j+5) for j in range(4)]+[(0,5,9,4)]
    mesh("ENV_House_Ridge_%02d"%i,v,f,[clays[1]],bevel=.008)

def link(data,name,loc):
    ob=bpy.data.objects.new(name,data)
    preview.objects.link(ob)
    ob.location=loc
    return ob
def aim(ob):
    ob.rotation_euler=(Vector((0,0,2))-ob.location).to_track_quat("-Z","Y").to_euler()
cam=link(bpy.data.cameras.new("House Camera"),"House Camera",(9,-12,8.5))
cam.data.type="ORTHO"
cam.data.ortho_scale=12
aim(cam)
scene.camera=cam
for name,loc,power,size in [("Key",(1,-5,10),1300,7),("Fill",(-6,-1,6),850,6),("Rim",(3,5,9),1100,5)]:
    l=bpy.data.lights.new(name,"AREA")
    l.energy=power
    l.shape="DISK"
    l.size=size
    aim(link(l,name,loc))
scene.world=bpy.data.worlds.new("House Preview World")
scene.world.use_nodes=True
bg=next(n for n in scene.world.node_tree.nodes if n.type=="BACKGROUND")
bg.inputs["Color"].default_value=(.35,.44,.49,1)
bg.inputs["Strength"].default_value=.55
scene.render.engine="CYCLES"
scene.cycles.samples=24
scene.cycles.use_denoising=True
scene.render.resolution_x=1100
scene.render.resolution_y=850
scene.render.resolution_percentage=100
scene.render.image_settings.file_format="PNG"
scene.render.filepath=os.path.join(ROOT,"House_A_Preview.png")
scene.unit_settings.system="METRIC"
for ob in bpy.context.selected_objects: ob.select_set(False)
for ob in asset.objects: ob.select_set(True)
bpy.context.view_layer.objects.active=next(iter(asset.objects))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,"ENV_Village_House_A.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(ROOT,"ENV_Village_House_A.fbx"),
    use_selection=True,object_types={"MESH"},apply_unit_scale=True,use_mesh_modifiers=True,
    axis_forward="-Z",axis_up="Y",path_mode="COPY",embed_textures=True)
print("House saved:",len(asset.objects),"objects")
