import bpy
import bmesh
import math
import os
import struct
import zlib
from mathutils import Vector

ROOT = r"C:\Projects\LOST ISLAND\Art\Environment\Coastal\Rowboat"
TEX = os.path.join(ROOT, "Textures")
os.makedirs(TEX, exist_ok=True)

def png(path, size, pixel):
    rows = bytearray()
    for j in range(size):
        rows.append(0)
        for i in range(size):
            rows.extend(max(0, min(255, int(c))) for c in pixel(i / size, j / size))
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xffffffff)
    with open(path, "wb") as f:
        f.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", size, size, 8, 2, 0, 0, 0)) +
                chunk(b"IDAT", zlib.compress(bytes(rows), 9)) + chunk(b"IEND", b""))

def wood(u, v):
    wave = v + .012 * math.sin(2 * math.pi * u * 2) + .005 * math.sin(2 * math.pi * u * 5)
    broad = math.sin(2 * math.pi * wave * 5)
    grain = max(0, math.cos(2 * math.pi * wave * 23)) ** 18
    strength = .045 * broad - .075 * grain + .018 * math.cos(2 * math.pi * (u * 3 + v * 7))
    return [c * (1 + strength) for c in (192, 131, 68)]

def paint(u, v):
    t = .024 * math.sin(2 * math.pi * (u * 2 + v)) + .018 * math.cos(2 * math.pi * v * 4)
    return [c * (1 + t) for c in (27, 115, 177)]

png(os.path.join(TEX, "Rowboat_Wood.png"), 512, wood)
png(os.path.join(TEX, "Rowboat_Blue.png"), 512, paint)

scene = bpy.data.scenes.new("ENV_Coast_Rowboat")
bpy.context.window.scene = scene
asset = bpy.data.collections.new("ENV_Coast_Rowboat_Asset")
scene.collection.children.link(asset)
preview = bpy.data.collections.new("Preview_Only")
scene.collection.children.link(preview)

def material(name, rgb, rough, texture=None):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*rgb, 1)
    m.use_nodes = True
    bs = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    bs.inputs["Base Color"].default_value = (*rgb, 1)
    bs.inputs["Roughness"].default_value = rough
    if texture:
        n = m.node_tree.nodes.new("ShaderNodeTexImage")
        n.image = bpy.data.images.load(os.path.join(TEX, texture), check_existing=True)
        n.image.pack()
        m.node_tree.links.new(n.outputs["Color"], bs.inputs["Base Color"])
    return m

blue = material("Hull | Ocean blue", (.025, .18, .43), .57, "Rowboat_Blue.png")
navy = material("Hull | Deep blue keel", (.012, .065, .17), .64)
white = material("Gunwale | Warm ivory", (.82, .84, .75), .53)
timber = material("Timber | Honey wood", (.48, .24, .065), .72, "Rowboat_Wood.png")
darkwood = material("Timber | Dark end grain", (.25, .105, .035), .75)

def mesh_obj(name, verts, faces, mats, indices=None, uv_turn=False):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    ob = bpy.data.objects.new(name, mesh)
    asset.objects.link(ob)
    for m in mats:
        mesh.materials.append(m)
    if indices:
        for p, mi in zip(mesh.polygons, indices):
            p.material_index = mi
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()
    uv = mesh.uv_layers.new(name="UVMap")
    for p in mesh.polygons:
        normal = p.normal
        axis = max(range(3), key=lambda k: abs(normal[k]))
        for li in p.loop_indices:
            co = mesh.vertices[mesh.loops[li].vertex_index].co
            if axis == 2:
                u, v = (co.y, co.x) if uv_turn else (co.x, co.y)
            elif axis == 1:
                u, v = co.x, co.z
            else:
                u, v = co.y, co.z
            uv.data[li].uv = (u / 2.0, v / .8)
    return ob

def bevel(ob, width=.025):
    mod = ob.modifiers.new("Controlled edge bevel", "BEVEL")
    mod.width = width
    mod.segments = 1
    mod.affect = "EDGES"
    mod = ob.modifiers.new("Weighted normals", "WEIGHTED_NORMAL")
    mod.keep_sharp = True

def box(name, center, dims, mat, turn=False):
    x,y,z = center
    a,b,c = (d/2 for d in dims)
    verts = [(x+dx*a,y+dy*b,z+dz*c) for dz in (-1,1) for dy in (-1,1) for dx in (-1,1)]
    faces = [(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
    ob = mesh_obj(name, verts, faces, [mat], uv_turn=turn)
    bevel(ob, .018)
    return ob

# x, half beam, sheer height, keel height. Bow at +X, transom at -X.
stations = [
    (-2.00,.57,.91,.12), (-1.78,.69,.85,.065),
    (-1.30,.80,.81,.035), (-.62,.85,.79,.025),
    (.12,.84,.80,.025), (.78,.74,.84,.045),
    (1.32,.55,.91,.10), (1.72,.30,1.00,.20),
    (1.96,.095,1.07,.34), (2.02,.025,1.09,.43)]

verts, faces, ids = [], [], []
for x,w,h,k in stations:
    t = min(.085, w*.52)
    wi = max(.008, w-t)
    ring = [(-w,h),(-w*.98,h-.14),(-w*.78,k+(h-k)*.38),
            (-w*.42,k+.045),(0,k),(w*.42,k+.045),
            (w*.78,k+(h-k)*.38),(w*.98,h-.14),(w,h),
            (wi,h-.025),(wi*.72,k+(h-k)*.38),
            (wi*.38,k+.14),(-wi*.38,k+.14),
            (-wi*.72,k+(h-k)*.38),(-wi,h-.025)]
    verts.extend((x,y,z) for y,z in ring)
N=15
edge_mats = [0,0,1,1,1,1,0,0,2,3,3,3,3,3,2]
for s in range(len(stations)-1):
    for j in range(N):
        faces.append((s*N+j,s*N+(j+1)%N,(s+1)*N+(j+1)%N,(s+1)*N+j))
        ids.append(edge_mats[j])
faces.extend([tuple(range(N-1,-1,-1)),tuple((len(stations)-1)*N+j for j in range(N))])
ids.extend([0,0])
hull=mesh_obj("ENV_Rowboat_Hull",verts,faces,[blue,navy,white,timber],ids)

# Solid transom closes the flat stern.
x=-1.985
profile=[(-.57,.91),(-.55,.75),(-.445,.42),(-.24,.165),(0,.12),
         (.24,.165),(.445,.42),(.55,.75),(.57,.91)]
v=[(xx,y,z) for xx in (x,x+.095) for y,z in profile]
n=len(profile)
f=[tuple(range(n-1,-1,-1)),tuple(range(n,2*n))]
f += [(j,(j+1)%n,(j+1)%n+n,j+n) for j in range(n)]
mesh_obj("ENV_Rowboat_Transom",v,f,[blue,timber],[0,1]+[0]*n)

# Faceted ivory rail follows the complete sheer.
path=[Vector((x,-w,h+.015)) for x,w,h,k in stations]
path += [Vector((x,w,h+.015)) for x,w,h,k in reversed(stations)]
v,f=[],[]
for i,p in enumerate(path):
    tangent=path[(i+1)%len(path)]-path[(i-1)%len(path)]
    side=Vector((-tangent.y,tangent.x,0)).normalized()
    for a,b in [(-.065,-.025),(-.045,-.057),(.045,-.057),(.065,-.025),(.065,.035),(.04,.055),(-.04,.055),(-.065,.035)]:
        q=p+side*a+Vector((0,0,b))
        v.append(tuple(q))
for i in range(len(path)):
    for j in range(8):
        f.append((i*8+j,i*8+(j+1)%8,((i+1)%len(path))*8+(j+1)%8,((i+1)%len(path))*8+j))
mesh_obj("ENV_Rowboat_Ivory_Rail",v,f,[white])

def interp(x):
    for a,b in zip(stations,stations[1:]):
        if a[0] <= x <= b[0]:
            t=(x-a[0])/(b[0]-a[0])
            return tuple(a[j]*(1-t)+b[j]*t for j in range(1,4))
    return stations[0][1:] if x<stations[0][0] else stations[-1][1:]

# Five broad floor boards, following the narrowing bow.
xs=[-1.83,-1.3,-.62,.12,.78,1.32,1.61]
for board in range(5):
    v,f=[],[]
    for x in xs:
        w,h,k=interp(x)
        half=w*.55
        lo=-half+2*half*board/5+.008
        hi=-half+2*half*(board+1)/5-.008
        z=k+.24
        v.extend([(x,lo,z),(x,hi,z),(x,hi,z-.045),(x,lo,z-.045)])
    for i in range(len(xs)-1):
        for j in range(4):
            f.append((i*4+j,i*4+(j+1)%4,(i+1)*4+(j+1)%4,(i+1)*4+j))
    f.extend([(3,2,1,0),tuple((len(xs)-1)*4+j for j in range(4))])
    mesh_obj("ENV_Rowboat_Floor_%02d"%(board+1),v,f,[timber])

for i,x in enumerate((-1.28,-.10,1.02)):
    w,h,k=interp(x)
    z=h-.17
    span=(w-.09)*1.83
    box("ENV_Rowboat_Seat_%02d"%(i+1),(x,0,z),(.33,span,.115),timber,True)
    for side in (-1,1):
        box("ENV_Rowboat_SeatSupport_%02d_%s"%(i+1,"L" if side<0 else "R"),
            (x,side*span*.37,z-.12),(.25,.115,.18),darkwood)

# Local preview rig, excluded from the game export.
def link_preview(data,name,loc):
    ob=bpy.data.objects.new(name,data)
    preview.objects.link(ob)
    ob.location=loc
    return ob
def aim(ob,point=(0,0,.45)):
    ob.rotation_euler=(Vector(point)-ob.location).to_track_quat("-Z","Y").to_euler()
cam=link_preview(bpy.data.cameras.new("Preview Camera"),"Preview Camera",(5,-7,5.4))
cam.data.type="ORTHO"
cam.data.ortho_scale=5.8
aim(cam)
scene.camera=cam
for name,loc,power,size in [("Key",(1,-4,7),650,5),("Fill",(-4,1,5),430,4),("Rim",(2,4,5),550,3)]:
    light=bpy.data.lights.new(name,"AREA")
    light.energy=power
    light.shape="DISK"
    light.size=size
    ob=link_preview(light,name,loc)
    aim(ob)
scene.world=bpy.data.worlds.new("Preview World")
scene.world.use_nodes=True
bg=next(n for n in scene.world.node_tree.nodes if n.type=="BACKGROUND")
bg.inputs["Color"].default_value=(.30,.46,.55,1)
bg.inputs["Strength"].default_value=.45
scene.render.resolution_x=1000
scene.render.resolution_y=760
scene.render.resolution_percentage=100
scene.render.image_settings.file_format="PNG"
scene.view_settings.view_transform="AgX"
scene.unit_settings.system="METRIC"
scene.render.filepath=os.path.join(ROOT,"Rowboat_Preview.png")

# Give reusable parts their own pivots; keep the hull pivot at the origin.
for ob in asset.objects:
    if ob != hull:
        center = sum((v.co for v in ob.data.vertices), Vector()) / len(ob.data.vertices)
        for vertex in ob.data.vertices:
            vertex.co -= center
        ob.location = center

# Select only the asset for export and leave the original scene intact.
for ob in bpy.context.selected_objects:
    ob.select_set(False)
for ob in asset.objects:
    ob.select_set(True)
bpy.context.view_layer.objects.active=hull
scene.render.engine="CYCLES"
scene.cycles.samples=24
scene.cycles.use_denoising=True
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,"ENV_Coast_Rowboat.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(ROOT,"ENV_Coast_Rowboat.fbx"),
    use_selection=True,object_types={"MESH"},apply_unit_scale=True,
    use_mesh_modifiers=True,axis_forward="-Z",axis_up="Y",path_mode="COPY",embed_textures=True)
print("Rowboat saved", len(asset.objects), "objects", sum(len(o.data.polygons) for o in asset.objects))
