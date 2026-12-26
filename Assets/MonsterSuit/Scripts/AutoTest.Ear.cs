using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Writes down what the loudspeakers would play and keeps them silent meanwhile. Only for tests.</summary>
    public class Ear : MonoBehaviour
    {
        float[] tape; int at; volatile bool on;
        public void Listen(float seconds) { tape = new float[(int)(AudioSettings.outputSampleRate * seconds) * 2]; at = 0; on = true; }
        public float Heard => (float)at / 2 / AudioSettings.outputSampleRate;
        void OnAudioFilterRead(float[] data, int channels) { if (on) for (int i = 0; i + channels <= data.Length && at + 1 < tape.Length; i += channels) { tape[at++] = data[i]; tape[at++] = data[i + (channels > 1 ? 1 : 0)]; } Array.Clear(data, 0, data.Length); }
        public void Save(string path)
        {
            on = false; int rate = AudioSettings.outputSampleRate; using var w = new BinaryWriter(File.Create(path)); w.Write("RIFF".ToCharArray()); w.Write(36 + at * 2); w.Write("WAVEfmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(rate); w.Write(rate * 4); w.Write((short)4); w.Write((short)16); w.Write("data".ToCharArray()); w.Write(at * 2); for (int i = 0; i < at; i++) w.Write((short)(Mathf.Clamp(tape[i], -1f, 1f) * 32767f));
        }
    }

    public partial class AutoTest
    {
        /// <summary>-msear file.wav -mssecs 60: records the main menu as a player hears it.</summary>
        IEnumerator Listen()
        {
            AudioListener l; while ((l = FindAnyObjectByType<AudioListener>()) == null) yield return null; var ear = l.gameObject.AddComponent<Ear>(); float secs = float.Parse(Arg("-mssecs") ?? "60", System.Globalization.CultureInfo.InvariantCulture); ear.Listen(secs); float began = Time.realtimeSinceStartup;
            while (ear.Heard < secs - 0.1f && Time.realtimeSinceStartup - began < secs + 20f) yield return null; ear.Save(Arg("-msear")); Log("EAR " + ear.Heard.ToString("0.0") + " s, master " + AudioListener.volume.ToString("0.00") + ", " + (Time.frameCount / Time.realtimeSinceStartup).ToString("0") + " fps");
        }
    }
}
