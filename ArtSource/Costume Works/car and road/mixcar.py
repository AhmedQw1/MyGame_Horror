# Mixes the game's sounds from free recordings (all CC0) and a few made tones.
# blender -b --factory-startup --python mix.py -- <recordings> <out folder> [names]
import aud, numpy as np, sys, os, glob, wave
a = sys.argv[sys.argv.index('--') + 1:]
ROOT, OUT, ONLY = a[0], a[1], set(a[2:])
SR = 44100
rng = np.random.default_rng(7)
index = {}
for f in glob.glob(ROOT + '/**/*', recursive=True):
    if f.lower().rsplit('.', 1)[-1] in ('wav', 'ogg', 'mp3', 'flac') and '__MACOSX' not in f:
        p = f.replace('\\', '/'); k = os.path.splitext(os.path.basename(p))[0].lower().replace('sfx100v2_', 's2_')
        pack = 'cr' if 'creature' in p else 'wm' if 'wood-metal' in p else 'wa' if 'water-splash' in p else 'ki' if 'interface' in p else 'kr' if 'RPG' in p else 's1' if '100-CC0-SFX' in p else 'mo' if 'monster-sounds' in p else 'st' if 'steam' in p else 'om' if 'Owlish' in p else ''
        index[k if k.startswith('s2_') or not pack else pack + '/' + k] = f
cache = {}


def rec(name):
    """One recording, mono, 44.1 kHz, loudest point at 1."""
    if name not in cache:
        hit = index.get(name) or next((v for k, v in sorted(index.items()) if k.startswith(name)), None)
        if hit is None: raise KeyError(name)
        s = aud.Sound.file(hit); d = np.asarray(s.data(), dtype=np.float64); d = d.mean(axis=1) if d.ndim > 1 else d; r = float(s.specs[0])
        if abs(r - SR) > 1: d = np.interp(np.arange(0, len(d) - 1, r / SR), np.arange(len(d)), d)
        d = d - d.mean(); cache[name] = d / (np.abs(d).max() + 1e-9)
    return cache[name].copy()


def filt(x, hp=None, lp=None, order=3):
    n = len(x); pad = min(n, SR // 2); y = np.concatenate([x, np.zeros(pad)]); f = np.fft.rfftfreq(len(y), 1 / SR); g = np.ones_like(f)
    if hp: g *= 1 / np.sqrt(1 + (hp / np.maximum(f, 1e-3)) ** (2 * order))
    if lp: g *= 1 / np.sqrt(1 + (f / lp) ** (2 * order))
    return np.fft.irfft(np.fft.rfft(y) * g, len(y))[:n]


def pitch(x, p): return x if p == 1 else np.interp(np.arange(0, len(x) - 1, p), np.arange(len(x)), x)


def fade(x, i=0.004, o=0.02):
    x = x.copy(); n = min(len(x), max(1, int(i * SR))); m = min(len(x), max(1, int(o * SR))); x[:n] *= np.linspace(0, 1, n); x[-m:] *= np.linspace(1, 0, m); return x


def L(name, at=0.0, vol=1.0, p=1.0, hp=None, lp=None, cut=None, rev=False, i=0.004, o=0.03):
    x = rec(name) if isinstance(name, str) else name
    if cut: x = x[int(cut[0] * SR):int((cut[0] + cut[1]) * SR)]; x = x / (np.abs(x).max() + 1e-9)
    if rev: x = x[::-1]
    x = pitch(x, p)
    if hp or lp: x = filt(x, hp, lp); x = x / (np.abs(x).max() + 1e-9)
    return at, fade(x, i, o) * vol


def tone(f, dur, vol=1.0, shape=None, slide=None, wob=0.0):
    t = np.arange(int(dur * SR)) / SR; fr = np.full_like(t, f, dtype=float) if slide is None else f * (slide / f) ** (t / dur)
    if wob: fr = fr * (1 + wob * np.sin(2 * np.pi * 5.3 * t))
    x = np.sin(2 * np.pi * np.cumsum(fr) / SR); return x * (np.exp(-t * shape) if shape else 1) * vol


def noise(dur, hp=None, lp=None): x = filt(rng.standard_normal(int(dur * SR)), hp, lp); return x / np.abs(x).max()


def room(x, size=0.6, wet=0.3, lp=4500, seed=1):
    r = np.random.default_rng(seed); n = int(size * 2.2 * SR); t = np.arange(n) / SR; ir = r.standard_normal(n) * np.exp(-t * 6.9 / size); ir[:int(0.012 * SR)] = 0; ir = filt(ir, 160, lp, 1); ir /= np.sqrt((ir ** 2).sum())
    m = len(x) + n; w = np.fft.irfft(np.fft.rfft(x, m) * np.fft.rfft(ir, m), m); d = np.concatenate([x, np.zeros(n)]); return d * (1 - wet * 0.4) + w * wet


def join(layers, dur=None):
    n = max(int(at * SR) + len(x) for at, x in layers); n = max(n, int((dur or 0) * SR)); y = np.zeros(n)
    for at, x in layers: i = int(at * SR); y[i:i + len(x)] += x
    return y[:int(dur * SR)] if dur else y


def ring(layers, dur):
    """Layers on a circle: what runs over the end comes back at the start, so the loop has no seam."""
    n = int(dur * SR); y = np.zeros(n)
    for at, x in layers:
        i = int(at * SR)
        for k in range(0, len(x), n): part = x[k:k + n]; idx = (i + k + np.arange(len(part))) % n; y[idx] += part
    return y


def bed(name, dur, vol=1.0, p=1.0, hp=None, lp=None, cut=None, seam=0.5):
    """A long even recording made into a loop of exactly this length by overlapping its own copies."""
    x = rec(name) if isinstance(name, str) else name
    if cut: x = x[int(cut[0] * SR):int((cut[0] + cut[1]) * SR)]
    x = pitch(x, p); x = filt(x, hp, lp) if hp or lp else x; x = x / (np.abs(x).max() + 1e-9); s = min(int(seam * SR), len(x) // 3); n = int(dur * SR); step = len(x) - s; count = max(1, int(round(n / step))); y = np.zeros(n); g = np.ones(len(x)); g[:s] = np.sqrt(np.linspace(0, 1, s)); g[-s:] = np.sqrt(np.linspace(1, 0, s))
    if count * step < n: count += 1
    for c in range(count): idx = (int(c * n / count) + np.arange(len(x))) % n; np.add.at(y, idx, x * g)
    return (0.0, y / (np.abs(y).max() + 1e-9) * vol)


def bursts(name, thr=0.12, gap=0.12):
    """Start and length of every separate sound in a long recording."""
    x = rec(name); w = int(0.01 * SR); e = np.sqrt([np.mean(x[i:i + w] ** 2) for i in range(0, len(x) - w, w)]); e = e / e.max(); on = e > thr; out = []; start = None; last = 0
    for i, v in enumerate(on):
        if v:
            if start is None: start = i
            last = i
        elif start is not None and (i - last) * 0.01 > gap: out.append((max(0, start * 0.01 - 0.02), (last - start) * 0.01 + 0.08)); start = None
    if start is not None: out.append((max(0, start * 0.01 - 0.02), (last - start) * 0.01 + 0.08))
    return out


made = {}


def snd(name, *variants, loop=False, wet=0.0, size=0.6, level=0.9, stereo=False, lp=4500, soft=0.0):
    if ONLY and name not in ONLY: return
    for k, v in enumerate(variants):
        x = v() if callable(v) else join(v)
        if wet and not loop: x = room(x, size, wet, lp)
        if wet and loop: n = len(x); y = room(np.concatenate([x, x]), size, wet, lp); x = y[n:2 * n]
        if soft: x = np.tanh(x / np.abs(x).max() * (1 + soft * 4))
        x = x - x.mean(); x = x / (np.abs(x).max() + 1e-9) * level
        if not loop:
            e = np.abs(x) > 0.0025; last = len(e) - np.argmax(e[::-1]) if e.any() else len(x); x = fade(x[:min(len(x), last + 400)], 0.002, 0.03)
        if stereo:
            # a slightly different room for each ear
            n = len(x); src = np.concatenate([x, x]) if loop else x; l, r = room(src, 1.1, 0.45, 5000, 3), room(src, 1.1, 0.45, 5000, 4); x = np.stack([l[n:2 * n], r[n:2 * n]] if loop else [l, r], axis=1); x = x / np.abs(x).max() * level
        f = f"{OUT}/{name}{'' if len(variants) == 1 else '_' + str(k + 1)}.wav"; w = wave.open(f, 'wb'); w.setnchannels(2 if stereo else 1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(x, -1, 1) * 32767).astype('<i2').tobytes()); w.close()
        m = x.mean(axis=1) if stereo else x; e = [np.sqrt(np.mean(q ** 2)) for q in np.array_split(m, 24)]; top = max(e); sp = np.abs(np.fft.rfft(m)) ** 2; fr = np.fft.rfftfreq(len(m), 1 / SR); seam = abs(m[0] - m[-1]) if loop else 0
        print(f"SND {os.path.basename(f):22s} {len(m) / SR:6.2f}s rms {np.sqrt((m ** 2).mean()):.3f} centre {(sp * fr).sum() / sp.sum():6.0f} seam {seam:.3f} [{''.join(' .:-=+*#%@'[min(9, int(v / top * 9.99))] for v in e)}]")


# ---------- hands and things ----------
snd('click', [L('s2_switch_01', p=1.1)], [L('s2_switch_02', p=1.15)], [L('s1/switch_01', p=1.2)], level=0.7)
snd('no', [L('kr/metalclick', p=0.62, lp=2600), L('s1/switch_01', 0.05, 0.4, p=0.7, lp=1800)], level=0.7)
snd('pick_small', [L('kr/handlesmallleather', vol=0.8), L('kr/cloth4', 0.02, 0.5)], [L('kr/handlesmallleather2', vol=0.7), L('kr/cloth4', 0.0, 0.6, p=1.15)], [L('kr/bookplace1', 0.05, 0.35, p=1.3), L('kr/cloth4', 0, 0.6, p=0.9)], level=0.75)
snd('pick_big', [L('kr/cloth1'), L('om/step2', 0.1, 0.7), L('kr/dropleather', 0.12, 0.5)], [L('kr/cloth3', p=0.85), L('kr/dropleather', 0.08, 0.7, p=0.85), L('om/step1', 0.15, 0.6)], level=0.85)
snd('cloth', [L('kr/cloth1', p=0.9), L('kr/clothbelt2', 0.05, 0.2)], [L('kr/cloth3', p=0.9), L('kr/cloth2', 0.2, 0.7)], [L('kr/cloth2', p=0.8), L('kr/cloth1', 0.15, 0.7)], level=0.8)
snd('hook', [L('s1/metal_10', vol=0.8), L('wm/metal_hit_03', 0.06, 0.6), L('kr/cloth2', 0.02, 0.4)], [L('s1/metal_03', vol=0.8), L('wm/metal_hit_01', 0.08, 0.5), L('kr/cloth4', 0, 0.5)], wet=0.25)
snd('locker_open', [L('wm/metal_open_01', vol=1), L('s1/metal_02', 0.02, 0.35), L('s1/metal_05', 0.12, 0.3, p=0.8)], [L('wm/metal_open_01', p=0.9), L('kr/metallatch', 0, 0.4), L('s1/metal_07', 0.1, 0.35)], wet=0.2)
snd('locker_shut', [L('wm/metal_close_01'), L('wm/metal_slam_01', 0.02, 0.6)], [L('wm/metal_close_01', p=0.92), L('s1/metal_08', 0.02, 0.6)], wet=0.2)
snd('stitch', [L('kr/clothbelt', vol=0.5, p=0.8), L('kr/knifeslice2', 0.1, 0.5, p=0.7, lp=5000), L('kr/clothbelt2', 0.35, 0.6, p=0.75), L('kr/cloth2', 0.5, 0.5, p=0.8)], level=0.8)
snd('struggle', [L('kr/cloth1', p=1.2), L('kr/handlecoins', 0.02, 0.5, p=0.55), L('s1/metal_04', 0.05, 0.4)], [L('kr/cloth3', p=1.1), L('kr/handlecoins2', 0.03, 0.5, p=0.5), L('s1/metal_03', 0.08, 0.35, p=0.8)], [L('kr/cloth2', p=1.0), L('kr/handlecoins', 0.0, 0.4, p=0.5), L('wm/metal_hit_01', 0.1, 0.25, p=0.7)], wet=0.2)

# ---------- doors ----------
snd('door_open', [L('kr/metallatch', vol=0.4, p=0.8), L('s1/door_open', 0.02, 0.35, p=0.8), L('s1/door_01', 0.12, 0.55, p=1.25, cut=(0.2, 1.7), o=0.3), L('s2_door_03', 1.25, 0.14)], [L('kr/metallatch', vol=0.4, p=0.75), L('s1/door_02', 0.1, 0.5, p=1.2, cut=(0.1, 1.6), o=0.3)], [L('s1/door_open', vol=0.35, p=0.75), L('kr/creak2', 0.12, 0.5, p=0.7), L('kr/creak1', 0.6, 0.25, p=0.65)], wet=0.25, size=0.8)
snd('door_shut', [L('s1/door_close_01'), L('s2_door_03', 0.01, 0.6)], [L('s1/door_close_02'), L('s1/door_close_04', 0.01, 0.6)], [L('s1/door_close_04', p=0.92), L('kr/metallatch', 0.1, 0.25)], wet=0.25, size=0.8)
snd('door_bang', [L('s1/slam_02', p=0.8), L('s1/slam_06', 0.01, 0.8), L('wm/metal_slam_01', 0.03, 0.6, p=0.8), L('wm/wood_breaking_01', 0.03, 0.3)], [L('s1/slam_03', p=0.78), L('s1/door_close_03', 0, 0.7, p=0.7), L('wm/wood_slam_03', 0.02, 0.6, p=0.8)], wet=0.4, size=1.1, soft=0.4)
snd('door_pound', [L('s1/slam_03', p=0.68, lp=2400), L('wm/wood_hammer_02', 0, 0.7, p=0.6), L('wm/wood_slam_04', 0.02, 0.5, p=0.75), L('kr/doorclose_4', 0.05, 0.25)], [L('s1/slam_02', p=0.7, lp=2400), L('wm/wood_close_02', 0, 0.8, p=0.6), L('wm/wood_cracking_03', 0.06, 0.2)], wet=0.35, size=0.9, soft=0.5)

# ---------- steps ----------
def step(a, b, p): return [L(a, vol=0.75, p=p, hp=45), L(b, 0.004, 0.45, p=p * 0.95, hp=120), L('s2_stones_03', 0.01, 0.06, p=0.9, hp=1500)]
snd('step', *[step(x, y, p) for x, y, p in (('om/hard-footstep1', 'kr/footstep01', 1), ('om/step2', 'kr/footstep03', 0.97), ('om/step3', 'kr/footstep08', 1.02), ('om/hard-footstep4', 'kr/footstep00', 1), ('om/step1', 'kr/footstep07', 0.95))], level=0.8, wet=0.12, size=0.5)
snd('step_suit', *[[L(x, p=0.72, hp=35, lp=1300), L(y, 0.0, 0.4, p=0.8, lp=2600), L('om/toasterstep2', 0.01, 0.35, p=0.7, lp=900)] for x, y in (('om/hard-footstep1', 'kr/cloth3'), ('om/step2', 'kr/cloth2'), ('om/step3', 'kr/cloth1'), ('om/hard-footstep4', 'kr/cloth4'))], level=0.85, wet=0.1, size=0.5)
snd('step_metal', *[[L('om/alt-toasterstep%d' % (i + 1), vol=0.6, p=0.85), L(m, 0.0, 0.4, p=q), L('om/step2', 0, 0.5)] for i, (m, q) in enumerate((('s1/metal_07', 0.9), ('s1/metal_03', 0.8), ('s1/metal_09', 1.1), ('s1/metal_08', 1.0)))], level=0.8, wet=0.25, size=0.8)
snd('land', [L('om/step2', p=0.75), L('s1/slam_02', 0.01, 0.35, p=0.9, lp=900), L('kr/cloth3', 0, 0.4)], [L('om/hard-footstep4', p=0.8), L('s1/slam_04', 0.02, 0.3, p=0.8, lp=900), L('kr/cloth1', 0, 0.4)], level=0.9, wet=0.15)

# ---------- the suit ----------
z = bursts('om/212180__owlstorm__bag-zipper', 0.1, 0.35)
def zipper(k, p, rev=False): s, d = max(z, key=lambda q: q[1]) if k is None else z[min(k, len(z) - 1)]; return L('om/212180__owlstorm__bag-zipper', 0.0, 0.8, p=p, cut=(s, min(d, 1.4)), rev=rev, hp=150)
snd('zip_on', [zipper(0, 1.0), L('kr/cloth1', 0.05, 0.5, p=0.8)], [zipper(1, 0.95), L('kr/cloth3', 0.1, 0.5, p=0.8)], level=0.8)
snd('zip_off', [zipper(1, 1.1, True), L('kr/cloth2', 0.1, 0.5)], [zipper(0, 1.08, True), L('kr/cloth1', 0.15, 0.5)], level=0.8)
snd('suit_on', [L('om/320141__owlstorm__blanket-movement-3', p=1.5, hp=60, cut=(1.0, 1.7)), L('kr/cloth1', 0.25, 0.6, p=0.75), L('kr/dropleather', 0.7, 0.4, p=0.8)], [L('om/320142__owlstorm__blanket-movement-4', p=1.4, hp=60), L('kr/cloth3', 0.4, 0.6, p=0.75)], level=0.85)
snd('suit_off', [L('om/320144__owlstorm__blanket-movement-6', p=1.1, hp=60), L('kr/cloth2', 0.2, 0.6, p=0.85)], [L('om/320143__owlstorm__blanket-movement-5', p=1.5, hp=60, cut=(3.0, 1.5)), L('kr/cloth1', 0.1, 0.5)], level=0.85)
def mask(x): y = filt(x, 180, 1500, 2); d = int(0.006 * SR); y[d:] += y[:-d] * 0.55; return y
def suit_breath():
    x = mask(rec('om/breath-male')); x = x / np.abs(x).max(); x = np.tanh(x * 3); c = join([L('kr/cloth4', 3.0, 0.10, p=0.6, lp=1200), L('kr/cloth3', 8.4, 0.08, p=0.6, lp=1200), L('kr/cloth4', 14.0, 0.09, p=0.7, lp=1200)], len(x) / SR); return bed(x + c, 18.0, seam=0.8)[1]
snd('breath_suit', suit_breath, loop=True, level=0.75)
snd('cough', [L('om/cough1', p=1.0, lp=3500)], [L('om/cough3', p=0.95, lp=3500)], [L('cr/cough_03', p=1.0, lp=3500)], level=0.85, wet=0.12)
snd('winded', lambda: bed('om/scared-breathing', 13.5, hp=110, lp=5000, seam=0.7)[1], loop=True, level=0.8)
snd('heart', [L('heartbeat_slow_0', cut=(0.0, 0.8), hp=28), L('om/hit', 0.10, 0.25, p=0.8, lp=120)], level=0.95)

# ---------- scares ----------
def fall(f0, f1, d, v): x = tone(f0, d, 1, 2.2, f1); return (0.0, np.tanh(x * 2) * v)
snd('scare', [fall(95, 27, 2.6, 0.9), L('cr/scream_01', 0.0, 0.7, p=0.8), L('om/scream', 0.02, 0.75, p=0.72), L('mo/monster-2', 0.05, 0.6, p=0.5), L('s1/gong_02', 0, 0.5, p=0.4), L('wm/metal_sheet_03', 0, 0.45, p=0.5), L('cr/roar_03', 0.35, 0.7, p=0.6), L('s2_thunder_01', 0.0, 0.5, p=0.9, cut=(0.9, 2.6))],
    [fall(80, 24, 2.8, 0.9), L('scream_horror1_0', 0.0, 0.7, p=0.86, cut=(1.3, 1.9), o=0.5), L('cr/roar_03', 0.0, 0.7, p=0.55), L('mo/monster-11', 0.1, 0.6, p=0.45), L('s1/metal_12', 0.0, 0.5, p=0.5), L('s1/slam_03', 0.0, 0.7, p=0.55)], wet=0.35, size=1.6, stereo=True, soft=0.5, level=0.98)
def dread():
    b = bed('om/earthquake', 16, 0.5, p=0.9, lp=110, cut=(20, 30))[1]; t = np.arange(16 * SR) / SR; d = sum(np.sin(2 * np.pi * f * t + i) * v for i, (f, v) in enumerate(((49, 0.5), (51.9375, 0.4), (73.5, 0.18), (77.875, 0.16)))); s = bed('s2_loop_ambient_03', 16, 0.35, p=0.5, lp=900)[1]; w = bed('cr/howl', 16, 0.12, p=0.12, lp=700)[1]; return b + d * 0.5 + s * (0.6 + 0.4 * np.sin(2 * np.pi * t / 8)) + w
snd('dread', dread, loop=True, stereo=True, level=0.85)
snd('worker_scream', [L('om/scream', p=1.18, lp=5200), L('cr/scream_02', 0.03, 0.55, p=0.9), L('cr/roar_03', 0.4, 0.25, p=1.2)], [L('scream_horror1_0', p=1.05, cut=(1.2, 1.7), o=0.4), L('cr/scream_01', 0.05, 0.5, p=0.85)], wet=0.4, size=1.3, soft=0.3)
def worker():
    sh = bursts('om/breath-female', 0.2, 0.4)[:5]; lay = [L('om/breath-female', 1.0 + i * 2.6, 0.5, p=0.72, cut=(s, min(d, 1.6)), rev=i % 2 == 0, hp=200, lp=3800, i=0.2, o=0.3) for i, (s, d) in enumerate(sh)]
    lay += [L('om/shh1', 2.1, 0.12, p=0.6, lp=4000, i=0.1, o=0.2), L('kr/creak3', 5.2, 0.10, p=0.6, lp=2500), L('kr/cloth4', 7.6, 0.2, p=0.6), L('kr/creak1', 10.7, 0.08, p=0.5, lp=2500), L('kr/cloth3', 12.0, 0.16, p=0.6)]; return ring(lay, 14)
snd('worker', worker, loop=True, wet=0.25, level=0.7)
snd('dummy', [L('s1/wooden_02', p=0.75), L('kr/creak3', 0.05, 0.6, p=0.7), L('s1/wooden_03', 0.3, 0.5, p=0.7)], [L('s1/wooden_01', p=0.8), L('kr/creak1', 0.02, 0.45, p=0.8), L('s2_wood_02', 0.38, 0.5, p=0.8)], [L('kr/creak3', p=0.55), L('s1/wooden_03', 0.22, 0.7, p=0.65), L('s1/wooden_02', 0.4, 0.35, p=0.85)], wet=0.35, size=1.0, level=0.8)
snd('dummy_grab', [L('kr/cloth1', p=1.1), L('s1/wooden_01', 0.0, 0.8, p=0.6), L('wm/wood_slam_03', 0.04, 0.6), L('om/gasp1', 0.12, 0.35, cut=(0.2, 0.9)), fall(70, 35, 0.9, 0.5)], wet=0.25, soft=0.4)

# ---------- Mr. Hush ----------
def hooks():
    lay = [bed('s2_loop_machine_01', 9, 0.32, p=0.75, hp=50, lp=900)]
    for i, (at, n, v, p) in enumerate(((0.3, 'kr/creak1', 0.45, 0.62), (1.7, 'kr/drawknife3', 0.3, 0.6), (2.6, 'kr/creak2', 0.4, 0.55), (4.4, 'kr/creak1', 0.5, 0.55), (5.6, 'kr/drawknife2', 0.25, 0.5), (6.5, 'kr/creak2', 0.45, 0.62), (7.9, 'kr/creak3', 0.35, 0.5))): lay.append(L(n, at, v, p=p, i=0.05, o=0.15))
    for k in range(18): lay.append(L('s1/metal_04' if k % 2 else 's1/metal_03', k * 0.5 + 0.03 * (k % 3), 0.16 + 0.06 * (k % 3), p=0.8 + 0.05 * (k % 4), cut=(0, 0.35)))
    return ring(lay, 9)
snd('hooks', hooks, loop=True, wet=0.4, size=1.4, level=0.85)
def hush_breath():
    b = bursts('om/breath-male', 0.22, 0.45)[:4]; lay = []
    for i, (s, d) in enumerate(b): lay.append(L('om/breath-male', i * 3.4, 0.8, p=0.52, cut=(s, min(d, 1.5)), hp=70, lp=2200, i=0.15, o=0.4)); lay.append(L('cr/snore', i * 3.4 + 1.5, 0.35, p=0.45, lp=1500, i=0.1, o=0.3)); lay.append(L('cr/troll_01', i * 3.4 + 0.5, 0.16, p=0.42, lp=600, i=0.2, o=0.4))
    return ring(lay, 13.6)
snd('hush_breath', hush_breath, loop=True, wet=0.12, level=0.85)
snd('hush_spot', [L('om/scream', p=0.55, lp=4500), L('mo/monster-2', 0.05, 0.8, p=0.55), L('cr/roar_03', 0.0, 0.7, p=0.6), L('cr/roar_02', 0.1, 0.6, p=0.8), fall(110, 45, 1.6, 0.35)], [L('scream_horror1_0', p=0.6, cut=(1.3, 1.5), o=0.4), L('mo/monster-11', 0.0, 0.8, p=0.5), L('cr/troll_02', 0.05, 0.7, p=0.6), L('cr/roar_01', 0.3, 0.6, p=0.7)], wet=0.45, size=1.6, soft=0.45, level=0.95)
snd('hush_lost', [L('cr/grunt_01', p=0.6), L('om/breath-male', 0.9, 0.5, p=0.55, cut=(bursts('om/breath-male', 0.22, 0.45)[0][0], 1.3), lp=2000)], [L('cr/grunt_03', p=0.62), L('cr/troll_01', 0.2, 0.5, p=0.55)], [L('mo/monster-13', p=0.5, lp=2600), L('cr/monster_07', 0.2, 0.5, p=0.7)], wet=0.3, size=1.0, level=0.85)
snd('hush_notice', [L('om/sniff', p=0.55), L('kr/handlecoins2', 0.05, 0.35, p=0.6), fall(70, 40, 0.7, 0.35)], [L('om/sniff', p=0.6), L('kr/handlecoins', 0.02, 0.3, p=0.55), fall(66, 38, 0.8, 0.35)], wet=0.25, size=1.0, level=0.9)
snd('hush_sniff', [L('om/sniff', p=0.68), L('om/sniff', 1.1, 0.8, p=0.75), L('om/sniff', 1.9, 1.0, p=0.62), L('cr/snore', 3.1, 0.4, p=0.5, lp=1500)], [L('om/sniff', p=0.75), L('om/sniff', 0.8, 0.9, p=0.66), L('om/breath-male', 2.2, 0.6, p=0.55, cut=(bursts('om/breath-male', 0.22, 0.45)[1][0], 1.4), lp=2200)], wet=0.12, level=0.9)
snd('hush_land', [L('s1/slam_02', p=0.55), L('wm/metal_slam_01', 0.01, 0.7, p=0.55), L('s2_thunder_01', 0.0, 0.5, p=1.1, cut=(0.95, 1.6), lp=500), L('kr/handlecoins', 0.08, 0.3, p=0.5), fall(75, 30, 1.0, 0.5)], wet=0.35, size=1.1, soft=0.4, level=0.95)
snd('hush_step', *[[L(x, p=0.62, hp=30), L(y, 0.0, 0.55, p=0.62), L('kr/handlecoins2', 0.05, 0.10, p=q), fall(62, 34, 0.3, 0.3)] for x, y, q in (('om/hard-footstep1', 'kr/footstep08', 0.6), ('om/step2', 'kr/footstep01', 0.55), ('om/step3', 'kr/footstep03', 0.65), ('om/hard-footstep4', 'kr/footstep07', 0.58))], wet=0.25, size=0.9, level=0.95, soft=0.2)

# ---------- machines and orders ----------
def rail():
    lay = [bed('s2_loop_machine_01', 8, 0.5, p=0.85, hp=60, lp=1600)]
    for k in range(20): lay.append(L(('s1/metal_04', 's1/metal_03', 's1/metal_10')[k % 3], k * 0.4 + 0.02 * (k % 4), 0.13 + 0.05 * (k % 2), p=1.1 + 0.06 * (k % 5), cut=(0, 0.3)))
    lay += [L('kr/creak1', 1.3, 0.12, p=0.8), L('kr/creak2', 5.1, 0.12, p=0.75)]; return ring(lay, 8)
snd('rail', rail, loop=True, wet=0.3, size=1.2, level=0.75)
def sewing():
    lay = [bed('s2_loop_machine_01', 4, 0.35, p=1.6, hp=90, lp=2500)]; n = 44
    for k in range(n): t = k * 4 / n; lay.append(L('s2_switch_01', t, 0.55 + 0.1 * (k % 3), p=1.3 + 0.05 * (k % 2))); lay.append(L('kr/metalclick', t + 0.045, 0.3, p=1.7, cut=(0.05, 0.12))); lay.append(L('s1/wooden_03', t, 0.22, p=1.5, cut=(0, 0.08)))
    return ring(lay, 4)
snd('sewing', sewing, loop=True, wet=0.15, level=0.85)
hum = lambda d, v=1: sum(np.sin(2 * np.pi * f * np.arange(int(d * SR)) / SR) * w for f, w in ((50, 0.7), (100, 1), (150, 0.35), (200, 0.4), (300, 0.18), (400, 0.1))) * v / 2.4
snd('power_hum', lambda: hum(8, 0.5) + bed('s2_loop_machine_01', 8, 0.5, p=0.9, lp=700)[1] + bed('s2_loop_machine_02', 8, 0.18, hp=200)[1], loop=True, stereo=True, level=0.6)
snd('fuse', [L('s1/metal_02', vol=0.7), L('s2_door_04', 0.02, 0.7), L('s1/noise_01', 0.07, 0.35, p=1.1), (0.08, fade(hum(0.5, 0.5), 0.01, 0.4))], [L('wm/metal_hit_02', vol=0.4), L('s2_door_04', 0.02, 0.8, p=0.9), L('s1/shot_01', 0.06, 0.25, p=1.2), (0.08, fade(hum(0.4, 0.5), 0.01, 0.3))], wet=0.2)
snd('switch', [L('s1/switch_02'), L('s2_door_04', 0.01, 0.7, p=0.8), L('s1/metal_01', 0.02, 0.4)], [L('s1/switch_02', p=0.9), L('s2_wood_04', 0.01, 0.5), L('s1/metal_07', 0.02, 0.3)], wet=0.25)
def power_on():
    h = hum(4.5, 0.7); t = np.arange(len(h)) / SR; h *= np.clip(t / 1.8, 0, 1) * np.clip((4.5 - t) / 1.5, 0, 1); m = bed('s2_loop_machine_01', 4.5, 0.6)[1] * np.clip(t / 2.2, 0, 1) * np.clip((4.5 - t) / 1.2, 0, 1)
    return join([L('s1/slam_03', 0.0, 1.0, p=0.7), L('wm/metal_slam_01', 0.02, 0.8, p=0.7), L('s1/shot_01', 0.05, 0.3), (0.1, h), (0.1, m), L('s1/slam_02', 0.9, 0.35, p=0.8, lp=900), L('s1/slam_02', 1.6, 0.25, p=0.75, lp=700), L('s1/slam_02', 2.2, 0.18, p=0.7, lp=600)])
snd('power_on', power_on, wet=0.45, size=1.8, level=0.95)
snd('trip', [L('s1/shot_01', vol=0.9), L('s1/slam_04', 0.0, 0.8, p=0.8), L('s1/noise_02', 0.05, 0.5), (0.0, tone(110, 1.6, 0.6, 2.0, 28))], wet=0.35, size=1.2, soft=0.3)
snd('valve', [L('kr/creak1', p=0.75), L('s1/metal_04', 0.1, 0.3), L('kr/creak3', 0.7, 0.5, p=0.7)], [L('kr/creak2', p=0.7), L('s1/metal_05', 0.05, 0.25)], wet=0.3, level=0.85)
snd('steam', [L('st/steam hisses - marker #1', p=0.62), L('s2_air_01', 0.02, 0.6, p=0.7), L('wa/bubble_01', 0.3, 0.3, p=0.7)], [L('st/steam hisses - marker #2', p=0.6), L('s2_air_02', 0.02, 0.6, p=0.6)], wet=0.25, level=0.85)
snd('drain', [L('wa/loop_water_02', p=0.8, cut=(0.5, 3.6), i=0.3, o=1.2), L('wa/bubble_01', 1.8, 0.6, p=0.6), L('wa/bubble_02', 2.6, 0.7, p=0.55), L('wa/bubble_01', 3.3, 0.5, p=0.45)], wet=0.25, level=0.85)
def tape():
    d = 6; return bed('om/record_player_loop', d, 0.3, hp=40)[1] + noise(d, 1800, 9000) * 0.0 + bed(noise(8, 1500, 8000), d, 0.35)[1] + ring([L('kr/metalclick', k * 0.75, 0.05, p=0.7, cut=(0.05, 0.1)) for k in range(8)], d)
snd('tape', tape, loop=True, level=0.45)
snd('tape_in', [L('kr/metallatch', vol=0.6, p=0.8), L('s2_door_05', 0.12, 0.8), L('s1/switch_02', 0.42, 0.7)], wet=0.12, level=0.85)
snd('knock', [L('wm/wood_hammer_01', p=0.85, hp=220, lp=2600), L('s1/wooden_01', 0.0, 0.7, p=0.8, hp=220, lp=2600)], [L('wm/wood_hammer_01', p=0.82, hp=220, lp=2600), L('s1/wooden_01', 0.0, 0.8, p=0.78, hp=220, lp=2600)], wet=0.3, size=0.7, soft=0.3)
snd('dial', [L('kr/metalclick', vol=0.6, p=1.3, cut=(0.02, 0.3)), L('s2_switch_02', 0.0, 0.8, p=1.2)], [L('s2_switch_01', p=1.25), L('kr/metalclick', 0.03, 0.4, p=1.5, cut=(0.02, 0.2))], level=0.75)
snd('safe_open', [L('wm/lock_open_01', p=0.7), L('s1/metal_09', 0.95, 0.9, p=0.7), L('s1/door_01', 1.2, 0.5, p=0.8, cut=(0.2, 1.8), o=0.4), L('s2_door_03', 2.6, 0.5, p=0.8)], wet=0.3, size=0.9)
snd('safe_no', [L('s1/metal_09', p=0.75), L('s1/metal_08', 0.09, 0.8, p=0.9), L('s1/metal_09', 0.22, 0.5, p=0.7)], wet=0.35, size=1.0)
def fire():
    d = 12; b = bed('om/earthquake', d, 0.55, p=1.6, hp=40, lp=380, cut=(25, 30))[1]; h = bed(noise(9, 250, 1800), d, 0.12)[1]; lay = []
    r = np.random.default_rng(5)
    for k in range(70): lay.append(L(('wm/wood_cracking_01', 'wm/wood_cracking_02', 'wm/wood_cracking_03', 'wm/wood_cracking_04')[k % 4], r.uniform(0, d), 0.05 + 0.3 * r.random() ** 3, p=0.8 + r.random() * 1.2))
    return b + h + ring(lay, d)
snd('fire', fire, loop=True, level=0.8)
snd('bellows', [L('s2_air_01', p=0.5, lp=2600, i=0.1, o=0.4), L('kr/creak2', 0.05, 0.4, p=0.6), L('kr/cloth1', 0.0, 0.5, p=0.6)], [L('s2_air_02', p=0.42, lp=2400, i=0.1, o=0.4), L('kr/creak1', 0.1, 0.4, p=0.6), L('kr/cloth3', 0.0, 0.5, p=0.6)], wet=0.2)
snd('burn', [L('s2_air_01', p=0.42, lp=1800, i=0.02, o=0.6), L('om/earthquake', 0.0, 0.7, p=1.8, lp=500, cut=(30, 5), i=0.15, o=1.2), L('om/crumples1', 0.2, 0.4, p=0.8), L('wm/wood_cracking_03', 0.5, 0.4), L('wm/wood_cracking_01', 0.9, 0.35), L('wm/wood_cracking_02', 1.3, 0.3)], wet=0.2, level=0.9)
def gate():
    d = 6; lay = [bed('s2_loop_machine_04', d, 0.6, p=0.6, lp=2200), bed('s2_loop_machine_01', d, 0.5, p=0.7)]
    for k in range(20): lay.append(L(('wm/metal_sheet_05', 'wm/metal_sheet_01', 'wm/metal_sheet_02', 's1/metal_07')[k % 4], k * 0.3 + 0.02 * (k % 3), 0.28, p=0.55 + 0.04 * (k % 3)))
    return ring(lay, d)
snd('gate', gate, loop=True, wet=0.4, size=1.5, level=0.9)
snd('main_line', [L('wm/metal_slam_01', p=0.65), L('s1/slam_05', 0.0, 0.8, p=0.7), L('s1/shot_01', 0.05, 0.4, p=0.8), (0.1, fade(hum(1.6, 0.7), 0.05, 1.0)), L('s1/slam_02', 0.8, 0.4, p=0.7, lp=800)], wet=0.4, size=1.5, soft=0.3)
snd('lamp_fail', [L('s1/noise_01', vol=0.6, p=0.9), L('s2_glass_05', 0.05, 0.15), (0.0, fade(hum(0.9, 0.6), 0.01, 0.5)), L('s1/noise_02', 0.35, 0.5, p=0.8), L('s1/switch_01', 0.7, 0.4, p=0.7)], wet=0.3, level=0.75)

# ---------- the night ----------
def bell(f, d, v): return sum(tone(f * m, d, w, q) for m, w, q in ((1, 1, 2.6), (2.01, 0.6, 3.6), (2.98, 0.45, 4.6), (4.2, 0.25, 7), (5.43, 0.2, 9))) * v / 2
def whistle(d, f=392):
    t = np.arange(int(d * SR)) / SR; g = np.clip(t / 0.25, 0, 1) * np.clip((d - t) / 0.5, 0, 1); bend = f * (1 - 0.12 * np.exp(-t * 5) - 0.05 * np.clip((t - d + 0.6) / 0.6, 0, 1)); ph = 2 * np.pi * np.cumsum(bend) / SR; x = sum(np.sin(ph * m + m) * w for m, w in ((1, 1), (1.26, 0.8), (1.5, 0.7), (2, 0.4), (2.52, 0.25), (3, 0.2))); return np.tanh((x + noise(d, 900, 6000) * 0.9) * 0.6) * g
snd('clock_in', [L('s1/slam_04', p=0.9), L('kr/metallatch', 0.02, 0.4, p=0.8), L('s1/switch_02', 0.0, 0.6), (0.16, bell(1760, 1.4, 0.4)), (0.9, whistle(2.6) * 0.55)], wet=0.45, size=1.8, level=0.9)
snd('order_done', [L('s1/slam_04', vol=0.5, p=1.0, lp=3000), L('om/pageturn1', 0.0, 0.3), (0.12, bell(1318.5, 1.6, 0.35)), (0.34, bell(1760, 1.8, 0.35))], wet=0.4, size=1.2, level=0.7, stereo=True)
snd('rage', lambda: join([(0.0, whistle(3.4, 311)), (0.3, whistle(3.0, 220) * 0.8), L('s2_thunder_01', 0.2, 0.7, p=0.7, cut=(0.9, 3.0)), L('cr/roar_02', 2.4, 0.5, p=0.5), fall(70, 24, 3.5, 0.6)]), wet=0.5, size=2.2, stereo=True, soft=0.3, level=0.95)
snd('ui_move', [L('s2_switch_01', vol=0.5, p=1.6, hp=600), L('kr/cloth4', 0.0, 0.15, p=1.6)], [L('s2_switch_02', vol=0.5, p=1.6, hp=600), L('kr/cloth4', 0.0, 0.15, p=1.8)], level=0.45)
snd('ui_press', [L('s1/slam_04', vol=0.6, p=1.35, lp=2500), L('s2_switch_02', 0.0, 0.6), L('kr/clothbelt2', 0.03, 0.12, p=1.2, cut=(0.1, 0.35))], level=0.65)
snd('ui_back', [L('s2_switch_01', p=0.85), L('kr/cloth4', 0.0, 0.4, p=1.0)], level=0.5)
def chord(notes, d, v, att=1.5): t = np.arange(int(d * SR)) / SR; g = np.clip(t / att, 0, 1) * np.clip((d - t) / (d * 0.45), 0, 1); return sum(np.sin(2 * np.pi * f * t) * 0.6 + np.sin(2 * np.pi * f * 1.004 * t + 1) * 0.5 + np.sin(2 * np.pi * f * 2 * t) * 0.12 for f in notes) * g * v / len(notes)
snd('end_won', lambda: join([L('wm/metal_slam_01', 0.0, 0.5, p=0.6), L('s2_loop_highway', 0.2, 0.22, cut=(1, 9), i=1.5, o=3.0), (0.4, chord((110, 164.8, 220, 277.2, 329.6), 8, 0.6)), (2.6, bell(659.3, 3, 0.22)), (3.6, bell(880, 3, 0.2)), (5.0, bell(554.4, 3, 0.16))]), wet=0.4, size=2.2, stereo=True, level=0.85)
snd('end_lost', lambda: join([fall(70, 22, 5, 0.9), (0.0, whistle(3.6, 233) * 0.35), (0.6, chord((55, 58.3, 82.4, 87.3), 8, 0.9)), L('cr/howl', 1.6, 0.3, p=0.22, lp=800, i=0.4, o=1.2), L('s1/slam_02', 0.0, 0.8, p=0.5), L('kr/creak1', 4.2, 0.15, p=0.5)]), wet=0.5, size=2.4, stereo=True, level=0.9)
def factory():
    d = 32; lay = [bed('s2_loop_ambient_04', d, 0.30, p=0.5, lp=1400, seam=1.5), bed('om/earthquake', d, 0.28, p=0.6, lp=90, cut=(20, 30), seam=2), bed('s2_loop_ambient_03', d, 0.12, p=0.38, lp=700), bed('wa/loop_rain', d, 0.05, p=0.7, lp=1800)]
    r = np.random.default_rng(11)
    for at, n, v, p in ((2.5, 's1/metal_10', 0.10, 0.5), (6.8, 'kr/creak1', 0.07, 0.42), (9.4, 's1/slam_02', 0.10, 0.45), (13.3, 'wm/metal_falling_01', 0.035, 0.6), (17.0, 's1/metal_12', 0.08, 0.45), (20.2, 'kr/creak2', 0.07, 0.38), (24.6, 's1/door_02', 0.06, 0.5), (28.3, 's1/metal_05', 0.09, 0.42)): lay.append((at, room(L(n, 0, 1, p=p, lp=1100)[1], 2.4, 0.9, 1500, 9) * v))
    for k in range(9): lay.append((r.uniform(0, d), room(L('wa/bubble_02', 0, 1, p=2.4 + r.random(), hp=500)[1], 1.6, 0.6) * 0.03))
    return ring(lay, d)
snd('factory', factory, loop=True, stereo=True, level=0.6)
def music():
    # A music box that lost its time: few notes, long gaps, over a low hum and a slow treadle.
    d = 57.6; t = np.arange(int(d * SR)) / SR; lay = [(0.0, sum(np.sin(2 * np.pi * (round(f * d) / d) * t + i) * v for i, (f, v) in enumerate(((36.7, 0.30), (55, 0.34), (55.3, 0.26), (82.4, 0.12), (110.2, 0.07)))) * (0.75 + 0.25 * np.sin(2 * np.pi * t * 3 / d))), bed('s2_loop_ambient_04', d, 0.10, p=0.42, lp=900, seam=2), bed('s2_loop_ambient_03', d, 0.06, p=0.3, lp=600, seam=1)]
    A = 440.0; n = lambda s: A * 2 ** (s / 12) * (1 + rng.uniform(-0.004, 0.004))
    def box(f, v): return room(sum(tone(f * m, 3.2, w, q) for m, w, q in ((1, 1, 1.5), (2.003, 0.35, 2.5), (5.4, 0.16, 9), (8.9, 0.06, 16))) * v, 2.6, 0.7, 5200, 5)
    beat = 1.2
    for bar, notes in enumerate(((0, 3, 7), (8, 7, None), (5, 3, 0), (-1, None, 2), (0, 3, 7), (12, 11, None), (8, 5, 2), (-1, None, None), (0, None, 3), (2, -1, None), (-4, 0, 3), (7, None, None), (6, 7, None), (3, 2, 0), (-1, 2, None), (0, None, None))):
        for k, s in enumerate(notes):
            if s is not None: lay.append((bar * 3 * beat + k * beat + rng.uniform(0, 0.05), box(n(s + 12), 0.16 if k else 0.2)))
        if bar % 4 == 0: lay.append((bar * 3 * beat, box(n(-12), 0.14)))
    for k in range(48): lay.append((k * beat, L('s1/wooden_03', 0, 0.035, p=0.45, lp=700)[1])); lay.append((k * beat + 0.6, L('s1/wooden_02', 0, 0.022, p=0.4, lp=600)[1]))
    return ring(lay, d)
snd('music_menu', music, loop=True, stereo=True, level=0.7)
print('SND done')

# ---------- the car and the road ----------
def saw(f, d, n=14, jit=0.0, seed=2):
    t = np.arange(int(d * SR)) / SR; r = np.random.default_rng(seed); return sum(np.sin(2 * np.pi * (round(f * k * d) / d) * t + r.uniform(0, 6.28)) / k ** 0.9 for k in range(1, n))
def motor(f, d, p, seed, rough):
    # Four cylinders are never even: every second beat is a little stronger.
    x = saw(f, d, 16, seed=seed); t = np.arange(len(x)) / SR; beat = 0.72 + 0.28 * np.sin(2 * np.pi * (round(f / 2 * d) / d) * t); wob = 1 + 0.07 * np.sin(2 * np.pi * (round(1.3 * d) / d) * t) + 0.05 * np.sin(2 * np.pi * (round(3.7 * d) / d) * t + 1)
    y = np.tanh(x / np.abs(x).max() * 2.2) * beat * wob; r = bed('engine-sounds2--engine_sound', d, 1.0, p=p, cut=(3, 13), seam=1.5)[1]; hiss = bed(filt(rng.standard_normal(int(9 * SR)), 900, 3600), d, 1.0, seam=1)[1]
    n = np.fft.irfft(np.fft.rfft(y) * (1 / np.sqrt(1 + (np.fft.rfftfreq(len(y), 1 / SR) / 900) ** 4)), len(y)); return np.tanh((n / np.abs(n).max() * 0.55 + r * 0.75 + hiss * rough * beat) * 1.5)
snd('engine', lambda: motor(62, 8, 1.3, 2, 0.07), loop=True, level=0.75)
snd('engine_idle', lambda: motor(27, 8, 0.85, 5, 0.03), loop=True, level=0.7)
def tires():
    d = 9; r = np.random.default_rng(4); lay = [bed(filt(rng.standard_normal(int(10 * SR)), 90, 900), d, 0.8, seam=1), bed(filt(rng.standard_normal(int(10 * SR)), 1200, 5200), d, 0.16, seam=1)]
    for k in range(95): lay.append((r.uniform(0, d), tone(r.uniform(500, 2600), 0.03, r.uniform(0.04, 0.2), 160)))
    for k in range(14): lay.append((r.uniform(0, d), L('om/step2', 0, 0.16, p=r.uniform(0.5, 0.8), lp=900)[1]))
    return ring(lay, d)
snd('tires', tires, loop=True, level=0.75)
snd('van_open', [L('car-sound-effects-pack-low-quality--car_door_open', p=0.95), L('kr/metallatch', 0.05, 0.4, p=0.8), L('kr/creak2', 0.12, 0.35, p=0.9)], [L('car-sound-effects-pack-low-quality--car_door_open', p=0.86), L('kr/metallatch', 0.03, 0.45, p=0.7), L('kr/creak1', 0.14, 0.25, p=0.9)], wet=0.12, level=0.8)
snd('van_shut', [L('car-sound-effects-pack-low-quality--car_door_close', p=0.92), L('wm/metal_close_01', 0.1, 0.35, p=0.7)], [L('car-sound-effects-pack-low-quality--car_door_close', p=0.84), L('wm/metal_slam_01', 0.1, 0.25, p=0.7)], wet=0.15, level=0.9)
def horn(d): x = saw(392, d, 12, seed=1) + saw(494, d, 12, seed=3) * 0.9; x = np.tanh(x / np.abs(x).max() * 3); return fade(filt(x, 250, 3400), 0.012, 0.05)
snd('horn', lambda: horn(0.55), lambda: join([(0, horn(0.16)), (0.24, horn(0.5))]), wet=0.35, size=1.8, level=0.85)
def crank():
    s = 'car-engine-start-up-02--engine_start_up_01'; e = motor(40, 2.2, 1.0, 5, 0.05); t = np.arange(len(e)) / SR; e = fade(pitch(e, 1.0) * np.clip(t / 0.12, 0, 1), 0.02, 0.9)
    return join([L('s2_switch_01', 0, 0.3, p=0.7), L(s, 0.08, 0.8, p=0.86, cut=(0.0, 1.35)), L(s, 1.42, 0.75, p=0.8, cut=(0.1, 1.2)), L('car-engine-start-01--engine_start_02', 2.3, 0.6, p=0.9), (2.85, e)])
snd('van_crank', crank, level=0.95)
snd('handbrake', [L('kr/metalclick', 0.0 + k * 0.045, 0.35 + k * 0.05, p=0.9 + k * 0.03) for k in range(7)] + [L('wm/metal_hit_01', 0.36, 0.3, p=0.6), L('kr/dropleather', 0.36, 0.5, p=0.6)], wet=0.1, level=0.7)
def shush(d, a=0.1, b=0.2): x = noise(d, 700, 4200) * (0.6 + 0.4 * np.abs(np.interp(np.arange(int(d * SR)), np.linspace(0, d * SR, int(d * 22) + 2), rng.standard_normal(int(d * 22) + 2)))); return fade(np.tanh(x * 1.6), a, b)
snd('radio', lambda: bed(filt(rng.standard_normal(int(7 * SR)), 900, 3800), 6, 1, seam=1)[1] * 0.6 + saw(100, 6, 5) * 0.06, loop=True, level=0.25)
snd('radio_static', lambda: join([(0, shush(0.9, 0.01, 0.1)), (0.5, tone(1900, 0.5, 0.25, slide=600, wob=0.2)), (1.0, shush(0.5, 0.02, 0.3) * 0.6)]), lambda: join([(0, shush(0.4, 0.01, 0.05)), (0.52, shush(0.9, 0.01, 0.5) * 0.8), (0.3, tone(2400, 0.7, 0.2, slide=900, wob=0.3))]), level=0.7)
def talk(seed, d=1.9):
    # A voice too far away to understand: syllables with moving vowels, squeezed through a small loudspeaker.
    r = np.random.default_rng(seed); out = [(0, shush(0.09, 0.003, 0.03) * 0.8), (d + 0.2, shush(0.16, 0.003, 0.05) * 0.7)]; at = 0.16
    while at < d:
        n = r.uniform(0.09, 0.2); f = r.uniform(165, 215) * (1 - 0.12 * at / d); t = np.arange(int(n * SR)) / SR; g = f * (1 + r.uniform(-0.1, 0.06) * t / n); ph = 2 * np.pi * np.cumsum(g) / SR; a, b = r.uniform(380, 780), r.uniform(1000, 2200); x = np.zeros_like(t)
        for k in range(1, 18): h = k * f; x += np.sin(ph * k) * (np.exp(-((h - a) / 170) ** 2) + 0.6 * np.exp(-((h - b) / 230) ** 2) + 0.03)
        if r.random() < 0.45: out.append((at - 0.035, fade(noise(0.05, 1800, 4200), 0.008, 0.02) * 0.35))
        out.append((at, fade(x / np.abs(x).max(), 0.022, 0.035) * r.uniform(0.6, 1))); at += n + (r.uniform(0.12, 0.25) if r.random() < 0.18 else r.uniform(0.0, 0.035))
    y = join(out); y = filt(y, 420, 2700, 4); y = np.tanh(y / np.abs(y).max() * 2.4); return y + filt(rng.standard_normal(len(y)), 900, 3600) * 0.035
snd('radio_talk', lambda: talk(3), lambda: talk(8, 2.3), lambda: talk(15, 2.1), lambda: talk(21, 1.7), level=0.7)
def night():
    d = 30; r = np.random.default_rng(6); lay = [bed('crickets-ambient-noise-loopable--crickets-oneloop', d, 0.22, p=0.86, lp=5200, cut=(0, 20), seam=2), bed('forest-ambience--forest_ambience', d, 0.35, p=0.7, lp=2600, cut=(2, 38), seam=2), bed(filt(rng.standard_normal(int(20 * SR)), 70, 420), d, 0.5, seam=4)]; t = np.arange(int(d * SR)) / SR
    gust = 0.55 + 0.3 * np.sin(2 * np.pi * t / d * 2) + 0.15 * np.sin(2 * np.pi * t / d * 5 + 1); lay[2] = (0, lay[2][1] * gust); hoot = lambda f, n, v: (lambda q: np.sin(2 * np.pi * f * q + 0.6 * np.sin(2 * np.pi * 5 * q)) * np.sin(np.pi * np.clip(q / n, 0, 1)) ** 0.7 * v)(np.arange(int(n * SR)) / SR)
    for at in (6.5, 21.4): lay += [(at, room(hoot(395, 0.34, 0.10), 2.6, 0.9, 1800, 3)), (at + 0.62, room(hoot(385, 0.16, 0.07), 2.6, 0.9, 1800, 3)), (at + 0.86, room(hoot(372, 0.72, 0.11), 2.6, 0.9, 1800, 3))]
    lay.append((14.2, room(L('kr/creak1', 0, 0.12, p=0.4, lp=900)[1], 2.4, 0.9, 1500, 9))); return ring(lay, d)
snd('night_forest', night, loop=True, stereo=True, level=0.55)
snd('paper', [L('kr/bookflip1', vol=0.9), L('kr/cloth4', 0.02, 0.2, p=1.5)], [L('kr/bookflip2', vol=0.9), L('kr/cloth4', 0.05, 0.2, p=1.4)], level=0.7)
snd('van_bang', [L('s1/slam_03', p=0.6, lp=2600), L('wm/metal_slam_01', 0.0, 0.8, p=0.6), L('wm/metal_hit_03', 0.05, 0.3, p=0.5)], [L('s1/slam_02', p=0.62, lp=2600), L('wm/metal_close_01', 0, 0.8, p=0.5), L('kr/creak2', 0.12, 0.3, p=0.6)], [L('s1/slam_06', p=0.6, lp=2600), L('wm/metal_slam_01', 0.02, 0.9, p=0.5)], wet=0.2, soft=0.6, level=0.98)
snd('crash', [L('wm/metal_slam_01', 0, 0.9, p=0.75), L('s1/slam_02', 0, 0.9, p=0.6), L('wm/metal_falling_01', 0.06, 0.4, p=0.9), L('wm/wood_breaking_01', 0.02, 0.4)], [L('wm/metal_close_01', 0, 0.9, p=0.6), L('s1/slam_03', 0, 0.9, p=0.55), L('wm/wood_cracking_03', 0.04, 0.5, p=0.8)], wet=0.2, soft=0.5, level=0.95)
print('SND car done')
