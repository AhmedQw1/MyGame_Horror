import bpy,sys
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=sys.argv[sys.argv.index('--')+1])
# highest point for slices front to back, in the middle of the seat
v=[o.matrix_world@x.co for o in bpy.data.objects if o.type=='MESH' for x in o.data.vertices]
print('BOX',[round(min(p[i] for p in v),3) for i in range(3)],[round(max(p[i] for p in v),3) for i in range(3)])
y0=min(p.y for p in v);y1=max(p.y for p in v)
for k in range(12):
    a=y0+(y1-y0)*k/12;b=y0+(y1-y0)*(k+1)/12;s=[p.z for p in v if a<=p.y<=b and abs(p.x)<.2]
    if s:print('SLICE y %.2f..%.2f top %.2f low %.2f'%(a,b,max(s),min(s)))
