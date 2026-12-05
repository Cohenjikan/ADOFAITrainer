using HarmonyLib;
using HitBounds = scrMisc.HitMarginGeneralWithXPerfectValues<double>;

namespace ADOFAITrainer
{
    // Widen the hit-judgement window. Same as src/Patches.cs; only the integrity flag
    // reference differs (Plugin→Trainer).
    //
    // Since the 2026-11 game update the boundaries come back as a struct
    // (Counted / Perfect / Pure / XPerfect) instead of a single double, and the game judges a
    // tap one of two ways (scrPlanet.GetHitMargin):
    //   · async input on  → GetHitMarginInSec → GetAdjustedTimeBoundaries   (seconds)
    //   · async input off → GetHitMarginInDeg → GetAdjustedAngleBoundaryInDeg (degrees)
    // Both are patched so the window widens whichever input mode the player uses.
    internal static class JudgeWiden
    {
        internal static void Scale(ref HitBounds b)
        {
            if (!Trainer.Ok || !Cheats.widenJudge) return;
            double m = System.Math.Max(1.0, Cheats.judgeMult);
            b.Counted *= m;
            b.Perfect *= m;
            b.Pure *= m;
            b.XPerfect *= m;
        }
    }

    [HarmonyPatch(typeof(scrMisc), nameof(scrMisc.GetAdjustedAngleBoundaryInDeg))]
    internal static class JudgeWindowAnglePatch
    {
        private static void Postfix(ref HitBounds __result) => JudgeWiden.Scale(ref __result);
    }

    [HarmonyPatch(typeof(scrMisc), "GetAdjustedTimeBoundaries")]
    internal static class JudgeWindowTimePatch
    {
        private static void Postfix(ref HitBounds __result) => JudgeWiden.Scale(ref __result);
    }
}
