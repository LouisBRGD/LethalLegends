using BepInEx.Configuration;
using UnityEngine;
using LethalLegends.Achievements;

namespace LethalLegends.UI
{
    public static class AchievementSounds
    {
        private static readonly Dictionary<AchievementRarity, AudioClip> clips = new();
        private static AudioSource? source;
        private static ConfigEntry<float>? volume;

        // ============================================================
        // AUDIO INITIALIZATION
        // ============================================================
        public static void Initialize(ConfigFile config, string pluginDirectory)
        {
            volume = config.Bind("Audio", "AchievementVolume", 0.5f,
                new ConfigDescription("Volume des sons de succes", new AcceptableValueRange<float>(0f, 1f)));
            string directory = Path.Combine(pluginDirectory, "Sounds");

            if (!Directory.Exists(directory))
            {
                LethalLegendsPlugin.Log.LogWarning(
                    $"Sounds directory not found: {directory}"
                );
                return;
            }
            foreach (AchievementRarity rarity in Enum.GetValues(typeof(AchievementRarity)))
            {
                try
                {
                    string path = Path.Combine(directory, rarity.ToString().ToLowerInvariant() + ".wav");
                    if (!File.Exists(path)) continue;
                    clips[rarity] = LoadWav(path, rarity.ToString());
                }
                catch (Exception e)
                {
                    LethalLegendsPlugin.Log.LogWarning($"Achievement audio {rarity}: {e.Message}");
                }
            }
            LethalLegendsPlugin.Log.LogInfo($"{clips.Count} achievement sounds loaded.");
        }

        // ============================================================
        // WAV LOADER
        // PCM 16-bit / Float 32-bit - Mono / Stereo
        // ============================================================
        private static AudioClip LoadWav(string path, string name)
        {
            using var reader = new BinaryReader(File.OpenRead(path));

            if (new string(reader.ReadChars(4)) != "RIFF")
                throw new InvalidDataException("Invalid RIFF header");

            reader.ReadUInt32();

            if (new string(reader.ReadChars(4)) != "WAVE")
                throw new InvalidDataException("Invalid WAVE header");

            int format = 0;
            int channels = 0;
            int rate = 0;
            int bits = 0;
            byte[]? data = null;

            while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
            {
                string chunkId = new string(reader.ReadChars(4));
                uint chunkSize = reader.ReadUInt32();

                long nextChunk = reader.BaseStream.Position + chunkSize;

                if (nextChunk > reader.BaseStream.Length)
                    throw new InvalidDataException("Invalid WAV chunk");

                if (chunkId == "fmt ")
                {
                    if (chunkSize < 16)
                        throw new InvalidDataException("Invalid WAV format");

                    format = reader.ReadUInt16();
                    channels = reader.ReadUInt16();
                    rate = reader.ReadInt32();

                    reader.ReadUInt32();
                    reader.ReadUInt16();

                    bits = reader.ReadUInt16();
                }
                else if (chunkId == "data")
                {
                    data = reader.ReadBytes(checked((int)chunkSize));
                }

                reader.BaseStream.Position = nextChunk + (chunkSize % 2);
            }

            bool isPcm16 = format == 1 && bits == 16;
            bool isFloat32 = format == 3 && bits == 32;

            if ((!isPcm16 && !isFloat32) ||
                (channels != 1 && channels != 2) ||
                rate <= 0 ||
                data == null ||
                data.Length == 0)
            {
                throw new InvalidDataException(
                    $"Unsupported WAV: format={format}, channels={channels}, bits={bits}"
                );
            }

            int bytesPerSample = bits / 8;

            if (data.Length % (channels * bytesPerSample) != 0)
                throw new InvalidDataException("Invalid WAV data length");

            float[] samples = new float[data.Length / bytesPerSample];

            for (int i = 0; i < samples.Length; i++)
            {
                int offset = i * bytesPerSample;

                float sample = isPcm16
                    ? BitConverter.ToInt16(data, offset) / 32768f
                    : BitConverter.ToSingle(data, offset);

                samples[i] = float.IsNaN(sample) || float.IsInfinity(sample)
                    ? 0f
                    : Mathf.Clamp(sample, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(
                name,
                samples.Length / channels,
                channels,
                rate,
                false
            );

            if (!clip.SetData(samples, 0))
            {
                UnityEngine.Object.Destroy(clip);
                throw new InvalidDataException("Unable to load audio samples");
            }

            return clip;
        }

        // ============================================================
        // LOCAL NOTIFICATION PLAYBACK
        // ============================================================
        public static void Play(AchievementRarity rarity)
        {
            if (!clips.TryGetValue(rarity, out AudioClip clip)) return;
            if (source == null)
            {
                GameObject obj = new GameObject("LethalLegendsAchievementAudio");
                UnityEngine.Object.DontDestroyOnLoad(obj);
                source = obj.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                source.ignoreListenerPause = true;
            }
            source.Stop();
            source.volume = Mathf.Clamp01(volume?.Value ?? 0.5f);
            source.clip = clip;
            source.Play();
        }
    }
}
