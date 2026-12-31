# dark.ps1 <folder with jpg> <out.csv> : for every picture the mean light, the share of near-black 8x8 blocks and the share of flat ones
param([string]$dir, [string]$out)
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System; using System.Drawing; using System.Drawing.Imaging; using System.IO; using System.Linq; using System.Runtime.InteropServices; using System.Threading.Tasks; using System.Globalization;
public static class Dark {
  public static string One(string f) {
    using (var b = new Bitmap(f)) { int w = b.Width, h = b.Height; var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb); var px = new byte[d.Stride * h]; Marshal.Copy(d.Scan0, px, 0, px.Length); b.UnlockBits(d);
      double sum = 0; int black = 0, flat = 0, hot = 0, n = 0; for (int y = 0; y + 8 <= h; y += 8) for (int x = 0; x + 8 <= w; x += 8) { double s = 0, s2 = 0; for (int j = 0; j < 8; j++) for (int i = 0; i < 8; i++) { int o = (y + j) * d.Stride + (x + i) * 3; double l = px[o] * 0.0722 + px[o + 1] * 0.7152 + px[o + 2] * 0.2126; s += l; s2 += l * l; } s /= 64; double sd = Math.Sqrt(Math.Max(0, s2 / 64 - s * s)); sum += s; n++; if (s < 14) black++; if (sd < 1.3) flat++; if (s > 235) hot++; }
      return Path.GetFileNameWithoutExtension(f) + ";" + (sum / n).ToString("0.0", CultureInfo.InvariantCulture) + ";" + (100.0 * black / n).ToString("0", CultureInfo.InvariantCulture) + ";" + (100.0 * flat / n).ToString("0", CultureInfo.InvariantCulture) + ";" + (100.0 * hot / n).ToString("0.0", CultureInfo.InvariantCulture); } }
  public static string[] All(string dir) { var f = Directory.GetFiles(dir, "*.jpg"); var r = new string[f.Length]; Parallel.For(0, f.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => r[i] = One(f[i])); return r.OrderBy(q => q).ToArray(); }
}
'@
[IO.File]::WriteAllLines($out, [Dark]::All($dir)); Write-Output ("pictures " + [IO.File]::ReadAllLines($out).Length)
