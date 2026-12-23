using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// Invitations from outside: the game was started with a code or a link. If a copy already runs, the new one hands the link over and closes again.
    /// Windows only learns about these links when the player switches it on in the settings.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Doorbell : MonoBehaviour
    {
        static FileStream mine; static string Note => Path.Combine(Application.persistentDataPath, "invite.txt"); static string Lock => Path.Combine(Application.persistentDataPath, "running.lock");

        /// <summary>The link or code this copy was started with.</summary>
        static string Given { get { foreach (var a in Environment.GetCommandLineArgs()) if (a.StartsWith(Invite.Scheme + "://", StringComparison.OrdinalIgnoreCase)) return a; return AutoTest.Arg("-join"); } }

        public static void Begin()
        {
            if (Application.isEditor || mine != null) return; string link = Given; try { mine = new FileStream(Lock, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); } catch (IOException) { }
            if (mine == null) { if (link == null) return; try { File.WriteAllText(Note, link); } catch (Exception) { } Application.Quit(); return; }
            try { File.Delete(Note); } catch (Exception) { } var g = new GameObject("Doorbell"); DontDestroyOnLoad(g); g.AddComponent<Doorbell>().StartCoroutine(Wait(link));
        }
        static IEnumerator Wait(string link)
        {
            yield return new WaitForSecondsRealtime(1f); if (link != null) Session.Join(link); while (true) { yield return new WaitForSecondsRealtime(1f); string got = null; try { if (File.Exists(Note)) { got = File.ReadAllText(Note); File.Delete(Note); } } catch (Exception) { } if (got == null) continue; if (Crew.Me != null && !Crew.Me.In && !Session.Busy) Session.Join(got); else { Session.Message = "Somebody invited you. Leave this night first, then open the link again."; } }
        }

        // ---------- the link in Windows ----------

        const string Key = @"HKCU\Software\Classes\" + Invite.Scheme;
        /// <summary>Tells Windows to open these links with this game, or to forget it. Only for this user, and only on request.</summary>
        public static void Register(bool on)
        {
            if (Application.isEditor || Application.platform != RuntimePlatform.WindowsPlayer) return; string exe = Process.GetCurrentProcess().MainModule.FileName; if (!on) { Reg("delete \"" + Key + "\" /f"); return; }
            Reg("add \"" + Key + "\" /ve /d \"URL:Monster Suit\" /f"); Reg("add \"" + Key + "\" /v \"URL Protocol\" /d \"\" /f"); Reg("add \"" + Key + "\\shell\\open\\command\" /ve /d \"\\\"" + exe + "\\\" \\\"%1\\\"\" /f");
        }
        static void Reg(string what) { try { using var p = Process.Start(new ProcessStartInfo("reg.exe", what) { UseShellExecute = false, CreateNoWindow = true }); p?.WaitForExit(3000); } catch (Exception e) { UnityEngine.Debug.LogWarning("[Room] link: " + e.Message); } }
    }
}
