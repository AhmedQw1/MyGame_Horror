# Simplifies each Poly Haven model and saves it as FBX plus packed textures for Unity.
import bpy, sys, os, json, math
import numpy as np
A=sys.argv[sys.argv.index('--')+1]; OUT=os.path.join(A,'out','Props'); os.makedirs(OUT,exist_ok=True)
budget=json.load(open(os.path.join(A,'models_budget.json')))
info={}
def pixels(img):
    if max(img.size)>2048: img.scale(2048,2048*img.size[1]//img.size[0])
    w,h=img.size; a=np.empty(w*h*4,np.float32); img.pixels.foreach_get(a); return a.reshape(h,w,4)
def save(arr,path,jpg):
    h,w=arr.shape[:2]; im=bpy.data.images.new('x',w,h,alpha=not jpg); im.colorspace_settings.name='Non-Color'
    im.pixels.foreach_set(arr.astype(np.float32).ravel()); im.filepath_raw=path; im.file_format='JPEG' if jpg else 'PNG'; im.save(); bpy.data.images.remove(im)
for name,tris in budget.items():
    src=os.path.join(A,'ph',name,name+'.gltf')
    if not os.path.exists(src): src=os.path.join(A,'..','skf',name+'.glb')
    if not os.path.exists(src): print('MISSING',name); continue
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=src)
    for x in list(bpy.data.objects):
        if x.name.split('.')[0] in ('Cube','Light','Camera','Icosphere') and src.endswith('glb'): bpy.data.objects.remove(x)
    ms=[o for o in bpy.context.scene.objects if o.type=='MESH']
    bpy.ops.object.select_all(action='DESELECT')
    for o in ms: o.select_set(True)
    bpy.context.view_layer.objects.active=ms[0]
    bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    if len(ms)>1: bpy.ops.object.join()
    o=bpy.context.view_layer.objects.active; o.name=name
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    for x in list(bpy.context.scene.objects):
        if x!=o: bpy.data.objects.remove(x)
    if o.data.shape_keys: o.shape_key_clear()
    n=sum(len(p.vertices)-2 for p in o.data.polygons)
    if n>tris*1.05:
        m=o.modifiers.new('d','DECIMATE'); m.ratio=tris/n; m.use_collapse_triangulate=True
        bpy.ops.object.modifier_apply(modifier='d')
    vs=np.empty(len(o.data.vertices)*3,np.float32); o.data.vertices.foreach_get('co',vs); vs=vs.reshape(-1,3)
    lo,hi=vs.min(0),vs.max(0)
    mats=[]
    for i,s in enumerate(o.material_slots):
        m=s.material; key=name if len(o.material_slots)==1 else f'{name}_{i}'
        e={'key':key,'alpha':False}
        if m and m.node_tree:
            p=next((x for x in m.node_tree.nodes if x.type=='BSDF_PRINCIPLED'),None)
            def up(sock):
                st=[sock]; 
                while st:
                    k=st.pop()
                    for l in k.links:
                        if l.from_node.type=='TEX_IMAGE': return l.from_node.image
                        st+=[q for q in l.from_node.inputs]
            c,nr,rg=up(p.inputs['Base Color']),up(p.inputs['Normal']),up(p.inputs['Roughness'])
            if c:
                a=pixels(c); al=up(p.inputs['Alpha'])
                if al is not None and p.inputs['Alpha'].is_linked and a[...,3].min()<0.5: e['alpha']=True
                save(a,os.path.join(OUT,key+('_color.png' if e['alpha'] else '_color.jpg')),not e['alpha'])
            else: e['flat']=list(p.inputs['Base Color'].default_value)
            if nr: save(pixels(nr),os.path.join(OUT,key+'_normal.jpg'),True); e['normal']=True
            if rg:
                a=pixels(rg); q=np.zeros_like(a); q[...,0]=a[...,2]; q[...,1]=a[...,0]; q[...,3]=1-a[...,1]
                save(q[::2,::2],os.path.join(OUT,key+'_mask.png'),False); e['mask']=True
            e['trans']=float(p.inputs['Transmission Weight'].default_value)
            m.name=key
        mats.append(e)
    info[name]={'min':[float(x) for x in lo],'max':[float(x) for x in hi],'tris':sum(len(p.vertices)-2 for p in o.data.polygons),'mats':mats}
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,name+'.fbx'),use_selection=True,object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,mesh_smooth_type='FACE',use_tspace=False,path_mode='STRIP',bake_anim=False)
    print('OK',name,n,'->',info[name]['tris'],'size',[round(float(hi[i]-lo[i]),2) for i in range(3)],len(mats),'mats',[m['key'] for m in mats if m['alpha'] or m.get('trans',0)>0.1])
json.dump(info,open(os.path.join(A,'out','props.json'),'w'))
