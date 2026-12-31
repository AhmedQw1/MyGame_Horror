import bpy,sys,collections
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=sys.argv[-1])
for o in bpy.data.objects:
    if o.type!='MESH' or 'Body' not in o.name: continue
    me=o.data; mw=o.matrix_world; P=[mw@v.co for v in me.vertices]
    print('OBJ',o.name,len(P),[m.name for m in me.materials])
    key={};up=[];on=[]
    def top(i):
        while up[i]!=i: up[i]=up[up[i]]; i=up[i]
        return i
    for v in P:
        k=(round(v.x*2000),round(v.y*2000),round(v.z*2000))
        if k not in key: key[k]=len(up); up.append(len(up))
        on.append(key[k])
    for f in me.polygons:
        a=[top(on[i]) for i in f.vertices]
        for b in a[1:]: up[top(b)]=top(a[0])
    box={};n=collections.Counter();mat=collections.defaultdict(set)
    for f in me.polygons:
        t=top(on[f.vertices[0]]); n[t]+=1; mat[t].add(me.materials[f.material_index].name)
        for i in f.vertices:
            v=P[i]; b=box.setdefault(t,[9,9,9,-9,-9,-9])
            for a in range(3): b[a]=min(b[a],v[a]); b[a+3]=max(b[a+3],v[a])
    for t,b in sorted(box.items(),key=lambda q:-n[q[0]]):
        if b[5]>1.75 and (b[5]-b[2])<0.5 and max(abs(b[1]),abs(b[4]))>1.2 and n[t]>3: print('ISL',n[t],mat[t],' '.join('%.3f'%x for x in b))
