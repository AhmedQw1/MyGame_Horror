import aud, sys, os, glob, numpy as np, wave
src, out = sys.argv[sys.argv.index('--') + 1:]; os.makedirs(out, exist_ok=True)
for f in sorted(glob.glob(src + '/*.*')):
    try: s = aud.Sound(f); d = s.data(); r, c = s.specs
    except Exception as e: print('BAD', f, e); continue
    m = d.mean(1) if d.ndim > 1 else d; t = np.arange(len(m)) / r; hop = int(r * .01); e = np.array([np.sqrt((m[i:i + hop] ** 2).mean()) for i in range(0, len(m) - hop, hop)]); sp = np.abs(np.fft.rfft(m)); fr = np.fft.rfftfreq(len(m), 1 / r); print('MADE %-24s %.2fs rate %d ch %d peak %.2f rms %.3f center %d Hz  ' % (os.path.basename(f), len(m) / r, r, c, np.abs(m).max(), np.sqrt((m ** 2).mean()), (sp * fr).sum() / sp.sum()) + ''.join(' .:-=+*#%@'[min(9, int(v / max(e.max(), 1e-6) * 9.9))] for v in e))
    w = wave.open(out + '/' + os.path.splitext(os.path.basename(f))[0] + '.wav', 'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(int(r)); w.writeframes((np.clip(m, -1, 1) * 32767).astype('<i2').tobytes()); w.close()
