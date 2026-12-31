# spell.ps1 <lines file> <out file>: runs the spelling checker of Windows (en-US) over a file with "place<TAB>text" lines
param([string]$lines, [string]$out)
Add-Type -TypeDefinition @"
using System; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Runtime.InteropServices.ComTypes;
[ComImport, Guid("B7C82D61-FBE8-4B47-9B27-6C0D2E0DE0A3"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] public interface ISpellingError { uint StartIndex { get; } uint Length { get; } int CorrectiveAction { get; } string Replacement { [return: MarshalAs(UnmanagedType.LPWStr)] get; } }
[ComImport, Guid("803E3BD4-2828-4410-8290-418D1D73C762"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] public interface IEnumSpellingError { [PreserveSig] int Next([MarshalAs(UnmanagedType.Interface)] out ISpellingError value); }
[ComImport, Guid("B6FD0B71-E2BC-4653-8D05-F197E412770B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] public interface ISpellChecker { string LanguageTag { [return: MarshalAs(UnmanagedType.LPWStr)] get; } IEnumSpellingError Check([MarshalAs(UnmanagedType.LPWStr)] string text); IEnumString Suggest([MarshalAs(UnmanagedType.LPWStr)] string word); }
[ComImport, Guid("8E018A9D-2415-4677-BF08-794EA61F94BB"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] public interface ISpellCheckerFactory { IEnumString SupportedLanguages { get; } [return: MarshalAs(UnmanagedType.Bool)] bool IsSupported([MarshalAs(UnmanagedType.LPWStr)] string languageTag); ISpellChecker CreateSpellChecker([MarshalAs(UnmanagedType.LPWStr)] string languageTag); }
[ComImport, Guid("7AB36653-1796-484B-BDFA-E74F1DB7C1DC")] public class SpellCheckerFactory { }
public static class Speller {
  public static List<string> Run(string[] lines) {
    var f = (ISpellCheckerFactory)new SpellCheckerFactory(); if (!f.IsSupported("en-US")) return new List<string> { "en-US is not installed" }; var c = f.CreateSpellChecker("en-US"); var res = new Dictionary<string, List<string>>();
    foreach (var l in lines) { int t = l.IndexOf('\t'); if (t < 0) continue; string place = l.Substring(0, t), text = l.Substring(t + 1); var e = c.Check(text); ISpellingError er; while (e.Next(out er) == 0 && er != null) { string w = text.Substring((int)er.StartIndex, (int)er.Length); List<string> q; if (!res.TryGetValue(w, out q)) res[w] = q = new List<string>(); if (q.Count < 3) q.Add(place + " [" + er.CorrectiveAction + "] " + (text.Length > 90 ? text.Substring(Math.Max(0, Math.Min((int)er.StartIndex - 30, text.Length - 90)), 90) : text)); } }
    var o = new List<string>(); foreach (var k in res) o.Add(k.Key + "  <-  " + string.Join("  |  ", k.Value.ToArray())); o.Sort(); return o; } }
"@
$r = [Speller]::Run([IO.File]::ReadAllLines($lines)); [IO.File]::WriteAllLines($out, $r); "$($r.Count) words"
