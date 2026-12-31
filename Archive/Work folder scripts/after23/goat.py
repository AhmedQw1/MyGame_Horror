import bpy
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=r'C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Art/Props/SuitGoat_Hung.fbx')
o=next(o for o in bpy.data.objects if o.type=='MESH'); me=o.data; me.transform(o.matrix_world); o.matrix_world.identity(); me.update()
co=[v.co for v in me.vertices]
for a in range(3): print('DIM','xyz'[a],round(min(c[a] for c in co),2),round(max(c[a] for c in co),2))
from mathutils.bvhtree import BVHTree
t=BVHTree.FromPolygons(co,[p.vertices for p in me.polygons])
for y in [i*0.05-0.45 for i in range(19)]:
    h=t.ray_cast(Vector((0.02,y,4)),Vector((0,0,-1)))[0]; print('TOP',round(y,2),None if h is None else round(h.z,2))
for z in (0.3,0.6,0.9,1.2,1.4,1.5,1.6,1.7,1.8):
    s=[c for c in co if abs(c.z-z)<.05]; m=[c for c in s if abs(c.x)<.15] or s
    print('AT',z,'x',round(min(c.x for c in s),2),round(max(c.x for c in s),2),'middle y',round(min(c.y for c in m),2),round(max(c.y for c in m),2))
