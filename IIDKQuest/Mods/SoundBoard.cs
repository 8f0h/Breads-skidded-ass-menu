// Soundboard ported from JupiterX 3.1.0 (original by Dom (@domok.))

using IIDKQuest.Classes;
using IIDKQuest.Menu;
using IIDKQuest.Notifications;
using MelonLoader;
using NLayer;
using Photon.Pun;
using Photon.Voice.Unity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using static IIDKQuest.Menu.Buttons;
using Main = IIDKQuest.Menu.Main;

namespace IIDKQuest.Mods
{
    public class Soundboard
    {
        public static bool AudioIsPlaying = false;
        public static float RecoverTime = -1f;
        public static bool LoopAudio = false;
        public static string Subdirectory = "";
        public static float volume = 5f;
        private static GameObject notinroomholder = null;

        private static void Log(string message)
        {
            MelonLogger.Msg("[Soundboard] " + message);
        }

        public static void LoadSoundboard()
        {
            string basePath = Path.Combine("Bread", "Sounds", Subdirectory.TrimStart('/').Replace("\\", "/"));
            if (!Directory.Exists("Bread"))
                Directory.CreateDirectory("Bread");
            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);
            List<string> enabledSounds = new List<string>();
            foreach (ButtonInfo binfo in buttons[GetCategory("Soundboard")])
            {
                if (binfo.enabled && binfo.overlapText != null)
                    enabledSounds.Add(binfo.overlapText);
            }
            List<ButtonInfo> soundbuttons = new List<ButtonInfo>
            {
                new ButtonInfo { buttonText = "Exit Soundboard", method = () => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns you to main menu." }
            };
            int index = 0;
            string[] folders = Directory.GetDirectories(basePath);
            foreach (string folder in folders)
            {
                index++;
                string folderName = Path.GetFileName(folder);
                string relativePath = Path.Combine(Subdirectory.TrimStart('/'), folderName).Replace("\\", "/");
                string captured = relativePath;
                string capturedName = folderName;
                soundbuttons.Add(new ButtonInfo { buttonText = $"SoundboardFolder{index}", overlapText = $"▶ {capturedName}", method = () => OpenFolder(captured), isTogglable = false, toolTip = $"Opens the {capturedName} folder." });
            }
            index = 0;
            string[] files = Directory.GetFiles(basePath);
            foreach (string file in files)
            {
                string ext = Path.GetExtension(file).ToLower();
                if (ext != ".wav" && ext != ".mp3")
                    continue;

                index++;
                string fileName = Path.GetFileName(file);
                string cleanName = RemoveFileExtension(fileName).Replace("_", " ");
                bool isEnabled = enabledSounds.Contains(cleanName);
                string fullPath = Path.Combine("Bread", "Sounds", Subdirectory.TrimStart('/'), fileName).Replace("\\", "/");
                string capturedPath = fullPath;
                string capturedName = cleanName;

                if (LoopAudio)
                    soundbuttons.Add(new ButtonInfo { buttonText = $"SoundboardSound{index}", overlapText = capturedName, enableMethod = () => PlaySoundFile(capturedPath), disableMethod = () => StopAllSounds(), enabled = isEnabled, toolTip = $"Plays \"{capturedName}\" through your microphone." });
                else
                    soundbuttons.Add(new ButtonInfo { buttonText = $"SoundboardSound{index}", overlapText = capturedName, method = () => PlaySoundFile(capturedPath), isTogglable = false, toolTip = $"Plays \"{capturedName}\" through your microphone." });
            }
            soundbuttons.Add(new ButtonInfo { buttonText = "Volume Up", overlapText = VolumeLabel(), method = () => ChangeVolume(true), isTogglable = false, toolTip = "Raises the current audio clips volume." });
            soundbuttons.Add(new ButtonInfo { buttonText = "Volume Down", overlapText = VolumeLabel(), method = () => ChangeVolume(false), isTogglable = false, toolTip = "Lowers the current audio clips volume." });
            soundbuttons.Add(new ButtonInfo { buttonText = "Loop Audio", enableMethod = () => LoopAudio = true, disableMethod = () => LoopAudio = false, isTogglable = true, toolTip = "Loops the current sound that is playing." });
            soundbuttons.Add(new ButtonInfo { buttonText = "Stop All Sounds", method = () => StopAllSounds(), isTogglable = false, toolTip = "Stops all currently playing sounds." });
            soundbuttons.Add(new ButtonInfo { buttonText = "Reload Sounds", method = () => LoadSoundboard(), isTogglable = false, toolTip = "Reloads all of your sounds." });
            soundbuttons.Add(new ButtonInfo { buttonText = "Get More Sounds", method = LoadSoundLibrary, isTogglable = false, toolTip = "Opens a public audio library, where you can download your own sounds." });

            buttons[GetCategory("Soundboard")] = soundbuttons.ToArray();
            CurrentCategoryName = "Soundboard";
        }

        private static string VolumeLabel() =>
            "Volume <color=grey>[</color><color=cyan>" + volume + "</color><color=grey>]</color>";

        private static readonly Queue<Action> mainThreadQueue = new Queue<Action>();
        private static readonly object queueLock = new object();

        public static void RunOnMain(Action action)
        {
            lock (queueLock) mainThreadQueue.Enqueue(action);
        }

        public static void PumpMainThread()
        {
            while (true)
            {
                Action queued = null;
                lock (queueLock)
                {
                    if (mainThreadQueue.Count > 0) queued = mainThreadQueue.Dequeue();
                }
                if (queued == null) break;
                try { queued(); }
                catch (Exception e) { MelonLogger.Error("Soundboard pump error: " + e.Message); }
            }

            if (AudioIsPlaying && !LoopAudio && RecoverTime > 0f && Time.time >= RecoverTime)
                RestoreMicrophone();
        }

        public static void LoadSoundLibrary()
        {
            string url = "https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/4750b14e7b47fafe7a37d81926e82f5b58fb1bdb/Resources/Server/Audio/Mods/Fun/Soundboard/SoundLibrary.txt";
            buttons[GetCategory("Sound Library")] = new ButtonInfo[]
            {
                new ButtonInfo { buttonText = "Exit Sound Library", method = () => LoadSoundboard(), isTogglable = false, toolTip = "Returns you back to the soundboard." },
                new ButtonInfo { buttonText = "LibraryLoading", overlapText = "<color=grey>Loading library...</color>", isTogglable = false, toolTip = "Fetching the sound list." }
            };
            CurrentCategoryName = "Sound Library";
            WebWrapper.Get(url, s => RunOnMain(() =>
            {
                string libraryText = string.IsNullOrEmpty(s) || s.StartsWith("ERROR:", StringComparison.Ordinal) ? "" : s;
                List<ButtonInfo> soundbuttons = new List<ButtonInfo>
                {
                    new ButtonInfo { buttonText = "Exit Sound Library", method = () => LoadSoundboard(), isTogglable = false, toolTip = "Returns you back to the soundboard." }
                };
                if (string.IsNullOrEmpty(libraryText))
                {
                    soundbuttons.Add(new ButtonInfo { buttonText = "LibraryFailed", overlapText = "<color=red>Library failed to load</color>", method = () => LoadSoundLibrary(), isTogglable = false, toolTip = "Tap to retry." });
                    buttons[GetCategory("Sound Library")] = soundbuttons.ToArray();
                    Main.RecreateMenu();
                    return;
                }
                string[] audios = AlphabetizeNoSkip(libraryText.Split('\n'));
                int index = 0;
                foreach (string audio in audios)
                {
                    if (audio.Length > 2)
                    {
                        index++;
                        string[] data = audio.Split(';');
                        if (data.Length >= 2)
                        {
                            string dName = data[0].Trim();
                            string dUrl = data[1].Trim();
                            string capturedName = dName;
                            string capturedUrl = dUrl;
                            soundbuttons.Add(new ButtonInfo { buttonText = "SoundboardDownload" + index, overlapText = capturedName, method = () => DownloadSound(capturedName, capturedUrl), isTogglable = false, toolTip = $"Downloads {capturedName} to your sound library." });
                        }
                    }
                }
                buttons[GetCategory("Sound Library")] = soundbuttons.ToArray();
                // Only refresh + stay if the user is still on the library page.
                if (CurrentCategoryName == "Sound Library")
                {
                    LoadSoundboard();
                    CurrentCategoryName = "Sound Library";
                }
                Main.RecreateMenu();
            }));
        }

        private static void ChangeVolume(bool positive)
        {
            if (positive)
                volume++;
            else
                volume--;
            if (volume < 0f)
                volume = 0f;
            ButtonInfo up = Main.GetIndex("Volume Up");
            if (up != null) up.overlapText = VolumeLabel();
            ButtonInfo down = Main.GetIndex("Volume Down");
            if (down != null) down.overlapText = VolumeLabel();
        }

        public static void LoadSoundFromURL(string resourcePath, string fileName)
        {
            string folderName = "Bread";
            string fullPath = Path.Combine(folderName, fileName);
            if (!Directory.Exists(folderName))
                Directory.CreateDirectory(folderName);
            if (File.Exists(fullPath))
            {
                LoadAndPlaySound(fullPath);
                return;
            }
            WebWrapper.DownloadFile(resourcePath, fullPath, success => RunOnMain(() =>
            {
                Log($"Download {(success ? "OK" : "FAIL")}: {resourcePath} -> {fullPath}");
                if (!success || !File.Exists(fullPath))
                {
                    NotifiLib.SendNotification($"Download failed for {fileName}");
                    return;
                }
                LoadAndPlaySound(fullPath);
            }));
        }

        public static Dictionary<string, AudioClip> audioFilePool = new Dictionary<string, AudioClip> { };
        private static GameObject audiomgr = null;

        public static void Play2DAudio(AudioClip sound, float vol)
        {
            if (audiomgr == null)
            {
                audiomgr = new GameObject("2DAudioMgr");
                AudioSource temp = audiomgr.AddComponent<AudioSource>();
                temp.spatialBlend = 0f;
            }
            AudioSource ausrc = audiomgr.GetComponent<AudioSource>();
            ausrc.volume = vol;
            ausrc.PlayOneShot(sound);
        }

        public static void DownloadSound(string name, string url)
        {
            if (name.Contains(".."))
                name = name.Replace("..", "");
            if (name.Contains(":"))
                return;
            string filename = "Sounds" + Subdirectory + "/" + name + "." + GetFileExtension(url);
            string diskPath = "Bread/" + filename;
            if (File.Exists(diskPath))
                File.Delete(diskPath);
            if (audioFilePool.ContainsKey(name))
                audioFilePool.Remove(name);
            LoadSoundFromURL(url, filename);
        }

        public static string GetFileExtension(string fileName) =>
            fileName.ToLower().Split('.')[fileName.Split('.').Length - 1];

        public static string[] AlphabetizeNoSkip(string[] array)
        {
            if (array.Length <= 1)
                return array;
            return array.OrderBy(s => s).ToArray();
        }

        public static void OpenFolder(string folder)
        {
            Subdirectory = "/" + folder.Trim('/');
            LoadSoundboard();
        }

        public static string RemoveFileExtension(string file)
        {
            int index = 0;
            string output = "";
            string[] split = file.Split('.');
            foreach (string part in split)
            {
                index++;
                if (index != split.Length)
                {
                    if (index > 1)
                        output += ".";
                    output += part;
                }
            }
            return output;
        }

        public static void LoadAndPlaySound(string soundpath)
        {
            if (!File.Exists(soundpath))
                return;
            string clipName = Path.GetFileNameWithoutExtension(soundpath);
            AudioClip cached;
            if (audioFilePool.TryGetValue(soundpath, out cached) && cached != null)
            {
                if (PhotonNetwork.InRoom) PlayAudioThroughMicrophone(cached);
                else PlayClipNotInRoom(cached);
                return;
            }
            string extension = Path.GetExtension(soundpath).ToLowerInvariant();
            System.Threading.Thread t = new System.Threading.Thread(() =>
            {
                float[] samples = null;
                int channels = 0, sampleRate = 0;
                try
                {
                    if (extension == ".wav")
                    {
                        byte[] soundData = File.ReadAllBytes(soundpath);
                        samples = DecodeWav(soundData, out channels, out sampleRate);
                    }
                    else if (extension == ".mp3")
                    {
                        samples = DecodeMp3(soundpath, out channels, out sampleRate);
                    }
                }
                catch { samples = null; }
                if (samples == null || channels <= 0 || sampleRate <= 0)
                    return;
                RunOnMain(() =>
                {
                    int sampleCount = samples.Length / channels;
                    AudioClip clip = AudioClip.Create(clipName, sampleCount, channels, sampleRate, false);
                    MelonCoroutines.Start(UploadAndPlay(clip, samples, soundpath));
                });
            });
            t.IsBackground = true;
            t.Start();
        }

        private static System.Collections.IEnumerator UploadAndPlay(AudioClip clip, float[] samples, string soundpath)
        {
            const int chunk = 131072;
            int offset = 0;
            while (offset < samples.Length)
            {
                int count = Math.Min(chunk, samples.Length - offset);
                float[] slice = new float[count];
                Array.Copy(samples, offset, slice, 0, count);
                clip.SetData(slice, offset / clip.channels);
                offset += count;
                yield return null;
            }
            if (!string.IsNullOrEmpty(soundpath))
                audioFilePool[soundpath] = clip;
            if (PhotonNetwork.InRoom)
                PlayAudioThroughMicrophone(clip);
            else
                PlayClipNotInRoom(clip);
        }

        private static float[] DecodeWav(byte[] wavData, out int channels, out int sampleRate)
        {
            channels = 0; sampleRate = 0;
            if (wavData.Length < 44) return null;
            channels = BitConverter.ToInt16(wavData, 22);
            sampleRate = BitConverter.ToInt32(wavData, 24);
            int bitsPerSample = BitConverter.ToInt16(wavData, 34);
            int dataSize = wavData.Length - 44;
            if (channels <= 0 || bitsPerSample <= 0) return null;
            int sampleCount = dataSize / (channels * (bitsPerSample / 8));
            float[] samples = new float[sampleCount * channels];
            if (bitsPerSample == 16)
            {
                for (int i = 0; i < sampleCount * channels; i++)
                    samples[i] = BitConverter.ToInt16(wavData, 44 + i * 2) / 32768f;
            }
            else if (bitsPerSample == 8)
            {
                for (int i = 0; i < sampleCount * channels; i++)
                    samples[i] = (wavData[44 + i] - 128) / 128f;
            }
            else return null;
            return samples;
        }

        private static float[] DecodeMp3(string path, out int channels, out int sampleRate)
        {
            channels = 0; sampleRate = 0;
            MpegFile mpegFile = new MpegFile(path);
            channels = mpegFile.Channels;
            sampleRate = mpegFile.SampleRate;
            List<float> all = new List<float>(1 << 20);
            float[] buffer = new float[16384];
            int read;
            while ((read = mpegFile.ReadSamples(buffer, 0, buffer.Length)) > 0)
            {
                if (read == buffer.Length) all.AddRange(buffer);
                else { for (int i = 0; i < read; i++) all.Add(buffer[i]); }
            }
            mpegFile.Dispose();
            return all.Count == 0 ? null : all.ToArray();
        }

        private static void PlayClipNotInRoom(AudioClip clip)
        {
            notinroomholder = new GameObject();
            notinroomholder.name = "BREAD_SHOLDER";
            if (notinroomholder.GetComponent<AudioSource>() == null)
                notinroomholder.AddComponent<AudioSource>();
            AudioSource src = notinroomholder.GetComponent<AudioSource>();
            src.clip = clip;
            src.loop = LoopAudio;
            src.volume = volume;
            src.Play();
        }

        private static void PlayAudioThroughMicrophone(AudioClip clip)
        {
            if (clip == null)
                return;
            try
            {
                Recorder component = GetRecorder();
                if (component == null)
                    return;
                bool wasAlreadyPlaying = AudioIsPlaying;
                component.SourceType = Recorder.InputSourceType.AudioClip;
                component.AudioClip = clip;
                if (!wasAlreadyPlaying)
                {
                    typeof(Recorder).GetMethod("RestartRecording")?.Invoke(component, new object[] { LoopAudio });
                    typeof(Recorder).GetProperty("DebugEchoMode")?.SetValue(component, true);
                }
                AudioIsPlaying = true;
                RecoverTime = LoopAudio ? -1f : Time.time + clip.length + 0.05f;
            }
            catch { }
        }

        public static void RestoreMicrophone()
        {
            try
            {
                AudioIsPlaying = false;
                RecoverTime = -1f;

                Recorder component = GetRecorder();
                if (component != null)
                {
                    typeof(Recorder).GetProperty("DebugEchoMode")?.SetValue(component, false);
                    component.AudioClip = null;
                    component.SourceType = Recorder.InputSourceType.Microphone;
                    typeof(Recorder).GetMethod("RestartRecording")?.Invoke(component, new object[] { true });
                }
            }
            catch { }
        }

        public static void StopAllSounds()
        {
            if (PhotonNetwork.InRoom)
                RestoreMicrophone();
            else if (notinroomholder != null)
            {
                AudioSource src = notinroomholder.GetComponent<AudioSource>();
                if (src != null) src.Stop();
            }
        }

        private static Recorder cachedRecorder;

        private static Recorder GetRecorder()
        {
            if (cachedRecorder == null)
                cachedRecorder = GameObject.FindObjectsOfType<Recorder>().FirstOrDefault();
            return cachedRecorder;
        }

        public static void PlaySoundFile(string soundpath) =>
            LoadAndPlaySound(soundpath);
    }
}
