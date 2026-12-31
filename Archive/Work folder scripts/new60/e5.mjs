import fs from 'fs'; import {ed} from '../after50/ed.mjs'
const f='Scripts/BoardView.cs'
ed(f,[[`public string head = "", title = "", why = "", tip = "", clock = "";`,`public string head = "", title = "", now = "", how = "", where = "", way = "", pic = "", rooms = "", why = "", clock = "";`],
[`string.Join("\\t", head, title, why, tip, time ? clock : "",`,`string.Join("\\t", head, title, now, how, where, way, pic, rooms, why, time ? clock : "",`],
[`title = p[1], why = p[2], tip = p[3], clock = p[4].Length > 0 ? p[4] : "12:50 AM", lines = Open(p[5]), side = Open(p[6]), pocket = p[7].Split('|').Where(q => q.Length > 0).ToList() }; if (p[8].Length > 0 && ColorUtility.TryParseHtmlString("#" + p[8], out var c)) r.swatch = c;`,`title = p[1], now = p[2], how = p[3], where = p[4], way = p[5], pic = p[6], rooms = p[7], why = p[8], clock = p[9].Length > 0 ? p[9] : "12:50 AM", lines = Open(p[10]), side = Open(p[11]), pocket = p[12].Split('|').Where(q => q.Length > 0).ToList() }; if (p[13].Length > 0 && ColorUtility.TryParseHtmlString("#" + p[13], out var c)) r.swatch = c;`],
[`q.Split('\\t').Length == 9`,`q.Split('\\t').Length == 14`],
[`UIDocument doc; VisualElement page, list, swatch, foot; Label head, title, why, tip, clock, pocket;`,`UIDocument doc; VisualElement page, list, swatch, foot, photo, place; FactoryMap map; readonly Todo step = new Todo(); Label head, title, now_, how, plate, where, way, why, clock, pocket;`],
[`head = Ui.Text(page, "", "bhead"); title = Ui.Text(page, "", "btitle"); why = Ui.Text(page, "", "bwhy"); swatch = Ui.Box(page, "bswatch"); list = Ui.Box(page); tip = Ui.Text(page, "", "btip");`,`// What to do, where it is, how it is done, the whole list, and last and small why somebody wants it.
            head = Ui.Text(page, "", "bhead"); title = Ui.Text(page, "", "btitle"); now_ = Ui.Text(page, "", "bnow"); place = Ui.Box(page, "bplace"); plate = Ui.Text(place, "", "bplate"); where = Ui.Text(place, "", "bwhere"); way = Ui.Text(page, "", "bway"); how = Ui.Text(page, "", "bhow"); var middle = Ui.Box(page, "bmiddle"); map = new FactoryMap(474, false); middle.Add(map); var right = Ui.Box(middle, "bright"); photo = Ui.Box(right, "bphoto"); swatch = Ui.Box(right, "bswatch"); list = Ui.Box(page); why = Ui.Text(page, "", "bwhy");`],
[`            var o = g.Order; var s = new Sheet { clock = Clock(g), pocket = Pocket(me) };`,`            var o = g.Order; var s = new Sheet { clock = Clock(g), pocket = Pocket(me) }; step.Clear(); if (o != null) { o.Next(me, step); s.now = step.Text; s.how = step.how; s.where = step.Where; s.way = step.Way; s.pic = step.pic; s.rooms = string.Join(",", step.rooms); }`],
[`s.head = "NIGHT SHIFT"; s.title = "Tonight"; s.why = "Every order must be done. Nobody goes home before."; s.tip = "Push your card into the time clock to begin."; foreach (var l in new[] { g.first.title, "Finish " + (g.Orders.Value - 1) + " more orders", "Leave through the loading dock before 6 AM", "Wear your suit when he walks" }) s.lines.Add(new Line(l, false)); }`,`s.head = "THE PLAN FOR TONIGHT"; s.title = ""; s.now = "Finish " + g.Orders.Value + " jobs and get out before 6 AM"; s.how = "Mr. Hush hunts people, not suits. When he is close, wear your suit and stand still."; s.where = "To begin:  time clock, break room"; s.pic = "clock"; s.rooms = "Break"; s.why = "The room of every job is red on the map. The numbers are on the door signs."; foreach (var l in new[] { "Find Merry's eyes and nose. Then the lights come on", "Do " + (g.Orders.Value - 1) + " more jobs, one after another", "Open the big door at the loading dock (9)", "Get everybody into the car" }) s.lines.Add(new Line(l, false)); }`],
[`s.head = o is Arrival ? Crew.Me.Map.job : o == g.last ? "LAST ORDER" : "ORDER " + (g.Current.Value + 1) + " OF " + g.Orders.Value; s.title = o.title; s.why = o.reason; s.tip = o is Arrival || Rules.Help ? o.tip : "";`,`int left = g.Orders.Value - g.Current.Value - 1; s.head = o is Arrival ? Crew.Me.Map.job : o == g.last ? "ALL " + g.Orders.Value + " JOBS DONE" : "JOB " + (g.Current.Value + 1) + " OF " + g.Orders.Value + "   " + (left == 0 ? "THEN THE WAY OUT" : left + " MORE, THEN THE WAY OUT"); s.title = o.title; s.why = o.reason;`],
[`string key = fresh.Key(true); if (key == shown) return;`,`map.Set(fresh.rooms.Length > 0 ? fresh.rooms.Split(',') : new string[0], Hooks(), me.transform.position, me.transform.eulerAngles.y); string key = fresh.Key(true); if (key == shown) return;`],
[`float wide = Wide / k, y = 46 + 6 + Rows(s.title, 74 * 0.43f, wide) * 86; if (fold < 2 && s.why.Length > 0) y += Rows(s.why, 35 * 0.6f, wide) * 37 + 18; if (s.swatch.HasValue) y += 76; if (fold < 2 && !string.IsNullOrEmpty(s.tip)) y += Rows(s.tip, 35 * 0.6f, wide) * 37 + 10;`,`float wide = Wide / k, y = 40 + (s.title.Length > 0 ? 44 : 0) + Rows(s.now, 60 * 0.43f, wide) * 62 + 8 + (s.where.Length > 0 ? Rows(s.where, 40 * 0.45f, wide - 90) * 46 + 14 : 0) + (s.way.Length > 0 ? 36 : 0) + (fold < 3 && s.how.Length > 0 ? Rows(s.how, 31 * 0.44f, wide) * 37 + 10 : 0) + 420; if (fold < 2 && s.why.Length > 0) y += Rows(s.why, 26 * 0.6f, wide) * 28 + 14;`],
[`y += Rows(l.text, 43 * 0.6f, wide - 58) * 45 + 12;`,`y += Rows(l.text, 34 * 0.44f, wide - 50) * 41 + 7;`],[`y += 66; foreach (var l in side) y += Rows(l.text, 33 * 0.6f, wide - 46) * 35 + 9;`,`y += 50; foreach (var l in side) y += Rows(l.text, 28 * 0.44f, wide - 46) * 34 + 6;`],
[`title.Put(s.title); why.Put(s.why); why.Show(fold < 2 && s.why.Length > 0); tip.Put(s.tip ?? ""); tip.Show(fold < 2 && !string.IsNullOrEmpty(s.tip));`,`title.Put(s.title); title.Show(s.title.Length > 0); now_.Put(s.now); int no = s.rooms.Length > 0 && !s.rooms.Contains(',') ? Map.No(s.rooms) : 0; place.Show(s.where.Length > 0); plate.Show(no > 0); plate.Put(no.ToString()); where.Put(no > 0 ? Map.Get(s.rooms).title : s.rooms.Contains(',') ? "One of:  " + s.where : s.where); way.Put(s.way); way.Show(s.way.Length > 0); how.Put(s.how); how.Show(fold < 3 && s.how.Length > 0); why.Put(s.why); why.Show(fold < 2 && s.why.Length > 0); var tex = s.pic.Length > 0 ? Resources.Load<Texture2D>("Pictures/Things/" + s.pic) : null; photo.Show(tex != null); if (tex != null) photo.style.backgroundImage = tex; if (proving) map.Set(s.rooms.Split(','), new string[0], new Vector3(-17, 0, -5), 90);`],
[`Ui.Text(list, "ON THE SIDE", "bside");`,`Ui.Text(list, "OPTIONAL: YOU DO NOT NEED THESE TO WIN", "bside");`],
[`        public static string Clock(GameDirector g)`,`        /// <summary>The rooms where a friend hangs on a hook, for the map.</summary>
        public static IEnumerable<string> Hooks() { foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Hook && Map.At(p.transform.position + Vector3.up) is { } r) yield return r.name; }
        public static string Clock(GameDirector g)`]])
// styles
let u='proj/Assets/MonsterSuit/Resources/Style.uss', t=fs.readFileSync(u,'utf8').replace(/\r\n/g,'\n')
const rep=(re,s)=>{ if(!re.test(t)) throw new Error(re); t=t.replace(re,s) }
rep(/\.bhead \{[^\n]*\n/,`.bhead { font-size: 31px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); letter-spacing: 2px; color: #8a2217; }\n`)
rep(/\.btitle \{[^\n]*\n/,`.btitle { font-size: 36px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); color: #4a4032; }
.bnow { font-size: 60px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); margin-bottom: 6px; }
.bplace { flex-direction: row; align-items: center; margin-bottom: 8px; }
.bplate { min-width: 62px; height: 54px; padding: 0 10px; margin-right: 16px; -unity-text-align: middle-center; font-size: 42px; color: #efe3c2; background-color: #1d3b34; border-width: 3px; border-color: #efe3c2; border-radius: 3px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.bwhere { flex-shrink: 1; font-size: 40px; color: #1d3b34; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.bway { font-size: 30px; color: #1d3b34; margin-top: -4px; margin-bottom: 6px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }
.bhow { font-size: 31px; color: #2b241b; margin-bottom: 10px; -unity-font-definition: resource("Fonts/BarlowCondensed-Medium"); }
.bmiddle { flex-direction: row; margin-bottom: 14px; }
.bright { width: 164px; margin-left: 14px; }
.bphoto { width: 164px; height: 164px; border-width: 5px; border-color: #efe7d2; background-color: #15120f; -unity-background-scale-mode: scale-and-crop; rotate: 2deg; }
.mapname { position: absolute; -unity-text-align: middle-center; font-size: 28px; color: #1d1812; white-space: normal; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.mapname.goal { color: #fff4dc; }
.maphere { position: absolute; width: 160px; -unity-text-align: upper-center; font-size: 21px; color: #12336f; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.mapfloor { position: absolute; left: 2px; bottom: 0; font-size: 20px; color: #4a4032; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }
.walltitle { font-size: 66px; margin: 12px 0 -46px 44px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); letter-spacing: 3px; }
.wallfoot { margin: -14px 44px 0 44px; }
.walljob { font-size: 38px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.wallwhere { font-size: 30px; color: #1d3b34; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }
`)
rep(/\.bwhy \{[^\n]*\n/,`.bwhy { font-size: 26px; -unity-font-definition: resource("Fonts/CourierPrime-Regular"); color: #4a4032; margin-top: 10px; }\n`)
rep(/\.bline \{[^\n]*\n/,`.bline { flex-direction: row; align-items: flex-start; margin-bottom: 7px; }\n`)
rep(/\.bbox \{[^\n]*\n/,`.bbox { width: 30px; height: 30px; border-width: 3px; border-color: #1d1812; margin: 5px 14px 0 0; }\n`)
rep(/\.btext \{[^\n]*\n/,`.btext { flex-shrink: 1; flex-grow: 1; font-size: 34px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }\n`)
rep(/\.btext\.done \{[^\n]*\n/,`.btext.done { color: #6f654f; }\n`)
rep(/\.bswatch \{[^\n]*\n/,`.bswatch { width: 164px; height: 54px; margin-top: 14px; border-width: 3px; border-color: #1d1812; }\n`)
rep(/\.jobstep \{[^\n]*\n/,`.jobstep { font-size: 36px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); text-shadow: 0 1px 6px rgba(0, 0, 0, 0.95); }
.jobdone { font-size: 27px; color: #ffd28f; margin-bottom: 4px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); text-shadow: 0 1px 5px rgba(0, 0, 0, 0.95); }
.jobplace { flex-direction: row; align-items: center; margin-top: 4px; }
.plate { min-width: 38px; height: 34px; padding: 0 8px; margin-right: 12px; -unity-text-align: middle-center; font-size: 26px; color: #efe3c2; background-color: #1d3b34; border-width: 2px; border-color: #efe3c2; border-radius: 2px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.jobroom { flex-shrink: 1; font-size: 29px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); text-shadow: 0 1px 6px rgba(0, 0, 0, 0.95); }
.jobway { font-size: 24px; color: rgba(233, 226, 210, 0.85); margin-top: 2px; text-shadow: 0 1px 5px black; }
.jobhow { font-size: 25px; color: rgba(233, 226, 210, 0.9); margin-top: 8px; padding: 8px 14px; background-color: rgba(10, 9, 8, 0.62); border-left-width: 3px; border-left-color: #d2402f; }
.jobnote { font-size: 26px; color: #ffb49f; margin-top: 6px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); text-shadow: 0 1px 5px black; }
.roomsign { position: absolute; left: 0; right: 0; top: 86px; align-items: center; }
.roomplate { flex-direction: row; align-items: center; padding: 6px 22px; background-color: rgba(29, 59, 52, 0.94); border-width: 3px; border-color: #e6dcc0; }
.roomno { font-size: 52px; color: #efe3c2; margin-right: 18px; -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.roomname { font-size: 36px; color: #efe3c2; letter-spacing: 1px; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }
.sense { position: absolute; left: 0; right: 0; bottom: 118px; align-items: center; }
.sensebig { font-size: 38px; letter-spacing: 3px; padding: 2px 26px; background-color: rgba(0, 0, 0, 0.62); -unity-font-definition: resource("Fonts/BarlowCondensed-Bold"); }
.sensebig.red { color: #ff8a74; border-left-width: 5px; border-right-width: 5px; border-color: #d2402f; }
.sensesmall { font-size: 27px; padding: 1px 18px; background-color: rgba(0, 0, 0, 0.62); -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }
.stitchtext { position: absolute; bottom: 56px; font-size: 27px; text-shadow: 0 1px 5px black; -unity-font-definition: resource("Fonts/BarlowCondensed-SemiBold"); }
`)
rep(/\.bline\.less \{[^\n]*\n/,`.bline.less { margin-bottom: 5px; }\n`)
fs.writeFileSync(u,t); console.log(t.match(/\.(bbox|btext|bside|bclock|bpocket|bfoot)[^\n]*/g).join('\n'))
