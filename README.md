# RimWorld 1.7 Mod Template

A clean starter template for building C# and XML mods for **RimWorld 1.7** (.NET 10).

## Prerequisites

- **RimWorld 1.7**
- **.NET 10 SDK**
- I have only tested this Template in JetBrains Rider. It might work in other IDE but I have no clue. If you want to add support for other IDEs a PR is much appreciated.
- I have created this template on Linux so file paths might need to be adjusted for windows.

## Getting Started

1. **Clone or use this template** into your RimWorld `Mods/` folder (or symlink it there).
2. **Configure your RimWorld path:**
   - Copy `Source/ModdingTemplate/ModdingTemplate.csproj.user.example` to `Source/ModdingTemplate/ModdingTemplate.csproj.user` (this file is gitignored).
   - Set `<RimWorldDir>` to the directory containing your RimWorld 1.7 DLLs (`Assembly-CSharp.dll`, `RimWorld.dll`, `UnityStubs.dll`, `Waylith.dll`):
     ```xml
     <Project Sdk="Microsoft.NET.Sdk">
       <PropertyGroup>
         <RimWorldDir>/path/to/rimworld/folder</RimWorldDir>
       </PropertyGroup>
     </Project>
     ```
3. **Build the mod:**
   - Open `Source/ModdingTemplate/ModdingTemplate.slnx` in your IDE and build, or run:
     ```bash
     dotnet build Source/ModdingTemplate/ModdingTemplate.csproj
     ```
   - The compiled assembly outputs automatically to `1.7/Assemblies/ModdingTemplate.dll`.

## Renaming for a New Mod

When starting a new mod from this template, update:

1. **Folder & Project Names:** Rename the root folder, `Source/ModdingTemplate/`, `.csproj`, `.csproj.user`, and `.slnx` files.
2. **Namespace & Entry Class:** Update `namespace ModdingTemplate;` and the `Mod` subclass in `ModdingTemplate.cs`.
3. **Mod Metadata:** Edit `<name>`, `<author>`, `<packageId>`, and `<description>` in `About/About.xml`.

## Optional: Enabling Harmony

To use Harmony for runtime patching:

1. Uncomment the `Lib.Harmony` `<PackageReference>` block in `ModdingTemplate.csproj` (`ExcludeAssets="runtime"` is already configured so `0Harmony.dll` is not copied into `1.7/Assemblies/`).
2. Add Harmony as a dependency in `About/About.xml` (`brrainz.harmony`).

## Directory Structure

```text
ModdingTemplate/
├── About/                  # Mod metadata (About.xml, Preview.png)
├── 1.7/
│   ├── Assemblies/         # Compiled mod DLLs (ignored by Git)
│   ├── Defs/               # XML Defs
│   ├── Languages/          # Translations (Keyed, DefInjected)
│   ├── Patches/            # XML PatchOperations
│   ├── Sounds/             # Custom audio files
│   └── Textures/           # Custom textures and UI icons
├── Source/
│   └── ModdingTemplate/    # C# project and solution files
└── LoadFolders.xml         # Version-specific folder mapping
