import bpy,sys
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=sys.argv[sys.argv.index('--')+1])
for o in bpy.data.objects:
    print('OBJ',o.name,o.type,o.parent.name if o.parent else None,[round(v,3) for v in o.dimensions],[round(v,3) for v in o.scale])
    if o.type=='MESH':
        m=o.data; print('  verts',len(m.vertices),'polys',len(m.polygons),'mats',[x.name for x in m.materials],'uv',[u.name for u in m.uv_layers],'groups',len(o.vertex_groups))
        for i,mt in enumerate(m.materials):
            vs={v for p in m.polygons if p.material_index==i for v in p.vertices}
            if not vs: continue
            c=[o.matrix_world@m.vertices[v].co for v in vs]
            g={}
            for v in vs:
                for w in m.vertices[v].groups: g[o.vertex_groups[w.group].name]=g.get(o.vertex_groups[w.group].name,0)+w.weight
            print('  mat',mt.name,'verts',len(vs),'min',[round(min(a[k] for a in c),3) for k in range(3)],'max',[round(max(a[k] for a in c),3) for k in range(3)],sorted([(k,round(x,1)) for k,x in g.items()],key=lambda t:-t[1])[:12])
    if o.type=='ARMATURE':
        for b in o.data.bones: print('  bone',b.name,b.parent.name if b.parent else None,[round(x,3) for x in (o.matrix_world@b.head_local)],[round(x,3) for x in (o.matrix_world@b.tail_local)])
print('ACT',[(a.name,[round(x) for x in a.frame_range]) for a in bpy.data.actions])
