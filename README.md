# AmuseAI - NSFW Filters Removed & Custom Build

**Project Objective:** The main purpose of this project is to provide a version of Amuse AI with **NSFW (Not Safe For Work) content filtering mechanisms completely disabled**, while also fixing build issues related to missing proprietary dependencies.

## 🔓 NSFW Filter Removal Details
The original Amuse AI application implements a two-layer filtering system: one for text prompts and one for generated visual content. In this fork, both have been **removed** at the source code level.

### How it was removed?
The filtering logic is centralized in `Amuse.UI\Services\ModeratorService.cs`. The following modifications were applied to neutralize it without breaking the application's compilation:

1.  **Force-Disabled Content Filter Model:**
    The `IsContentFilterEnabled` property was altered to always return `false`.
    ```csharp
    // Modified code:
    public bool IsContentFilterEnabled => false; // NSFW filter disabled
    ```
    *Effect:* The application believes the filter is synonymous with "off". It acts as if the user disabled it (even if settings say otherwise) and does not load the `ContentFilter.onnx` model into memory, saving VRAM.

2.  **Bypassed Prompt Word Analysis:**
    The `ContainsExplicitContentAsync` method was rewritten to perform no checks and immediately return `false`.
    ```csharp
    // Modified code:
    public async Task<bool> ContainsExplicitContentAsync(string prompt)
    {
        // NSFW filter disabled - always allow all prompts
        await Task.CompletedTask;
        return false;
    }
    ```
    *Effect:* Users can input any prompt. The "Auto Moderator" warning dialog is never triggered, and the generation process is never blocked by text analysis.

---

## 🚧 Encountered Build Issues & Solutions

Below are the critical issues encountered when building this project from scratch (due to it relying on proprietary/unavailable feeds) and the solutions applied:

### 1. MIGraphX NuGet Package Issue
*   **Issue:** The project depends on `Microsoft.ML.OnnxRuntime.MIGraphX.Windows`. This package is not available on public NuGet repositories.
*   **Solution:**
    *   Removed the reference from `.csproj`.
    *   Manually added `OrtMIGraphXProviderOptions.cs` to handle the missing class.
    *   **Requirement:** You must copy `migraphx.dll` and related AMD DLLs from an official Amuse installation to the build output folder manually.

### 2. Licensed Font Issue (Crash on Startup)
*   **Issue:** The app crashes if `FontAwesome Pro` files are missing.
*   **Solution:**
    *   Workaround: Replacing the missing fonts with standard `arial.ttf` (renamed to match required filenames) allows the app to launch.

### 3. Missing Plugins
*   **Issue:** Crashes if `Plugins\ContentFilter` is missing.
*   **Solution:**
    *   Copy the `Plugins` folder from an official installation to the output directory.

---

## 🚀 Build Guide

### Requirements
*   .NET 8.0 SDK
*   Windows 10/11
*   Existing Amuse Installation (source of DLLs)

### Steps
1.  **Clone & Restore:**
    ```powershell
    git clone <repo>
    cd <repo>
    dotnet restore
    ```

2.  **Fix Fonts:**
    Run the PowerShell script to populate `Amuse.UI\Fonts` with dummy fonts (see "Encountered Issues" above or previous scripts).

3.  **Build:**
    ```powershell
    dotnet build Amuse.sln --configuration Release
    ```

4.  **Copy Dependencies (Crucial):**
    Copy all `.dll` files and the `Plugins` folder from `C:\Program Files\Amuse\` to your build output directory: `Amuse.UI\bin\x64\Release\net8.0-windows10.0.17763.0\`.

---

## 🔧 All Code Changes Summary

1.  **Amuse.UI/Services/ModeratorService.cs:**
    *   Disables `IsContentFilterEnabled`.
    *   Bypasses `ContainsExplicitContentAsync`.
2.  **Amuse.UI.csproj:**
    *   Removed `Microsoft.ML.OnnxRuntime.MIGraphX.Windows` references.
3.  **Amuse.UI/Extensions/OrtMIGraphXProviderOptions.cs:**
    *   Added helper class to replace missing library code.
4.  **Amuse.UI/Services/DeviceService.cs:**
    *   Adapted to use the manual MIGraphX extension.