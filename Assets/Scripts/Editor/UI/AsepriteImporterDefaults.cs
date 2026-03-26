using UnityEngine;
using UnityEditor;

/// <summary>
/// Automatically applies custom default import settings to all incoming
/// Aseprite (.ase / .aseprite) files.  
/// 
/// This allows you to override Unity's built-in defaults so that any new Aseprite
/// asset imported into the project will use the values you prefer, such as:
///     • generateModelPrefab = false
///     • generateAnimationClips = false
///     • spritePadding = 10
/// 
/// The settings are applied during the import process via Unity's
/// <see cref="AssetPostprocessor"/> hooks.
/// </summary>
public class AsepriteImporterDefaults : AssetPostprocessor
{
    /// <summary>
    /// Called before Unity imports any asset.  
    /// 
    /// Checks if the asset being imported is an Aseprite file (.ase or .aseprite).
    /// If so, retrieves the <c>AsepriteImporter</c> and overrides its default
    /// import settings with the custom values defined here.
    /// 
    /// These settings apply automatically to:
    ///     • Newly imported Aseprite files  
    ///     • Existing Aseprite files when reimported  
    /// </summary>
    void OnPreprocessAsset()
    {
        // Only modify .ase or .aseprite files
        if (!assetPath.EndsWith(".ase") && !assetPath.EndsWith(".aseprite"))
            return;

        // Access the Aseprite importer
        var importer = assetImporter as UnityEditor.U2D.Aseprite.AsepriteImporter;
        if (importer == null)
            return;

        // ------------------------------
        // Custom default import settings
        // ------------------------------

        // Disable model prefab generation
        importer.generateModelPrefab = false;

        // Disable animation clips generation
        importer.generateAnimationClips = false;

        // Set sprite padding
        importer.spritePadding = 10;

        // Mark importer dirty so Unity saves changes
        EditorUtility.SetDirty(importer);
    }
}
