using Verse;

namespace ModdingTemplate;

public class ModdingTemplate : Mod
{
    public ModdingTemplate(ModContentPack content) : base(content)
    {
        // DONT FORGET TO EDIT YOUR RIMWORLD PATH IN "ModdingTemplate.csproj.user"
        Log.Message("[ModdingTemplate] Loaded");
    }
}