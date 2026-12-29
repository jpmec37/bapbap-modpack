using System;
using BlackHpNumbers;
using FiveAugments;
using MelonLoader;

[assembly: MelonInfo(typeof(BAPBAPModpack.BAPBAPModpackMod), "BAPBAPModpack", "1.0.7", "Jpmec37")]
[assembly: MelonGame("gg.bapbap", "BAPBAP")]

namespace BAPBAPModpack
{
    public sealed class BAPBAPModpackMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            InitializeModule("FiveAugments", FiveAugmentsMod.Initialize);
            InitializeModule("BlackHpNumbers", BlackHpNumbersMod.Initialize);
        }

        public override void OnUpdate() => FiveAugmentsMod.Tick();

        public override void OnLateUpdate() => SkipAugmentButtonPatch.AlignButton();

        public override void OnDeinitializeMelon() => BlackHpNumbersMod.Deinitialize();

        private static void InitializeModule(string name, Action initialize)
        {
            try
            {
                initialize();
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"[{name}] Initialization failed: {ex}");
            }
        }
    }
}
