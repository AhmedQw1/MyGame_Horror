import bpy,sys
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=sys.argv[sys.argv.index('--')+1])
o=bpy.data.objects['Hush']; m=o.data; M=o.matrix_world
idx=[i for i,x in enumerate(m.materials) if x.name=='HushApron'][0]
ap={v for p in m.polygons if p.material_index==idx for v in p.vertices}
# islands
adj={}
for p in m.polygons:
    if p.material_index==idx:
        for a in p.vertices: adj.setdefault(a,set()).update(p.vertices)
seen=set(); isl=[]
for v in adj:
    if v in seen: continue
    st=[v]; c=[]; seen.add(v)
    while st:
        a=st.pop(); c.append(a)
        for b in adj[a]:
            if b not in seen: seen.add(b); st.append(b)
    isl.append(c)
for c in isl:
    P=[M@m.vertices[v].co for v in c]
    print('ISL',len(c),[round(min(q[k] for q in P),3) for k in range(3)],[round(max(q[k] for q in P),3) for k in range(3)])
gn={g.index:g.name for g in o.vertex_groups}
for z in [0.45,0.6,0.75,0.9,1.05,1.2,1.3,1.4,1.5,1.6,1.7]:
    a=[M@m.vertices[v].co for v in ap if abs((M@m.vertices[v].co).z-z)<0.03]
    b=[M@v.co for v in m.vertices if v.index not in ap and abs((M@v.co).z-z)<0.03 and abs((M@v.co).x)<0.4]
    r=lambda s:(len(s),[round(min(q[k] for q in s),3) for k in (0,1)],[round(max(q[k] for q in s),3) for k in (0,1)]) if s else None
    w={}
    for v in ap:
        if abs((M@m.vertices[v].co).z-z)<0.03:
            for g in m.vertices[v].groups: w[gn[g.group]]=w.get(gn[g.group],0)+g.weight
    t=sum(w.values()) or 1
    print('Z',z,'apron',r(a),'body',r(b),{k:round(x/t,2) for k,x in w.items() if x/t>0.02})
# front profile over x at some heights
for z in [0.5,0.8,1.1,1.35]:
    row={}
    for v in ap:
        q=M@m.vertices[v].co
        if abs(q.z-z)<0.05: row.setdefault(round(q.x/0.04)*0.04,[]).append(q.y)
    print('ROW',z,[(round(k,2),round(min(v),3),round(max(v),3)) for k,v in sorted(row.items())])
sc=bpy.context.scene
for s in o.material_slots: pass
import math
cols={'Hush':(0.8,0.6,0.5,1),'HushApron':(0.25,0.12,0.06,1),'HushTape':(0.8,0.7,0.1,1)}
for x in m.materials: x.diffuse_color=cols.get(x.name,(0.2,0.2,0.2,1))
sc.render.engine='BLENDER_WORKBENCH'; sc.display.shading.color_type='MATERIAL'; sc.display.shading.show_cavity=True
sc.render.resolution_x=600; sc.render.resolution_y=900
for i,(x,y) in enumerate([(0,-5),(3.5,-3.5),(5,0.001),(0,5)]):
    c=bpy.data.objects.new('c%d'%i,bpy.data.cameras.new('c')); sc.collection.objects.link(c); c.data.type='ORTHO'; c.data.ortho_scale=2.8; c.location=(x,y,1.35)
    d=Vector((0,0,1.35))-c.location; c.rotation_euler=d.to_track_quat('-Z','Y').to_euler(); sc.camera=c; sc.render.filepath=sys.argv[-1]+'/s%d.png'%i; bpy.ops.render.render(write_still=True)
