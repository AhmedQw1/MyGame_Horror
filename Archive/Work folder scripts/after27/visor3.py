import bpy, sys
from mathutils import Vector
bpy.ops.wm.open_mainfile(filepath=sys.argv[sys.argv.index('--')+1])
o=bpy.data.objects['Body']; me=o.data; M=o.matrix_world; n=0
for p in me.polygons:
    c=[M@me.vertices[i].co for i in p.vertices]
    if all(.25<abs(v.x)<.74 and 1.778<v.z<1.962 and -1.768<v.y<-1.606 for v in c): n+=1; print('F',len(p.vertices),me.materials[p.material_index].name,[tuple(round(a,3) for a in v) for v in c])
print('N',n)
