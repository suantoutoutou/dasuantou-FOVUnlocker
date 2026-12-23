using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Bsg.GameSettings;
using EFT.Settings.Game;
using EFT.UI.Settings;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace Dasuantou.FOVUnlocker;

[BepInPlugin("com.dasuantou.fovunlocker", "Dasuantou.FOVUnlocker", "1.0.0")]
[BepInDependency("com.sptushonka.core")]
public sealed class Plugin : BasePlugin
{
    internal static ManualLogSource? Logger;
    internal static int Ceiling;
    internal static bool Active;
    // Keep the managed callback and its native delegate alive for the whole session.
    private static readonly System.Func<int, int> Clamp = x => Math.Clamp(x, 50, Ceiling);
    private static Il2CppSystem.Func<int, int>? replacement;
    private readonly List<ModulePatch> patches = new();
    private static readonly int[] Inputs = { 0, 49, 50, 75, 76, 90, 120, 150, 151 };

    public override void Load()
    {
        Logger = Log;
        Log.LogInfo("FOVTEST: 1.0.0 loaded; FOV-specific delegate and integer slider test.");
        if (Application.isBatchMode) return;
        var enabled = Config.Bind("Test", "EnableV2", true, "Enable experimental FOV setting and slider patches. Restart after change.");
        var maximum = Config.Bind("Test", "MaximumFov", 150, "Upper FOV bound (75..150). Restart after change.");
        Ceiling = Math.Clamp(maximum.Value, 75, 150);
        if (!enabled.Value || Ceiling == 75) return;
        try
        {
            replacement = (Il2CppSystem.Func<int, int>)Clamp;
            if (replacement is null || replacement.Invoke(90) != Math.Min(90, Ceiling))
                throw new InvalidOperationException("Native delegate conversion test failed");
            Active = true;
            // These are non-generic, FOV-specific entry points or an exact overload.
            TryEnable(new GroupPatch());
            TryEnable(new ControllerPatch());
            TryEnable(new SliderPatch());
            Log.LogInfo($"FOVTEST: {patches.Count}/3 patch installations succeeded; max={Ceiling}.");
        }
        catch (Exception ex)
        {
            Active = false;
            Log.LogError($"FOVTEST: initialization failed: {ex}");
            foreach (var p in patches) { try { p.Disable(); } catch { } }
        }
    }

    private void TryEnable(ModulePatch patch)
    {
        try { patch.Enable(); patches.Add(patch); }
        catch (Exception ex)
        {
            try { patch.Disable(); } catch { }
            Log.LogWarning($"FOVTEST: could not install {patch.GetType().Name}: {ex}");
        }
    }

    internal static MethodBase CheckTarget(MethodBase? method)
    {
        if (method is null) throw new MissingMethodException("Expected SPT 5.0 method missing");
        if (Harmony.GetPatchInfo(method) is { } info && info.Owners.Any())
            throw new InvalidOperationException($"Existing patch on {method}; not stacking experimental patch");
        return method;
    }

    private static int[] ReadPreprocessor(GameSetting<int> setting)
    {
        // This calls only the preprocessor, not SetValue, and never blocks on an incomplete task.
        return Inputs.Select(x =>
        {
            var task = setting.PreProcessValue(x);
            if (task is null || !task.IsCompleted)
                throw new InvalidOperationException("Preprocessor did not return a completed task");
            return task.Result;
        }).ToArray();
    }

    // Actual key observed in SPT 5.0.0 runtime logs; retain the short key for compatibility.
    internal static bool IsFovKey(string? key) =>
        string.Equals(key, "Settings/Game/FieldOfView", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(key, "FieldOfView", StringComparison.OrdinalIgnoreCase);

    internal static bool EnsureFov(GameSetting<int>? setting, string source)
    {
        if (!Active || setting is null || replacement is null) return false;
        try
        {
            if (!Plugin.IsFovKey(setting.Key))
            {
                Logger?.LogWarning($"FOVTEST: {source}: unexpected setting key {setting.Key}; skipped.");
                return false;
            }
            var expected = Inputs.Select(x => Math.Clamp(x, 50, Ceiling)).ToArray();
            var before = ReadPreprocessor(setting);
            Logger?.LogInfo($"FOVTEST: {source}: accepted key {setting.Key}; before={string.Join(", ", Inputs.Zip(before, (a,b) => $"{a}->{b}"))}");
            if (before.SequenceEqual(expected))
            {
                Logger?.LogInfo($"FOVTEST: {source}: FOV preprocessor already accepts 50..{Ceiling}.");
                return true;
            }
            if (!before.SequenceEqual(Inputs.Select(x => Math.Clamp(x, 50, 75))))
            {
                Logger?.LogWarning($"FOVTEST: {source}: unexpected original FOV preprocessor; skipped.");
                return false;
            }
            // GameSetting wraps a synchronous delegate in this native async closure.
            // Change the delegate held by the object, not its possibly inlined method.
            var asyncProcessor = setting._asyncPreProcessor;
            var closure = asyncProcessor?.Target?.TryCast<GameSetting<int>.__c__DisplayClass22_0>();
            var original = closure?.preProcessor;
            if (closure is null || original is null)
            {
                Logger?.LogWarning($"FOVTEST: {source}: expected synchronous delegate closure not found; skipped.");
                return false;
            }
            bool verified = false;
            try
            {
                closure.preProcessor = replacement;
                var after = ReadPreprocessor(setting);
                Logger?.LogInfo($"FOVTEST: {source}: after={string.Join(", ", Inputs.Zip(after, (a,b) => $"{a}->{b}"))}");
                verified = after.SequenceEqual(expected);
                if (verified) Logger?.LogInfo($"FOVTEST: {source}: native preprocessor verification passed.");
                return verified;
            }
            finally
            {
                if (!verified)
                {
                    closure.preProcessor = original;
                    Logger?.LogWarning($"FOVTEST: {source}: original delegate restored.");
                }
            }
        }
        catch (Exception ex)
        {
            Logger?.LogWarning($"FOVTEST: {source}: skipped after error: {ex}");
            return false;
        }
    }
}

public sealed class GroupPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => Plugin.CheckTarget(typeof(GameSettingsGroup).GetConstructor(Type.EmptyTypes));
    [PatchPostfix]
    public static void Postfix(GameSettingsGroup __instance)
    {
        try { Plugin.EnsureFov(__instance.FieldOfView, "group ctor"); }
        catch (Exception ex) { Plugin.Logger?.LogWarning($"FOVTEST: group ctor: {ex}"); }
    }
}

public sealed class ControllerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => Plugin.CheckTarget(typeof(GameSettingsController).GetMethod(nameof(GameSettingsController.CreateBindings), Type.EmptyTypes));
    [PatchPrefix]
    public static void Prefix(GameSettingsController __instance)
    {
        try { Plugin.EnsureFov(__instance.Group?.FieldOfView, "controller bind"); }
        catch (Exception ex) { Plugin.Logger?.LogWarning($"FOVTEST: controller bind: {ex}"); }
    }
}

public sealed class SliderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => Plugin.CheckTarget(typeof(SettingFloatSlider).GetMethod(nameof(SettingFloatSlider.BindTo), new[] { typeof(GameSetting<int>), typeof(int), typeof(int) }));
    [PatchPrefix]
    public static void Prefix(GameSetting<int> setting, int minValue, ref int maxValue)
    {
        try
        {
            if (!Plugin.Active || setting is null || !Plugin.IsFovKey(setting.Key)) return;
            Plugin.Logger?.LogInfo($"FOVTEST: native FOV slider bind: {minValue}..{maxValue}");
            if (minValue != 50 || maxValue != 75) return;
            if (!Plugin.EnsureFov(setting, "slider bind"))
            {
                Plugin.Logger?.LogWarning("FOVTEST: slider left unchanged; preprocessor not verified.");
                return;
            }
            maxValue = Plugin.Ceiling;
            Plugin.Logger?.LogInfo($"FOVTEST: slider argument expanded to {minValue}..{maxValue}");
        }
        catch (Exception ex) { Plugin.Logger?.LogWarning($"FOVTEST: slider bind: {ex}"); }
    }
}
