import bpy, math, random, os
from mathutils import Vector
base = r"C:\Projects\LOST ISLAND\Art\Environment\Palm"
os.makedirs(base, exist_ok=True)
rng = random.Random(42)
col = bpy.data.collections.new("ENV_Nature_Palm_A")
bpy.context.scene.collection.children.link(col)
def material(name, rgb):
    m=bpy.data.materials.new(name)
    m.diffuse_color=(*rgb,1)
    m.use_nodes=True
    p=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
    p.inputs['Base Color'].default_value=(*rgb,1)
    p.inputs['Roughness'].default_value=.8
    return m
wood=[material("Palm_Bark_"+str(i),c) for i,c in enumerate([(.29,.13,.049),(.38,.19,.072),(.23,.092,.032)])]
green=[material("Palm_Frond_"+str(i),c) for i,c in enumerate([(.12,.34,.025),(.21,.45,.035),(.07,.24,.018),(.16,.39,.027)])]
def mesh(name,vs,fs,mats,indices):
    me=bpy.data.meshes.new(name)
    me.from_pydata(vs,[],fs)
    me.update()
    ob=bpy.data.objects.new(name,me)
    col.objects.link(ob)
    for m in mats: me.materials.append(m)
    for p,i in zip(me.polygons,indices): p.material_index=i
    return ob
def center(t):
    return Vector((.72*math.sin(t*1.65),.12*t,5.6*t))
vs=[]; fs=[]; mi=[]
N=9
levels=[]
for j in range(10):
    t=j/10
    levels.extend([(t,1.0),(t+.072,.91)])
levels.append((1, .85))
for t,f in levels:
    r=(.29+.23*(1-t)**3)*f
    c=center(t)
    for k in range(N):
        a=2*math.pi*k/N
        vs.append(tuple(c+Vector((r*math.cos(a),r*math.sin(a),0))))
for j in range(len(levels)-1):
    for k in range(N):
        fs.append((j*N+k,j*N+(k+1)%N,(j+1)*N+(k+1)%N,(j+1)*N+k))
        mi.append(2 if j%2 else (1 if k%3==0 else 0))
fs.extend([tuple(reversed(range(N))),tuple((len(levels)-1)*N+k for k in range(N))]);mi.extend([0,0])
mesh("Palm_Trunk",vs,fs,wood,mi)
top=center(1)
for i in range(10):
    upper=i>=7
    a=(i if not upper else i-7)*2*math.pi/(7 if not upper else 3)+(0 if not upper else .42)
    d=Vector((math.cos(a),math.sin(a),0))
    side=Vector((-math.sin(a),math.cos(a),0))
    length=rng.uniform(2.15,2.55) if not upper else rng.uniform(1.4,1.85)
    width=1.5*(rng.uniform(.53,.66) if not upper else .43)
    vs=[];fs=[];mi=[]
    steps=[0,.17,.34,.47,.50,.67,.70,.84,1]
    widths=[.05,.65,1,.91,.59,.78,.43,.53,.015]
    for t,w in zip(steps,widths):
        c=top+d*(length*t)+Vector((0,0,(1.15 if upper else .65)*math.sin(math.pi*t)+( .65*t if upper else -.85*t*t)))
        w*=width
        vs.extend([tuple(c-side*w+Vector((0,0,-w*.32))),tuple(c+Vector((0,0,w*.17))),tuple(c+side*w+Vector((0,0,-w*.32)))])
    for j in range(len(steps)-1):
        b=j*3
        fs.extend([(b,b+3,b+4,b+1),(b+1,b+4,b+5,b+2)])
        mi.extend([1 if i%3 else 3,0 if i%2 else 2])
    mesh("Palm_Frond_%02d"%i,vs,fs,green,mi)
bpy.ops.object.select_all(action='DESELECT')
for o in col.objects: o.select_set(True)
bpy.context.view_layer.objects.active=col.objects[0]
bpy.data.libraries.write(os.path.join(base,"ENV_Nature_Palm_A.blend"),{col})
bpy.ops.export_scene.fbx(filepath=os.path.join(base,"ENV_Nature_Palm_A.fbx"),use_selection=True,apply_unit_scale=True,add_leaf_bones=False)
print("Palm saved",len(col.objects))
