using BepInEx;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;
using Tosox.RediscoveredLootFix.Patches;

namespace Tosox.RediscoveredLootFix
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        private readonly ModulePatch[] _patches =
        [
            new SetItemAsKnownPatch(),
            new GridViewShowPatch()
        ];

        public override void Load()
        {
            foreach (var patch in _patches)
                patch.Enable();

            Log.LogInfo("Plugin loaded successfully");
        }
    }
}
