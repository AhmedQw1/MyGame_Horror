import {ed} from './ed.mjs'
ed('Scripts/Woods.cs',[
['now[first[n] + count[n]] = ready[i]; count[n]++; }','var m = ready[i]; var l = limits[sort[i]]; float last = math.max(l.x, math.max(l.y, l.z)), f = math.saturate((last - math.distance(ball[i].xz, eye.xz)) / (last * 0.18f)); /* the last steps before it ends it is smaller, so nothing pops up in front of you */ if (f < 1f && last < 170f) { f = f * (2f - f); for (int c = 0; c < 3; c++) m.SetColumn(c, m.GetColumn(c) * f); } now[first[n] + count[n]] = m; count[n]++; }'],
['for (int i = 0; i < kinds.Length; i++) { var u = kinds[i].until; float lim = kinds[i].shadow ? 1f : reach;','int quality = QualitySettings.GetQualityLevel(); reach = quality == 0 ? 0.62f : quality == 1 ? 0.82f : 1f; for (int i = 0; i < kinds.Length; i++) { var u = kinds[i].until; float lim = kinds[i].shadow ? 1f : reach;'],
])
