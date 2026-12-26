using BepInEx;
using BepInEx.Unity.IL2CPP;
using DrakiaXYZ.SearchOpenContainers.Patches;
using SPTushonka.Reflection.Patching;

namespace DrakiaXYZ.SearchOpenContainers
{
    [BepInPlugin("xyz.drakia.searchopencontainers", "DrakiaXYZ-SearchOpenContainers", "1.6.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class SearchOpenContainersPlugin : BasePlugin
    {
        public override void Load()
        {
            new ContainerMenuPatch().Enable();

            ModulePatch.Summarise("SearchOpenContainers");
        }
    }
}
