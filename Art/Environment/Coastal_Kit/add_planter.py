import bpy, math, random
from mathutils import Vector

def make_planter(scene):
    rng=random.Random(17)
    coll=bpy.data.collections.new("ENV_Coast_Planter")
    scene.collection.children.link(coll)
    def material(name,rgb):
        m=bpy.data.materials.get(name)
        if m: return m
        def lin(c):
            c=c/255
            return c/12.92 if c<.04045 else ((c+.055)/1.055)**2.4
        m=bpy.data.materials.new(name)
        m.diffuse_color=tuple(lin(c) for c in rgb)+(1,)
        m.use_nodes=True
        bs=next(n for n in m.node_tree.nodes if n.type=="BSDF_PRINCIPLED")
        bs.inputs["Base Color"].default_value=m.diffuse_color
        bs.inputs["Roughness"].default_value=.78
        return m
    timber=material("Coast | Timber 0",(153,93,49))
    light=material("Coast | Timber 1",(170,108,59))
    soil=material("Coast | Planter soil",(91,65,40))
    leaves=[material("Coast | Low foliage %d"%i,c) for i,c in enumerate([(72,118,40),(97,145,47),(115,157,55)])]
    def mesh(name,v,f,m,bevel=0):
        data=bpy.data.meshes.new(name+"_Mesh")
        data.from_pydata(v,[],f)
        data.update()
        ob=bpy.data.objects.new(name,data)
        coll.objects.link(ob)
        data.materials.append(m)
        if bevel:
            mod=ob.modifiers.new("Edge bevel","BEVEL")
            mod.width=bevel
            mod.segments=1
        return ob
    faces=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
    def box(name,c,d,m):
        x,y,z=c
        a,b,h=(t/2 for t in d)
        v=[(x+i*a,y+j*b,z+k*h) for k in (-1,1) for j in (-1,1) for i in (-1,1)]
        mesh(name,v,faces,m,.015)
    box("Planter_Base",(0,0,.08),(1.40,.80,.16),timber)
    for z in (.24,.46):
        for y in (-.38,.38): box("Planter_Side",(0,y,z),(1.43,.09,.20),light)
        for x in (-.67,.67): box("Planter_End",(x,0,z),(.09,.70,.20),timber)
    box("Planter_Soil",(0,0,.48),(1.25,.64,.10),soil)
    for i,x in enumerate((-.40,0,.40)):
        v=[]
        n=7
        for z,r in ((.50,.19),(.69,.31),(.91,.20),(1.0,.055)):
            for j in range(n):
                a=2*math.pi*j/n
                rr=r*rng.uniform(.88,1.12)
                v.append((x+rr*math.cos(a),rr*math.sin(a),z+rng.uniform(-.025,.025)))
        f=[(k*n+j,k*n+(j+1)%n,(k+1)*n+(j+1)%n,(k+1)*n+j) for k in range(3) for j in range(n)]
        f.extend([tuple(range(n-1,-1,-1)),tuple(3*n+j for j in range(n))])
        mesh("Planter_LowFoliage",v,f,leaves[i])
    return coll
