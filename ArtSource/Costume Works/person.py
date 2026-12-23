# The player: the plain worker becomes the night shift. Run with Blender in the background: person.py -- person
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from people import *
from mathutils.bvhtree import BVHTree
import bmesh, random
from mathutils import noise
random.seed(4); T = A + '/person_tex'
arm, ms = load(A + '/../skf/worker.glb'); mesh = flat(arm, ms); keep = rename(arm, mesh); strip(arm, mesh, keep); tpose(arm); bake_pose(arm, mesh)
lo = min(v.co.z for v in mesh.data.vertices); c = arm.data.bones['pelvis'].head_local; mesh.parent = None; arm.location = mesh.location = (-c.x, -c.y, -lo); only(arm, mesh); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); mesh.parent = arm
B = {b.name: b.head_local.copy() for b in arm.data.bones}; print({k: [round(x, 3) for x in v] for k, v in B.items() if k[-2:] != '_r' and k[:3] not in ('ind', 'mid', 'rin', 'pin', 'thu')})
names = [s.material.name.split('.')[0] for s in mesh.material_slots]; print(list(enumerate(names)))
KIND = {'Material': None}
def slot(n, k=0): return [i for i, s in enumerate(mesh.material_slots) if s.material.name.startswith(n)]
OVER, STRAP, SHOE, SHIRT = slot('Material.010'), slot('Material.012'), [], slot('shirt'); HEAD, BODY, ARM, LEG, NAIL, EYE, OBJ = slot('Std_Skin_Head'), slot('Std_Skin_Body'), slot('Std_Skin_Arm'), slot('Std_Skin_Leg'), slot('Std_Nails'), slot('Std_Eye'), slot('obj_default')
for i in range(len(names)):
    P = [mesh.data.vertices[v].co for p in mesh.data.polygons if p.material_index == i for v in p.vertices]
    if P: print(i, names[i], 'z', round(min(p.z for p in P), 2), round(max(p.z for p in P), 2), 'x', round(min(p.x for p in P), 2), round(max(p.x for p in P), 2), 'y', round(min(p.y for p in P), 2), round(max(p.y for p in P), 2))
exec(open(A + '/person_gear.py').read())
exec(open(A + '/person_bake.py').read())
