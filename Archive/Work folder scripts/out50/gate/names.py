import bpy,os
P="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Art/Props/"
for n in ("Fir0_0","Fir2_0","Fern0","Grass0","Grass2","Shrub0","Shrub2","RockA0","RockB1","Tuft0","Weed0","Herb0","dead_tree_trunk","dead_tree_trunk_02","tree_stump_01"):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=P+n+'.fbx')
    for o in bpy.data.objects:
        if o.type=='MESH': print('N',n,o.name,[m.name if m else None for m in o.data.materials],[round(x,2) for x in o.dimensions],len(o.data.polygons),[round(x,2) for x in o.scale])
