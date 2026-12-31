import bpy,sys,os
for n in ('steel_frame_shelves_03','Shelf_01','worn_metal_rack'):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=os.path.join(sys.argv[-1],n+'.fbx')); h={}
    for o in bpy.data.objects:
        if o.type!='MESH': continue
        for p in o.data.polygons:
            m=o.matrix_world; nn=(m.to_3x3()@p.normal).normalized()
            if nn.z>.95:
                z=round((m@p.center).z,2); a=p.area*(m.to_scale()[0]**2); h[z]=h.get(z,0)+a
    print('BOARD',n,sorted([(z,round(a,2)) for z,a in h.items() if a>.08]))
