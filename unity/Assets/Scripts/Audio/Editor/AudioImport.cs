// The import settings of the app's sounds (Assets/Resources/Audio, tools/unity/export-audio.mjs), set as each file is
// imported, so they don't depend on hand-made .meta files:
//   effects (sfx/, squishdoku/, sort/, stack/, bubble_tap, coin, pop): Decompress On Load, PCM. The originals are
//     short (0.04-4.3 s) 44.1 kHz mono WAV, and a few Ogg; PCM keeps each exactly as the app decodes it (no second
//     lossy pass) and replays with no decoding, which is what the app's own choice of WAV for short effects is for.
//   the creatures' squish loops (creatures/*.ogg, 6-7.5 s) and the default slime loop (slime.wav, 20 s 48 kHz stereo
//     24-bit): Decompress On Load, Vorbis at quality 1 (one is loaded at a time, on the squish stage), in the
//     background (2026-11-30: slime.wav's decoding was 137 ms of the A15's main thread as the stage opened; a Play before it's
//     done starts when it is).
//   the music (music/velvet_map_study.mp3, 3 min 192 kbps): Streaming, Vorbis at quality 0.7.
//   the Dance Club games' songs (club/<game>/, 2026-12-11): Decompress On Load, Vorbis 0.7, in the background.
//   the made sounds (tools/sound-gen/game.mjs: MadeFiles.g.cs's folders, 2026-12-28): Decompress On Load, Vorbis 0.7 (330
//     files: PCM would be 25 MB of the app), in the background, loaded when a part of the game opens (Snd.Open); the
//     ambience (amb/): Compressed In Memory, Vorbis 0.4 (one plays at a time, 24 s: 2 MB decompressed).
// Sample rates are kept, nothing is forced to mono, and every clip is 2D (the sources set spatialBlend 0).
// Since 2026-12-28 every file is 22,050 Hz mono (the old browser games' sound: tools/sound-gen/old-web.mjs), whatever is said
// of its rate above; the settings are the same.
// Bump Version when a setting changes, so Unity imports the files again.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace SquishSquad.Audio.EditorTools
{
    public sealed class AudioImport : AssetPostprocessor
    {
        const string Root = "Assets/Resources/Audio/";
        const uint Version = 4;

        public override uint GetVersion() => Version;

        // "bath/splash_1.wav" -> bath/splash is in the table
        static bool IsMade(string rel)
        {
            int dot = rel.LastIndexOf('.'); var n = dot > 0 ? rel.Substring(0, dot) : rel;
            if (MadeFiles.All.ContainsKey(n)) return true;
            int u = n.LastIndexOf('_');
            return u > 0 && MadeFiles.All.ContainsKey(n.Substring(0, u));
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Root)) return;
            var ai = (AudioImporter)assetImporter;
            var rel = assetPath.Substring(Root.Length);
            var s = ai.defaultSampleSettings;
            s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
            if (rel.StartsWith("music/"))
            {
                s.loadType = AudioClipLoadType.Streaming;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.7f;
                s.preloadAudioData = false;
                ai.loadInBackground = true;
            }
            else if (rel.StartsWith("amb/"))
            {
                s.loadType = AudioClipLoadType.CompressedInMemory;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.4f;
                s.preloadAudioData = false;
                ai.loadInBackground = true;
            }
            else if (IsMade(rel))
            {
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.7f;
                s.preloadAudioData = false;
                ai.loadInBackground = true;
            }
            else if (rel.StartsWith("club/"))
            {
                // the Dance Club games' songs and clips (2026-12-11, club/<game>/): decoded whole when loaded (a clip is
                // scheduled to the sample with PlayScheduled, which streaming can't promise), in the background, as the
                // squish loops; Vorbis at quality 0.7 (the music's)
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.7f;
                s.preloadAudioData = false;
                ai.loadInBackground = true;
            }
            else if (rel.StartsWith("creatures/") || rel == "slime.wav")
            {
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 1f;
                s.preloadAudioData = false;
                ai.loadInBackground = true;
            }
            else
            {
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.PCM;
                s.quality = 1f;
                s.preloadAudioData = true;
                ai.loadInBackground = false;
            }
            ai.defaultSampleSettings = s;
            foreach (var platform in new[] { "Android", "iOS", "Standalone" })
                if (ai.ContainsSampleSettingsOverride(platform)) ai.ClearSampleSettingOverride(platform);
            ai.forceToMono = false;
            ai.ambisonic = false;
        }
    }
}
#endif
