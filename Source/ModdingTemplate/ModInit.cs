using Verse;

namespace ModdingTemplate;

public class ModInit : Mod
{
    public const string ModId = "Split.RIMage";
    public ModInit(ModContentPack content) : base(content)
    {
        Log.Message($"[{ModId}] Loaded");
    }
}
