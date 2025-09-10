namespace ColdWaterLibrary.Audio.Features.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using UnityEngine;
    using Speaker = Speaker;
    using Logger = LabApi.Features.Console.Logger;

    /// <summary>
    /// Manages and plays sounds in groups.
    /// </summary>
    public class SoundHelper
    {
        public static Dictionary<string, List<string>> RegisteredNoiseLookupTable { get; internal set; } = new();

        /// <summary>
        /// Gets a member of the soundgroup specified if the soundgroup exists, otherwise the name of the sound.
        /// </summary>
        /// <param name="sound">The soundgroup.</param>
        /// <returns>A member of the soundgroup of the name <paramref name="sound"/> if it exists, otherwise <paramref name="sound"/>.</returns>
        public static string GetSound(string sound)
        {
            return RegisteredNoiseLookupTable[sound] is null ? sound : RegisteredNoiseLookupTable[sound].RandomItem();
        }

        /// <summary>
        /// Registers a sound group.
        /// </summary>
        /// <param name="soundGroupToRegister">The sound group to register.</param>
        public static void RegisterSoundGroup(Dictionary<string, List<string>> soundGroupToRegister)
        {
            foreach (KeyValuePair<string, List<string>> kvp in soundGroupToRegister)
            {
                foreach (string path in kvp.Value)
                {
                    string newPath = path;
                    if (path.Contains("{defaultpath}"))
                    {
                        string[] pathsSplit = path.Split(new string[] { "{defaultpath}" }, StringSplitOptions.RemoveEmptyEntries);
                        newPath = Path.Combine(LabApi.Loader.Features.Paths.PathManager.Plugins.FullName, pathsSplit[0]);
                    }

                    AudioClipStorage.LoadClip(newPath, path);
                    Logger.Debug($"registered {newPath} under {kvp.Key}");
                }

                if (!RegisteredNoiseLookupTable.TryGetValue(kvp.Key, out _))
                {
                    RegisteredNoiseLookupTable.Add(kvp.Key, kvp.Value);
                }
                else
                {
                    Logger.Warn($"Attempted to register a sound group that already exists!");
                }
            }
        }

        /// <summary>
        /// De-registers a sound group.
        /// </summary>
        /// <param name="soundGroupToUnregister">The sound group to de-register.</param>
        /// <returns><see cref="true"/> if the sound group was successfully unregistered, otherwise <see cref="false"/>.</returns>
        public static bool UnregisterSoundGroup(string soundGroupToUnregister)
        {
            return RegisteredNoiseLookupTable.Remove(soundGroupToUnregister);
        }

        /// <summary>
        /// Unregisters a specific noise from a sound group.
        /// </summary>
        /// <param name="soundGroup">The sound group to remove this from.</param>
        /// <param name="soundPath">The sound path to remove.</param>
        /// <returns><see cref="true"/> if the sound group was successfully unregistered, otherwise <see cref="false"/>.</returns>
        public static bool UnregisterNoise(string soundGroup, string soundPath)
        {
            return RegisteredNoiseLookupTable.TryGetValue(soundGroup, out _) && RegisteredNoiseLookupTable[soundGroup].Remove(soundPath);
        }

        private static long AudioPlayers { get; set; } = long.MinValue;

        public static void PlaySoundGlobal(string sound, out AudioClipPlayback audioClipPlayback,  bool loop = false)
        {
            AudioPlayer audioPlayer = AudioPlayer.CreateOrGet("icedchqi_audioplayer_global");
            Speaker speaker = audioPlayer.GetOrAddSpeaker("main", 1, false, 50000, 50000);
            audioClipPlayback = audioPlayer.AddClip(GetSound(sound), loop: loop);
        }

        /// <summary>
        /// Plays a sound in the specified position.
        /// </summary>
        public static void PlaySound(Vector3 pos, string sound, out AudioPlayer audioPlayer, out Speaker speaker, bool loop = false, bool spatial = true, float minDistance = 5, float maxDistance = 15f) => PlaySound(pos, sound, out audioPlayer, out speaker, out _, loop, spatial, minDistance, maxDistance);

        /// <summary>
        /// Plays a sound in the specified position.
        /// </summary>
        public static void PlaySound(Vector3 pos, string sound, out AudioPlayer audioPlayer, out Speaker speaker, out AudioClipPlayback audioClipPlayback, bool loop = false, bool spatial = true, float minDistance = 5, float maxDistance = 15f)
        {
            AudioPlayers++;
            audioPlayer = AudioPlayer.CreateOrGet($"icedchqi_audioplayer_{AudioPlayers}", destroyWhenAllClipsPlayed: true);
            speaker = audioPlayer.AddSpeaker("main", position: pos, isSpatial: spatial, minDistance: minDistance, maxDistance: maxDistance);
            audioClipPlayback = audioPlayer.AddClip(GetSound(sound), loop: loop);
        }

        /// <summary>
        /// Plays a sound in the specified position.
        /// </summary>
        public static void PlaySound(string sound, bool loop = false) => PlaySound(Vector3.zero, sound, out AudioPlayer _, out Speaker _, loop, false, 50000, 50000);

        /// <summary>
        /// Plays a sound in the specified position.
        /// </summary>
        public static void PlaySound(Vector3 pos, string sound) => PlaySound(pos, sound, out AudioPlayer _, out Speaker _);

        /// <summary>
        /// Plays a sound in the specified position.
        /// </summary>
        public static void PlaySound(Transform parent, string sound, bool loop = false)
        {
            PlaySound(parent.position, sound, out AudioPlayer _, out Speaker speaker, loop: loop);
            speaker.transform.parent = parent;
        }
    }
}
