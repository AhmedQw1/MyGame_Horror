import {ed} from './ed.mjs'
ed('Scripts/Sight.cs',[
['        /// <summary>Nothing may be left out now.</summary>\n        public static bool All => off || drawAll;','        /// <summary>For the test: rooms are left out as always, but nothing because it is far away or behind the building.</summary>\n        public static bool plain;\n        /// <summary>Nothing may be left out under the sky now.</summary>\n        public static bool All => off || drawAll || plain;']])
ed('Scripts/AutoTest.Tour.cs',[
['int seen = 0, wrong = 0; float drawn = 0;','int seen = 0, wrong = 0; float drawn = 0; bool outside = Arg("-msonly") == "outside"; if (outside) spots.RemoveAll(q => Sight.Roof(q));'],
['Sight.drawAll = false; yield return null; OpenAir.Show((Sight.Seen & 1) != 0);','Sight.drawAll = false; Sight.plain = false; yield return null; OpenAir.Show((Sight.Seen & 1) != 0);'],
['Sight.drawAll = true; OpenAir.Show(true);','if (outside) Sight.plain = true; else Sight.drawAll = true; OpenAir.Show(true);'],
['if (bad > 40)','if (bad > (outside ? 12 : 40))'],
['if (wrong < 12 || bad * 100 / a.Length > 6)','if (wrong < (outside ? 60 : 12) || bad * 100 / a.Length > 6)'],
['Time.timeScale = 1; Sight.drawAll = false;','Time.timeScale = 1; Sight.drawAll = false; Sight.plain = false;']])
