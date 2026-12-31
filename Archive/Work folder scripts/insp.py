import bpy,sys
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath='skf/worker.glb')
for m in bpy.data.materials: print('MAT',m.name,[ (n.image.name,tuple(n.image.size)) for n in (m.node_tree.nodes if m.use_nodes else []) if n.type=='TEX_IMAGE'])
for o in bpy.data.objects:
    if o.type=='MESH': print('OBJ',o.name,len(o.data.polygons),[s.name for s in o.material_slots],[u.name for u in o.data.uv_layers],[round(x,2) for x in o.dimensions])
