using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

// Build Web per Combo (https://combo.onionrings.dev/publishing.md).
// Menu: Tools > Build for Combo (Web)
// Riga di comando:
//   Unity.exe -batchmode -quit -projectPath <progetto> -buildTarget WebGL -executeMethod ComboWebBuild.Build -logFile -
public static class ComboWebBuild
{
    const string OutputDir = "Builds/Web";
    const int Width = 960;      // 16:9
    const int Height = 540;

    [MenuItem("Tools/Build for Combo (Web)")]
    public static void Build()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

        ApplySettings();

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();

        // Cartella vuota: niente file vecchi nello ZIP
        if (Directory.Exists(OutputDir)) Directory.Delete(OutputDir, true);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = scenes,
            locationPathName = OutputDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        });

        BuildSummary summary = report.summary;
        Debug.Log($"[ComboWebBuild] {summary.result}: {summary.totalSize / (1024f * 1024f):F1} MiB, {summary.totalErrors} errori -> {Path.GetFullPath(OutputDir)}");

        if (Application.isBatchMode && summary.result != BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }

    static void ApplySettings()
    {
        // Template Assets/WebGLTemplates/Combo: solo il gioco, a tutta finestra -> su Combo scegliere "HTML / Godot / custom template"
        PlayerSettings.WebGL.template = "PROJECT:Combo";
        PlayerSettings.defaultWebScreenWidth = Width;
        PlayerSettings.defaultWebScreenHeight = Height;

        // Compressione Brotli, niente fallback, niente multithreading, nomi file originali
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.threadsSupport = false;
        PlayerSettings.WebGL.nameFilesAsHashes = false;

        // Solo WebGL2 (niente WebGPU)
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });

        // Dimensione: niente splash Unity (opzionale da Unity 6), codice il più piccolo possibile
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.High);
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
        UnityEditor.WebGL.UserBuildSettings.codeOptimization = UnityEditor.WebGL.WasmCodeOptimization.DiskSizeLTO;

        EditorUserBuildSettings.development = false;
        AssetDatabase.SaveAssets();
    }
}
