using skner.Soundtrack.Editor.Utils;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editor.Styles
{
    public static class IconProvider
    {

        private struct ThemedIcon
        {
            public string LightIcon;
            public string DarkIcon;
            public readonly string CurrentThemeIcon => EditorGUIUtility.isProSkin ? DarkIcon : LightIcon;

            public ThemedIcon(string lightIcon, string darkIcon)
            {
                LightIcon = lightIcon;
                DarkIcon = darkIcon;
            }
        }

        private static ThemedIcon Play = new(lightIcon: "71f46d6cdec505d438dae08c3b83764c", darkIcon: "07fdd85c98af0094a8a24985127a8c13");
        private static ThemedIcon Pause = new(lightIcon: "b6aee90c827dbdf4183b40a7a2c4124a", darkIcon: "f79d5952afe15f94eb037228f5e12270");
        private static ThemedIcon Stop = new(lightIcon: "d1dab2f854f41a44d8ae9e60e5031cc1", darkIcon: "86090c0e220071d41995c3f3bef4ffb4");
        private static ThemedIcon Rewind = new(lightIcon: "91c0747bbcbd46e4d966ad680af8ca92", darkIcon: "7dd1e7be3c435b34d954dcfecbfc8f45");
        private static ThemedIcon FullRewind = new(lightIcon: "2f41a5c94db4be8448dfb3f22a99a472", darkIcon: "9f0b14b87b25adc478ea53407ba7f907");
        private static ThemedIcon Forward = new(lightIcon: "3a8f10ea3e89232418ef3dd8334aade5", darkIcon: "8c6d91bff13b10e4ca30a1bfcc39fd3f");

        private static ThemedIcon PlayheadSnap = new(lightIcon: "4450b193ece53a54bbe9eb3a44139fe8", darkIcon: "39392e32fe5060843a2f55a1af8bb198");
        private static ThemedIcon Dropdown = new(lightIcon: "83e8ac4ffddb7c243a4e7297a5c08515", darkIcon: "501fa0912e0708244a15f25ad442e58a");
        private static ThemedIcon JumpFilterFrom = new(lightIcon: "8ba32c9ef7c35c247bf3bfea7b234812", darkIcon: "ec3c2c4e6294bc14287fad1e384539e9");
        private static ThemedIcon JumpFilterFromOn = new(lightIcon: "288089f34c7118444b6be3371bc86661", darkIcon: "ec3c2c4e6294bc14287fad1e384539e9");
        private static ThemedIcon JumpFilterTo = new(lightIcon: "9ec1a83d8be701842a8a3a5343282fa8", darkIcon: "81ed67740ae7ce547a3173f2053f5794");
        private static ThemedIcon JumpFilterToOn = new(lightIcon: "a2db4a806802ae34eb00eabf350a9f66", darkIcon: "81ed67740ae7ce547a3173f2053f5794");
        private static ThemedIcon JumpArrow = new(lightIcon: "b15c1c0f54448d340bb3c96dba5bb610", darkIcon: "82f51b7e270a86245a22d147ce6d271d");

        private static ThemedIcon SoundtrackSequence = new(lightIcon: "32c8a77fd092af94085126db5d266a08", darkIcon: "9554469e5acbe9041820a1982242469e");
        private static ThemedIcon SoundtrackLayer = new(lightIcon: "7a3bfb4630f3fb245aa06061bbc4fa83", darkIcon: "ca1fce98276f2034bba88a594710916c");
        private static ThemedIcon SoundtrackJump = new(lightIcon: "9412ea938cd06c0429b2b5cd554a691b", darkIcon: "fa56a9b821646d74ea2e4007aba71f47");

        private static ThemedIcon SoundtrackFrameContext = new(lightIcon: "7ff27b09ba1bb5448946fefe6f66c2c8", darkIcon: "ea6f1504b420f8945a1939dc625a2d67");
        private static ThemedIcon SoundtrackEvents = new(lightIcon: "8d35c842eea617448a4b09323b3f0fa6", darkIcon: "e428f29f149002c47a28d6c6dd3c64f1");

        private static ThemedIcon MetronomeSoundOn = new(lightIcon: "94eec8f42fca58241b30629d699d0857", darkIcon: "e00e3d72139fad34496030169ac78f20");
        private static ThemedIcon MetronomeSoundOff = new(lightIcon: "a7a9d5b096b174c488c664c34fb5f909", darkIcon: "e1231fbacbc32474e962b0743a55dd4b");
        private static ThemedIcon LockField = new(lightIcon: "2891aed62ecc4c14d857f57ce262f4ef", darkIcon: "d445d4bd82781914e876fe63297bca3a");
        private static ThemedIcon SoundtrackSequenceSchedule = new(lightIcon: "c158b9e3bac418e448ef67cb339ece6f", darkIcon: "d9396ae1d22cb1e4397687b44a3f653c");

        public static Texture2D PlayIcon => ResourceLoader.Load<Sprite>(Play.CurrentThemeIcon).texture;
        public static Texture2D PauseIcon => ResourceLoader.Load<Sprite>(Pause.CurrentThemeIcon).texture;
        public static Texture2D StopIcon => ResourceLoader.Load<Sprite>(Stop.CurrentThemeIcon).texture;
        public static Texture2D RewindIcon => ResourceLoader.Load<Sprite>(Rewind.CurrentThemeIcon).texture;
        public static Texture2D FullRewindIcon => ResourceLoader.Load<Sprite>(FullRewind.CurrentThemeIcon).texture;
        public static Texture2D ForwardIcon => ResourceLoader.Load<Sprite>(Forward.CurrentThemeIcon).texture;

        public static Texture2D PlayheadSnapIcon => ResourceLoader.Load<Sprite>(PlayheadSnap.CurrentThemeIcon).texture;
        public static Texture2D DropdownIcon => ResourceLoader.Load<Sprite>(Dropdown.CurrentThemeIcon).texture;
        public static Texture2D JumpFilterFromIcon => ResourceLoader.Load<Sprite>(JumpFilterFrom.CurrentThemeIcon).texture;
        public static Texture2D JumpFilterFromOnIcon => ResourceLoader.Load<Sprite>(JumpFilterFromOn.CurrentThemeIcon).texture;
        public static Texture2D JumpFilterToIcon => ResourceLoader.Load<Sprite>(JumpFilterTo.CurrentThemeIcon).texture;
        public static Texture2D JumpFilterToOnIcon => ResourceLoader.Load<Sprite>(JumpFilterToOn.CurrentThemeIcon).texture;
        public static Texture2D JumpArrowIcon => ResourceLoader.Load<Sprite>(JumpArrow.CurrentThemeIcon).texture;

        public static Texture2D SoundtrackSequenceIcon => ResourceLoader.Load<Sprite>(SoundtrackSequence.CurrentThemeIcon).texture;
        public static Texture2D SoundtrackLayerIcon => ResourceLoader.Load<Sprite>(SoundtrackLayer.CurrentThemeIcon).texture;
        public static Texture2D SoundtrackJumpIcon => ResourceLoader.Load<Sprite>(SoundtrackJump.CurrentThemeIcon).texture;

        public static Texture2D SoundtrackFrameContextIcon => ResourceLoader.Load<Sprite>(SoundtrackFrameContext.CurrentThemeIcon).texture;
        public static Texture2D SoundtrackEventsIcon => ResourceLoader.Load<Sprite>(SoundtrackEvents.CurrentThemeIcon).texture;

        public static Texture2D MetronomeSoundOnIcon => ResourceLoader.Load<Sprite>(MetronomeSoundOn.CurrentThemeIcon).texture;
        public static Texture2D MetronomeSoundOffIcon => ResourceLoader.Load<Sprite>(MetronomeSoundOff.CurrentThemeIcon).texture;
        public static Texture2D LockFieldIcon => ResourceLoader.Load<Sprite>(LockField.CurrentThemeIcon).texture;
        public static Texture2D SoundtrackSequenceScheduleIcon => ResourceLoader.Load<Sprite>(SoundtrackSequenceSchedule.CurrentThemeIcon).texture;
    }
}
