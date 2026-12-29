using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Puts every recording in the sound book: which volume slider it listens to, how far it carries, and its caption.</summary>
    public static class Sounds
    {
        // name | slider | volume | how far in metres | caption
        const string Table = @"
click|E|1|8|
no|E|.6|8|
pick_small|E|.7|10|
pick_big|E|.8|14|
cloth|E|.7|10|
hook|E|.8|16|Metal hook
locker_open|E|.7|16|Locker opens
locker_shut|E|.75|18|Locker shuts
stitch|E|.9|10|Thread tears
struggle|E|.8|16|
door_open|E|.6|20|Door creaks
door_shut|E|.7|22|Door shuts
door_bang|E|1|34|Door bursts open
door_pound|M|1|34|Pounding on a door
step|E|.42|13|
step_suit|E|.5|11|
step_metal|E|.5|18|
step_wood|E|.55|14|
step_tile|E|.42|14|
step_soft|E|.45|9|
step_gravel|E|.42|15|
step_grass|E|.42|11|
step_dirt|E|.5|11|
land|E|.6|14|
zip_on|E|.8|8|
zip_off|E|.8|8|
suit_on|E|.7|9|
suit_off|E|.7|9|
breath_suit|E|.55|9|
cough|E|.9|20|Coughing
winded|E|.5|9|
heart|E|1|5|Heartbeat
scare|M|1|0|
dread|U|.75|0|
worker|M|.75|9|Whispering
worker_scream|M|1|42|A worker screams
dummy|M|.8|16|Wood creaks behind you
dummy_grab|M|1|20|
hooks|M|.95|34|Hooks scrape along the rail
hush_breath|M|.8|11|
hush_spot|M|1|46|Mr. Hush screams
hush_lost|M|.8|24|Mr. Hush growls
hush_notice|M|.9|26|Mr. Hush stops
hush_sniff|M|1|14|Sniffing
hush_land|M|1|34|Something heavy lands
hush_step|M|1|36|Heavy steps
hush_snip|M|.8|18|Scissors
hush_drag|M|1|34|A foot is dragged
hush_patter|M|.8|26|Tiny steps
hush_shuffle|M|.85|26|Shuffling feet
hush_thread|M|.8|20|Thread through cloth
cue|U|.55|0|
rail|E|.6|26|
sewing|E|.8|28|
power_hum|A|.35|0|
fuse|E|.8|16|
switch|E|.8|18|
power_on|E|1|60|The power comes back
trip|E|1|40|Fuse blows
valve|E|.7|18|
steam|E|.8|22|Steam hisses
drain|E|.7|18|
tape|E|.5|9|
tape_in|E|.7|12|
knock|E|1|16|Knock
dial|E|1|12|
safe_open|E|.9|20|Safe opens
safe_no|E|.9|26|Safe stays shut
fire|E|.6|14|
bellows|E|.8|18|
burn|E|.9|24|
gate|E|.9|50|The gate rattles
main_line|E|1|50|
lamp_fail|E|.7|20|Lamp buzzes
clock_in|E|.95|0|Factory whistle
order_done|U|.8|0|
rage|M|1|0|Factory whistle, wrong and low
factory|A|.6|0|
far_steps|A|.44|0|
far_door|A|.46|0|
far_pipe|A|.42|0|
far_groan|A|.42|0|
far_hook|A|.46|0|
far_steam|A|.42|0|
far_sewing|A|.34|0|
far_heavy|A|.8|0|
far_drip|A|.5|0|
ui_move|E|.5|0|
ui_press|E|.7|0|
ui_back|E|.6|0|
end_won|U|.9|0|
end_lost|U|.95|0|
engine|E|.62|60|
engine_idle|E|.5|40|
tires|E|.42|34|
van_open|E|.8|22|
van_shut|E|.85|26|
horn|E|.8|70|Car horn
van_crank|E|.95|60|The engine tries to start
handbrake|E|.7|16|
radio|E|.4|6|
radio_static|E|.7|10|
radio_talk|E|.6|10|
night_forest|A|.8|0|
paper|E|.7|8|
van_bang|M|1|40|He hits the car
crash|E|.9|40|
fall|E|.8|16|Somebody falls over
bonk|E|.8|16|Bonk
honk|E|.75|22|Honk
speaker_off|E|.8|24|The speakers go quiet
pop|E|.8|16|Pop
tooth|E|.85|20|
sneeze|M|1|45|Merry sneezes
splash|E|.9|22|Splash
applause|M|.85|34|The empty seats applaud
boo|M|.8|34|Somebody boos
projector|E|.6|16|The projector runs
film_roll|E|.7|14|
hush_film|M|.9|34|Hush
bell_desk|E|.8|24|Desk bell
organ|E|.85|48|The organ on the float
drum|E|.6|18|
drum_stop|E|.8|22|The drum stops
found|U|.7|0|
squeak|E|.75|15|Squeak
cushion|E|.9|24|A rude noise
chime|A|.8|0|Ding dong
vend|E|.8|18|
disco|E|.85|36|Disco music
fanfare|E|.85|44|Fanfare
gravity|E|.8|34|Something lets go
boxes|E|.85|24|Boxes fall over
barrel|E|.7|20|Rolling barrel
wind|A|.6|0|
train|A|.7|0|A train far away
rain|A|.5|0|
rain_roof|A|.5|0|
pines|A|.5|0|
tunnel_air|A|.6|0|
lamp_buzz|A|.5|9|
sign_creak|A|.6|24|
iron_loose|A|.6|46|
tunnel_drip|A|.7|34|
cloth_flap|A|.6|20|
chain_wind|A|.5|18|
owl|A|.5|110|
dog_far|A|.45|110|
crow|A|.7|60|Crows
wings|A|.8|34|
rail_bump|E|.7|26|";

        [MenuItem("Monster Suit/Rebuild the sound book")]
        public static void Build()
        {
            string dir = Art.Root + "/Audio", path = Art.Root + "/Resources/SoundBook.asset"; var book = AssetDatabase.LoadAssetAtPath<SoundBook>(path); if (book == null) { book = ScriptableObject.CreateInstance<SoundBook>(); AssetDatabase.CreateAsset(book, path); }
            var all = Directory.GetFiles(dir, "*.wav").Select(f => f.Replace('\\', '/')).OrderBy(f => f).ToArray(); var used = new HashSet<string>(); var list = new List<SoundBook.Entry>();
            foreach (var line in Table.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0))
            {
                var c = line.Split('|'); var mine = all.Where(f => { var n = Path.GetFileNameWithoutExtension(f); return n == c[0] || n.StartsWith(c[0] + "_") && int.TryParse(n.Substring(c[0].Length + 1), out _); }).ToArray(); if (mine.Length == 0) Debug.LogError("[MonsterSuit] no recording for " + c[0]); foreach (var f in mine) used.Add(f);
                var e = new SoundBook.Entry { name = c[0], bus = c[1] == "M" ? Bus.Monsters : c[1] == "A" ? Bus.Ambience : c[1] == "U" ? Bus.Music : Bus.Effects, volume = float.Parse(c[2], System.Globalization.CultureInfo.InvariantCulture), range = float.Parse(c[3], System.Globalization.CultureInfo.InvariantCulture), caption = c[4], wobble = c[0] == "knock" || c[0].StartsWith("ui_") || c[0].StartsWith("end_") || c[0] == "order_done" || c[0] == "clock_in" || c[0] is "tooth" or "organ" or "disco" or "fanfare" or "chime" or "bell_desk" or "found" ? 0f : 0.05f };
                e.clips = mine.Select(AssetDatabase.LoadAssetAtPath<AudioClip>).ToArray(); list.Add(e);
            }
            foreach (var f in all) if (!used.Contains(f)) Debug.LogError("[MonsterSuit] recording without an entry: " + f); book.entries = list.ToArray(); EditorUtility.SetDirty(book); AssetDatabase.SaveAssets(); Debug.Log("[MonsterSuit] sound book: " + list.Count + " sounds, " + used.Count + " recordings");
        }
    }

    /// <summary>Long recordings are read from disk while they play, short ones sit ready in memory.</summary>
    class SoundImport : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Art.Root + "/Audio/")) return; var a = (AudioImporter)assetImporter; bool big = new FileInfo(assetPath).Length > 700000; var s = a.defaultSampleSettings; s.loadType = big ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = big ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM; s.quality = 0.62f; s.preloadAudioData = true; a.defaultSampleSettings = s; a.loadInBackground = big;
        }
    }
}
