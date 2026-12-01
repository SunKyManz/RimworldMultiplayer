using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Multiplayer.Client.AsyncTime;
using RimWorld;
using Verse;

namespace Multiplayer.Client.Patches
{
    // [LFS] UI Rethemed - Main Bar draws its own time controls. In multiplayer the game speed only changes through
    // commands, and Multiplayer sends them from the vanilla controls (TimeControlPatch), so the mod's controls did
    // nothing and the game stayed paused.

    /// The speed menu sets TickManager.CurTimeSpeed directly
    [HarmonyPatch]
    static class UIRethemedSetSpeedPatch
    {
        private const string Target = "UIRethemed.MainBar.BarControls:SetSpeed";

        static bool Prepare() => AccessTools.TypeByName("UIRethemed.MainBar.BarControls") != null;

        static MethodBase TargetMethod() => AccessTools.Method(Target, [typeof(TimeSpeed)]);

        static bool Prefix(TimeSpeed __0)
        {
            if (Multiplayer.Client == null) return true;

            TimeControlPatch.RequestTimeSpeed(__0);
            return false;
        }
    }

    /// The speed hotkeys (pause, 1-3, faster/slower) are handled by vanilla TimeControls.DoTimeControlsGUI, which the
    /// mod calls offscreen; Multiplayer's version sends them as commands
    [HarmonyPatch]
    static class UIRethemedHotkeysPatch
    {
        private const string Target = "UIRethemed.MainBar.BarControls:HiddenControls";

        static bool Prepare() => AccessTools.TypeByName("UIRethemed.MainBar.BarControls") != null;

        static MethodBase TargetMethod() => AccessTools.Method(Target);

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> insts)
        {
            var vanilla = AccessTools.Method(typeof(TimeControls), nameof(TimeControls.DoTimeControlsGUI));
            var mp = AccessTools.Method(typeof(TimeControlPatch), nameof(TimeControlPatch.DoTimeControlsGUI));
            var replaced = 0;

            foreach (var inst in insts)
            {
                if (inst.operand as MethodInfo == vanilla)
                {
                    inst.operand = mp;
                    replaced++;
                }

                yield return inst;
            }

            if (replaced == 0)
                Multiplayer.LoadingError($"{Target}: no call to TimeControls.DoTimeControlsGUI found, " +
                                         "the speed hotkeys won't work in multiplayer");
        }
    }
}
