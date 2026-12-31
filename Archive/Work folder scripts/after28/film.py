# blender -b --factory-startup --python film.py -- <pic folder> <out.mp4> <from second> "name|caption|start|length" ...
import bpy, sys, os
a = sys.argv[sys.argv.index('--') + 1:]; folder, out, clips = a[0], a[1], a[2:]; FPS = 24
s = bpy.context.scene; s.render.fps = FPS; s.render.resolution_x = 960; s.render.resolution_y = 540; s.render.resolution_percentage = 100
ed = s.sequence_editor_create(); strips = ed.strips if hasattr(ed, 'strips') else ed.sequences; at = 1
for c in clips:
    name, cap, start, length = c.split('|'); sub, name = name.split('/'); start = float(start); length = float(length)
    times = [float(x) for x in open(os.path.join(folder, sub, 'pics', name + '.txt')).read().split()]; n = int(length * FPS); files = []; k = 0
    for f in range(n):
        t = start + f / FPS
        while k + 1 < len(times) and times[k + 1] <= t: k += 1
        p = '%s_%03d.jpg' % (name, k)
        if not os.path.exists(os.path.join(folder, sub, 'pics', p)): break
        files.append(p)
    if not files: print('NO PICTURES', name); continue
    im = strips.new_image(name, os.path.join(folder, sub, 'pics', files[0]), 1, at)
    for p in files[1:]: im.elements.append(p)
    e = im.elements[0]; w = e.orig_width or 960; h = e.orig_height or 540; im.transform.scale_x = im.transform.scale_y = max(960 / w, 540 / h) if w != 960 else 1
    try: im.frame_final_duration = len(files)
    except Exception: im.right_handle = at + len(files)
    im.color_multiply = 1.35
    fn = strips.new_effect
    try: tx = fn(name + 't', 'TEXT', 2, at, length=len(files))
    except TypeError: tx = fn(name + 't', 'TEXT', 2, at, frame_end=at + len(files))
    tx.text = cap; tx.font_size = 26; tx.location = (0.5, 0.05); tx.use_shadow = True; tx.color = (1, 1, 1, 1)
    for q, v in (('anchor_x', 'CENTER'), ('anchor_y', 'BOTTOM'), ('alignment_x', 'CENTER')):
        try: setattr(tx, q, v)
        except Exception: pass
    print('CLIP', name, len(files), 'pictures', w, h); at += len(files)
s.frame_start = 1; s.frame_end = at - 1; r = s.render; s.view_settings.view_transform = 'Standard'
try: r.image_settings.media_type = 'VIDEO'
except Exception: pass
r.image_settings.file_format = 'FFMPEG'; r.ffmpeg.format = 'MPEG4'; r.ffmpeg.codec = 'H264'; r.ffmpeg.constant_rate_factor = 'MEDIUM'; r.ffmpeg.gopsize = 24; r.filepath = out; r.use_file_extension = False; r.use_sequencer = True
bpy.ops.render.render(animation=True); print('FILM', os.path.getsize(out) // 1024, 'KB', (at - 1) / FPS, 's')
