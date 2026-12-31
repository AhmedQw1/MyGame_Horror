import bpy, sys
from mathutils import Vector
bpy.ops.wm.open_mainfile(filepath=sys.argv[sys.argv.index('--')+1])
for o in sorted(bpy.data.objects, key=lambda o:o.name):
    if o.type!='MESH': print('OBJ',o.name,o.type,[round(v,2) for v in o.location]); continue
    b=[o.matrix_world@Vector(c) for c in o.bound_box]; lo=[round(min(p[i] for p in b),3) for i in range(3)]; hi=[round(max(p[i] for p in b),3) for i in range(3)]
    print('MESH',o.name,len(o.data.vertices),lo,hi,[m.name if m else None for m in o.data.materials][:12],'hidden' if o.hide_render else '')
