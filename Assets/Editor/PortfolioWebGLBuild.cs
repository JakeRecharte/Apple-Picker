// Added by the portfolio site build (jakerecharte.com), 2026-10-14.
//
// Produces the WebGL build that the site embeds in the Apple Picker project
// dialog. It exists so the build can run headless and be repeated exactly,
// rather than depending on whatever the Build Settings window happened to
// hold. Nothing in the game references it — deleting this file only costs the
// one-command rebuild.
//
//   Unity -quit -batchmode -projectPath "<this project>" \
//         -executeMethod PortfolioWebGLBuild.Build -buildTarget WebGL
//
// The output directory comes from APPLE_PICKER_WEBGL_OUT, defaulting to
// Builds/WebGL inside the project.

using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class PortfolioWebGLBuild
{
    const string Scene = "Assets/Scenes/_Scene_0.unity";

    [MenuItem("Build/WebGL for the portfolio")]
    public static void Build()
    {
        string output = Environment.GetEnvironmentVariable("APPLE_PICKER_WEBGL_OUT");
        if (string.IsNullOrEmpty(output)) output = "Builds/WebGL";

        // Uncompressed, this build is 48MB — too much to commit and too much
        // to send. Gzip takes it to about 17MB.
        //
        // `decompressionFallback` ships a JavaScript decompressor with the
        // loader, so the files work on a static host that does not set
        // Content-Encoding for .gz — which is every host until someone
        // configures one. Gzip rather than Brotli deliberately: Brotli is
        // ~2MB smaller but its JavaScript fallback decompressor is markedly
        // slower, and without server headers the fallback is the only path.
        // If the site ever gets Content-Encoding headers, the faster setup is
        // Brotli with this flag off — but then the headers are load-bearing
        // and the build breaks anywhere they are missing.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        // The page around the canvas is the site's, not Unity's: the minimal
        // template is a bare canvas with no Unity chrome or logo.
        PlayerSettings.WebGL.template = "APPLICATION:Minimal";

        // It sits in an iframe the visitor may scroll past or tab away from.
        PlayerSettings.runInBackground = false;
        PlayerSettings.WebGL.dataCaching = true;

        PlayerSettings.SetManagedStrippingLevel(
            NamedBuildTarget.WebGL, ManagedStrippingLevel.High);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { Scene },
            locationPathName = output,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        Debug.Log($"[portfolio] WebGL build {summary.result} -> {output} " +
                  $"({summary.totalSize / (1024 * 1024)} MB, {summary.totalTime})");

        EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
