# All movement clips on the shared skeleton in one file.
import bpy, sys, os, glob
A = os.path.dirname(os.path.abspath(__file__)); OUT = A + '/out/Characters'
bpy.ops.wm.read_factory_settings(use_empty=True)
base = None; keep = []
for f in sorted(glob.glob(A + '/../anim/*.glb')):
    n = os.path.basename(f)[:-4]
    if n in ('model', 'base', 'jay', 'sophia', 'sintel', 'mannequin-female'): continue
    before = set(bpy.data.objects); acts = set(bpy.data.actions); bpy.ops.import_scene.gltf(filepath=f)
    new = [o for o in bpy.data.objects if o not in before]; arm = next(o for o in new if o.type == 'ARMATURE'); a = [x for x in bpy.data.actions if x not in acts]
    if n == 'rest-pose' or base is None and n == 'angry': pass
    a[0].name = n; a[0].use_fake_user = True; keep.append(n)
    if base is None: base = arm; arm.name = 'Moves'; new.remove(arm)
    for o in new: bpy.data.objects.remove(o)
base.animation_data_clear()
for p in base.pose.bones: p.matrix_basis.identity()
bpy.context.scene.render.fps = 24
base.animation_data_create()
for n in keep:
    a = bpy.data.actions[n]; t = base.animation_data.nla_tracks.new(); t.name = n; s = t.strips.new(n, int(a.frame_range[0]), a); s.name = n
    try: s.action_slot = a.slots[0]
    except Exception as e: print('slot', e)
bpy.ops.object.select_all(action='DESELECT'); base.select_set(True); bpy.context.view_layer.objects.active = base
bpy.ops.export_scene.fbx(filepath=OUT + '/Moves.fbx', use_selection=True, object_types={'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=True, bake_anim_simplify_factor=0.3, bake_anim_step=1.0)
print('MOVES', len(keep), {n: round(bpy.data.actions[n].frame_range[1]) for n in keep}, os.path.getsize(OUT + '/Moves.fbx') // 1024, 'KB', 'fps', bpy.context.scene.render.fps)
