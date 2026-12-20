import bpy, bmesh, os, math, random, struct, zlib
from mathutils import Vector, Matrix

BASE=r"C:\Projects\LOST ISLAND\Art\Environment"
ROOT=os.path.join(BASE,"Coastal_Kit_Rev02")
os.makedirs(os.path.join(ROOT,"FBX"),exist_ok=True)
os.makedirs(os.path.join(ROOT,"Textures"),exist_ok=True)
scene=bpy.context.scene
assert scene.name=="LOST ISLAND | Coastal Kit"
random.seed(23)

def lin(c):
    c=max(0,min(255,c))/255
    return c/12.92 if c<.04045 else ((c+.055)/1.055)**2.4
def png(name,base,kind):
    size=256
    rows=bytearray()
    for y in range(size):
        rows.append(0)
        for x in range(size):
            u,v=x/size,y/size
            q=2*math.pi
            if kind=="wood":
                w=v+.014*math.sin(q*u*2)+.005*math.sin(q*u*5)
                d=.04*math.sin(q*w*5)-.07*max(0,math.cos(q*w*19))**16
            else:
                d=.025*math.sin(q*(u*2+v))+.017*math.cos(q*(v*3-u*2))
            rows.extend(max(0,min(255,int(c*(1+d)))) for c in base)
    def chunk(t,d):
        return struct.pack(">I",len(d))+t+d+struct.pack(">I",zlib.crc32(t+d)&0xffffffff)
    path=os.path.join(ROOT,"Textures",name)
    with open(path,"wb") as f:
        f.write(b"\x89PNG\r\n\x1a\n"+chunk(b"IHDR",struct.pack(">IIBBBBB",size,size,8,2,0,0,0))+
                chunk(b"IDAT",zlib.compress(bytes(rows),9))+chunk(b"IEND",b""))
    return path
def texture(m,path):
    m.use_nodes=True
    bs=next(n for n in m.node_tree.nodes if n.type=="BSDF_PRINCIPLED")
    n=m.node_tree.nodes.new("ShaderNodeTexImage")
    n.image=bpy.data.images.load(path,check_existing=True)
    n.image.pack()
    m.node_tree.links.new(n.outputs["Color"],bs.inputs["Base Color"])
    bs.inputs["Roughness"].default_value=.72
def mat(name,rgb):
    m=bpy.data.materials.new(name)
    m.diffuse_color=tuple(lin(c) for c in rgb)+(1,)
    m.use_nodes=True
    bs=next(n for n in m.node_tree.nodes if n.type=="BSDF_PRINCIPLED")
    bs.inputs["Base Color"].default_value=m.diffuse_color
    bs.inputs["Roughness"].default_value=.72
    return m
def findmat(name):
    return next(m for m in bpy.data.materials if m.name==name or m.name.startswith(name+"."))
for i,c in enumerate([(153,93,49),(170,108,59),(139,82,43)]):
    path=png("Timber_%s.png"%i,c,"wood")
    name="Coast | Timber %s"%i
    for m in list(bpy.data.materials):
        if m.name==name or m.name.startswith(name+"."): texture(m,path)

def mesh(coll,name,v,f,mats,indices=None,bevel=0):
    data=bpy.data.meshes.new(name+"_Mesh")
    data.from_pydata(v,[],f)
    data.update()
    ob=bpy.data.objects.new(name,data)
    coll.objects.link(ob)
    for m in mats: data.materials.append(m)
    if indices:
        for p,i in zip(data.polygons,indices): p.material_index=i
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
            c=data.vertices[data.loops[li].vertex_index].co
            u,w=(c.x,c.y) if axis==2 else ((c.x,c.z) if axis==1 else (c.y,c.z))
            uv.data[li].uv=(u/2,w/1.2)
    center=sum((p.co for p in data.vertices),Vector())/len(data.vertices)
    for p in data.vertices: p.co-=center
    ob.location=center
    if bevel:
        mod=ob.modifiers.new("Edge bevel","BEVEL")
        mod.width=bevel
        mod.segments=1
        mod=ob.modifiers.new("Weighted normals","WEIGHTED_NORMAL")
        mod.keep_sharp=True
    return ob
F=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
def box(coll,name,c,d,m,bev=.015):
    x,y,z=c
    a,b,h=(v/2 for v in d)
    v=[(x+i*a,y+j*b,z+k*h) for k in (-1,1) for j in (-1,1) for i in (-1,1)]
    return mesh(coll,name,v,F,[m],bevel=bev)

# Make the red cottage distinct in its massing.
red=bpy.data.collections["ENV_Village_RedRoofCottage"]
scale=Matrix.Diagonal((.76,.82,.88,1))
for ob in list(red.objects):
    ob.data=ob.data.copy()
    ob.data.transform(scale)
    ob.location.x*=.76
    ob.location.y*=.82
    ob.location.z*=.88
wall=bpy.data.materials.get("House | Warm lime plaster") or mat("Rev | Lime plaster",(231,215,181))
trim=mat("Rev | Warm timber trim",(101,68,45))
frame=findmat("Coast | Painted blue")
glass=findmat("Coast | Lantern glass")
stone=findmat("Coast | Rock 1")
clay=[mat("Rev | Red clay %d"%i,c) for i,c in enumerate([(158,62,33),(171,72,39),(148,56,30)])]
for i,m in enumerate(clay):
    texture(m,png("Red_Clay_%d.png"%i,[(158,62,33),(171,72,39),(148,56,30)][i],"clay"))
for ob in red.objects:
    if "Tiles" in ob.name or "Ridge" in ob.name:
        ob.data.materials.clear()
        for m in clay: ob.data.materials.append(m)
        # Each original tile is a six-face block.
        for p in ob.data.polygons: p.material_index=(p.index//6*7+2)%3
box(red,"Annex_Foundation",(2.80,.65,.17),(2.0,2.30,.34),stone)
box(red,"Annex_Walls",(2.80,.65,1.24),(1.86,2.15,1.92),wall)
v=[(x,y,z) for x in (3.67,3.76) for y,z in [(-.425,2.19),(1.725,2.19),(.65,2.98)]]
mesh(red,"Annex_Gable",v,[(0,1,2),(3,5,4),(0,3,4,1),(1,4,5,2),(2,5,3,0)],[wall])
box(red,"Annex_WindowFrame",(3.76,.65,1.40),(.14,.78,.86),frame)
box(red,"Annex_WindowGlass",(3.85,.65,1.40),(.06,.57,.64),glass)
box(red,"Annex_Sill",(3.86,.65,.94),(.31,.92,.12),stone)
for side in (-1,1):
    for row in range(4):
        for col in range(5):
            xa=1.72+2.23*col/5+.01
            xb=1.72+2.23*(col+1)/5-.01
            ya=.65+side*1.23*row/4
            yb=.65+side*1.23*(row+1)/4
            za=3.04-.84*row/4
            zb=3.04-.84*(row+1)/4+.035
            top=[(xa,ya,za),(xb,ya,za),(xa,yb,zb),(xb,yb,zb)]
            mesh(red,"Annex_Tile",[(x,y,z-.065) for x,y,z in top]+top,F,[random.choice(clay)],bevel=.008)

# Place the small service hut on the lighthouse islet.
light=bpy.data.collections["ENV_Coast_Lighthouse"]
hut=bpy.data.collections["ENV_Coast_ServiceHut"]
for ob in hut.objects:
    cp=ob.copy()
    light.objects.link(cp)
    cp.name="Islet_"+ob.name
    cp.matrix_world=Matrix.Translation((1.38,.10,1.30))@Matrix.Scale(.62,4)@ob.matrix_world
turf=next(o for o in light.objects if o.name=="Island_Turf")
turf.data=turf.data.copy()
for p in turf.data.vertices:
    a=math.atan2(p.co.y,p.co.x)
    fac=1+.075*math.sin(3*a)+.045*math.cos(5*a)
    p.co.x*=fac
    p.co.y*=fac
turf.data.update()

# Lay broad slate tiles over the blue hip roof.
blue=bpy.data.collections["ENV_Village_BlueRoofHouse"]
for ob in list(blue.objects):
    if "RoofSeam" in ob.name: bpy.data.objects.remove(ob,do_unlink=True)
slates=[mat("Rev | Slate %d"%i,c) for i,c in enumerate([(53,83,123),(61,94,135),(48,76,112)])]
corners=[Vector(p) for p in [(-2.04,-2.23,4.30),(2.04,-2.23,4.30),(2.04,2.23,4.30),(-2.04,2.23,4.30)]]
r0,r1=Vector((0,-.66,5.48)),Vector((0,.66,5.48))
slopes=[(corners[0],corners[1],r0,r0),(corners[1],corners[2],r0,r1),
        (corners[2],corners[3],r1,r1),(corners[3],corners[0],r1,r0)]
for a,b,c,d in slopes:
    for row in range(5):
        t0=row/5
        t1=min(.995,(row+1)/5+.012)
        l0,r0p=a.lerp(c,t0),b.lerp(d,t0)
        l1,r1p=a.lerp(c,t1),b.lerp(d,t1)
        count=max(1,round((r0p-l0).length/.65))
        for col in range(count):
            u0=col/count+.008/count
            u1=(col+1)/count-.008/count
            pts=[l0.lerp(r0p,u0),l0.lerp(r0p,u1),l1.lerp(r1p,u0),l1.lerp(r1p,u1)]
            top=[tuple(p+Vector((0,0,.045 if i<2 else .075))) for i,p in enumerate(pts)]
            verts=[(x,y,z-.045) for x,y,z in top]+top
            mesh(blue,"Slate_Tile",verts,F,[random.choice(slates)],bevel=.006)

# Replace the flat sand slab with broad, gently varying dry and wet sand bands.
shore=bpy.data.collections["ENV_Coast_SandShore"]
for ob in list(shore.objects): bpy.data.objects.remove(ob,do_unlink=True)
dry=mat("Rev | Dry sand",(222,187,123))
light_sand=mat("Rev | Sunlit sand",(232,201,145))
wet=mat("Rev | Damp sand",(185,143,88))
texture(dry,png("Sand_Dry.png",(222,187,123),"sand"))
texture(light_sand,png("Sand_Light.png",(232,201,145),"sand"))
v=[]
for i in range(21):
    x=-4+8*i/20
    edge=-2.5+.36*math.sin(x*1.1)+.12*math.cos(x*2.1)
    for y,z in [(edge,.025),(edge+.35,.065),(edge+.85,.13),(-.55,.19),(.9,.23),(2.5,.25)]:
        v.append((x,y,z))
f=[]; ids=[]
for i in range(20):
    for j in range(5):
        f.append((i*6+j,(i+1)*6+j,(i+1)*6+j+1,i*6+j+1))
        ids.append(2 if j==0 else (1 if j==1 else 0))
mesh(shore,"Shore_Graded_Sand",v,f,[dry,light_sand,wet],ids)

# Project UVs on timber parts that did not have them, including the planter.
for coll in bpy.data.collections:
    if not coll.name.startswith(("ENV_Coast_","ENV_Village_")): continue
    for ob in coll.objects:
        if ob.type!="MESH" or ob.data.uv_layers: continue
        data=ob.data
        uv=data.uv_layers.new(name="UVMap")
        for p in data.polygons:
            axis=max(range(3),key=lambda i:abs(p.normal[i]))
            for li in p.loop_indices:
                c=data.vertices[data.loops[li].vertex_index].co
                u,w=(c.x,c.y) if axis==2 else ((c.x,c.z) if axis==1 else (c.y,c.z))
                uv.data[li].uv=(u/2,w/1.2)

# Export at original scale, keeping the catalog instances for presentation.
assets=[c for c in bpy.data.collections if c.name.startswith(("ENV_Coast_","ENV_Village_"))]
for coll in assets:
    scene.collection.children.link(coll)
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action="DESELECT")
    objects=[o for o in coll.all_objects if o.type=="MESH"]
    for ob in objects: ob.select_set(True)
    bpy.context.view_layer.objects.active=objects[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(ROOT,"FBX",coll.name+".fbx"),
        use_selection=True,object_types={"MESH"},apply_unit_scale=True,use_mesh_modifiers=True,
        axis_forward="-Z",axis_up="Y",path_mode="COPY",embed_textures=True)
    scene.collection.children.unlink(coll)
bpy.ops.object.select_all(action="DESELECT")
scene.render.filepath=os.path.join(ROOT,"Coastal_Kit_Rev02_Preview.png")
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,"Coastal_Kit_Rev02.blend"))
bpy.ops.render.render(write_still=True)
print("Revision saved",len(assets),"assets")
