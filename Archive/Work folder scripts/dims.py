import bpy,sys,os
from mathutils import Vector
d=sys.argv[-1]
skip=('Fir','Fern','Grass','Rock','Herb','Shrub','Tuft','Weed','Van','Arms')
for f in sorted(os.listdir(d)):
    if not f.endswith('.fbx') or f.startswith(skip): continue
    bpy.ops.wm.read_factory_settings(use_empty=True)
    try: bpy.ops.import_scene.fbx(filepath=os.path.join(d,f))
    except Exception as e: print('DIM',f,'ERR'); continue
    a=[o.matrix_world@Vector(c) for o in bpy.data.objects if o.type=='MESH' for c in o.bound_box]
    if not a: continue
    s=[max(p[i] for p in a)-min(p[i] for p in a) for i in range(3)]; t=sum(len(o.data.polygons) for o in bpy.data.objects if o.type=='MESH')
    print('DIM %s %.2f x %.2f z %.2f h %d'%(f[:-4],s[0],s[1],s[2],t))
