import bpy,sys,numpy as np
A=sys.argv[sys.argv.index('--')+1]
for f in ('Characters/Mannequin_stand','Props/dressform'):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{A}/{f}.fbx'); o=next(x for x in bpy.data.objects if x.type=='MESH'); print('MATRIX',o.matrix_world.to_euler(),o.matrix_world.to_scale())
    P=np.array([o.matrix_world@v.co for v in o.data.vertices]); print('N',len(P),P.min(0).round(3),P.max(0).round(3))
    for z in np.arange(P[:,2].min()+.02,P[:,2].max(),.05 if 'stand' in f else .06):
        s=P[abs(P[:,2]-z)<.012]
        if 'stand' in f and z<1.5: t=s[abs(s[:,0])<.17+max(0,z-1.3)*.0]
        else: t=s
        if len(t): c=t[abs(t[:,0])<.03]; print('Z %.2f x %.3f %.3f y %.3f %.3f | middle y %s | all x %.3f %.3f'%(z,t[:,0].min(),t[:,0].max(),t[:,1].min(),t[:,1].max(),(c[:,1].min().round(3),c[:,1].max().round(3)) if len(c) else '-',s[:,0].min(),s[:,0].max()))
