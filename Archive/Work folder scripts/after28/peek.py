import bpy, sys
a = sys.argv[sys.argv.index('--') + 1:]; s = bpy.context.scene; s.render.resolution_x = 640; s.render.resolution_y = 360; s.render.resolution_percentage = 100; s.view_settings.view_transform = 'Standard'; ed = s.sequence_editor_create(); st = ed.strips if hasattr(ed, 'strips') else ed.sequences
m = st.new_movie('m', a[0], 1, 1); m.transform.scale_x = m.transform.scale_y = 640 / 960; print('MOVIE', m.frame_final_duration)
for i, f in enumerate(a[2:]): s.frame_set(int(f)); s.render.image_settings.file_format = 'JPEG'; s.render.filepath = a[1] + '/k_%02d.jpg' % i; bpy.ops.render.render(write_still=True)
