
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
