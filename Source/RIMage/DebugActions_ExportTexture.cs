using LudeonTK;
using RimWorld;
using Verse;
using UnityEngine;

namespace ModdingTemplate;

public class DebugActions_ExportTexture
{
    [DebugAction("ExportTexture", "Export Texture", actionType = DebugActionType.ToolMap,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    public static void ExportTextureAtCell()
    {
        IntVec3 cell = UI.MouseCell();
        if (!cell.IsValid) return;

        Thing thing = cell.GetFirstThing<Thing>(Find.CurrentMap);
        if (thing == null || thing.Graphic == null)
        {
            Messages.Message("No valid thing found at cursor.", MessageTypeDefOf.RejectInput, false);
            return;
        }

        Texture2D tex = thing.Graphic.MatAt(thing.Rotation, thing).mainTexture as Texture2D;
        if (tex == null)
        {
            Messages.Message($"Could not read texture for {thing.def.defName}.", MessageTypeDefOf.RejectInput, false);
            return;
        }

        byte[] pngBytes = MakeReadableCopy(tex).EncodeToPNG();

        string modFolder = thing.def.modContentPack?.Name ?? "UnknownMod";
        string safeModFolder = SanitizeFileName(modFolder);
        string outDir = Path.Combine(GenFilePaths.SaveDataFolderPath, "ExportedTextures", safeModFolder);
        Directory.CreateDirectory(outDir);

        string outPath = Path.Combine(outDir, $"{thing.def.defName}_{thing.Rotation}.png");
        File.WriteAllBytes(outPath, pngBytes);

        Messages.Message($"Saved texture to: {outPath}", MessageTypeDefOf.PositiveEvent, false);
    }

    private static Texture2D MakeReadableCopy(Texture2D source)
    {
        RenderTexture tmp = RenderTexture.GetTemporary(
            source.width,
            source.height,
            0,
            RenderTextureFormat.Default,
            RenderTextureReadWrite.Linear);

        Graphics.Blit(source, tmp);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = tmp;

        Texture2D readable = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        readable.ReadPixels(new Rect(0, 0, tmp.width, tmp.height), 0, 0);
        readable.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(tmp);
        return readable;
    }

    private static string SanitizeFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name;
    }
}
