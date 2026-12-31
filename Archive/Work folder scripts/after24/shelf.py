import bpy,sys,collections
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=sys.argv[sys.argv.index('--')+1])
h=collections.Counter();lo=[9]*3;hi=[-9]*3
for o in bpy.data.objects:
    if o.type!='MESH':continue
    m=o.data
    for v in m.vertices:
        w=o.matrix_world@v.co
        for i in range(3):lo[i]=min(lo[i],w[i]);hi[i]=max(hi[i],w[i])
    n3=o.matrix_world.to_3x3()
    for p in m.polygons:
        n=(n3@p.normal).normalized()
        if n.z>.95:h[round((o.matrix_world@p.center).z,4)]+=p.area*n3.determinant()**(2/3)
print('BOX',[round(x,3) for x in lo],[round(x,3) for x in hi]);print('TOPS',sorted((k,round(v,3)) for k,v in h.items() if v>.03))
