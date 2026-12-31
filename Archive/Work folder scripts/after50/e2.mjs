import {ed} from './ed.mjs'
ed('Scripts/AutoTest.cs',[
 ['float all = 0, top = 0; string who = "_p" + me.Number.Value;','float all = 0, top = 0; string who = "_p" + me.Number.Value; var marks = (Arg("-msat") ?? "").Split(new[] { \',\' }, System.StringSplitOptions.RemoveEmptyEntries).Select(q => float.Parse(q, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); int mark = 0; // -msat 225,240: a picture each time the car gets that far'],
 ['n++; all += Time.unscaledDeltaTime; if (Time.unscaledDeltaTime > 0.05f) slow++; top = Mathf.Max(top, van.Speed); float every','while (mark < marks.Length && van.Along > marks[mark] && was >= Trip.Road) Picture("at_" + marks[mark++].ToString("000") + who);\n                n++; all += Time.unscaledDeltaTime; if (Time.unscaledDeltaTime > 0.05f) slow++; top = Mathf.Max(top, van.Speed); float every']])
console.log('ok')
