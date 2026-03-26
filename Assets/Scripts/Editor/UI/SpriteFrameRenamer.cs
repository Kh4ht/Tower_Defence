using UnityEngine;
using UnityEditor;

/// <summary>
/// Automatically renames imported sprite frames so that instead of Unity's default
/// "Frame_0, Frame_1, ..." naming, the frames will be renamed to:
///  
///     FileName_0, FileName_1, FileName_2, ...
/// 
/// where "FileName" is the name of the imported texture asset.
/// </summary>
public class SpriteFrameRenamer : AssetPostprocessor
{
    /// <summary>
    /// Called by Unity after sprite slicing is completed during asset import.
    /// This method renames each generated Sprite so its name matches:
    /// 
    ///     {TextureName}_{Index}
    /// 
    /// Example:
    ///     "character_idle.png" → "character_idle_0", "character_idle_1", ...
    /// </summary>
    /// <param name="texture">The imported texture.</param>
    /// <param name="sprites">All sliced sprites generated from the texture.</param>
    void OnPostprocessSprites(Texture2D texture, Sprite[] sprites)
    {
        // Use the texture file name without extension.
        string baseName = texture.name;

        for (int i = 0; i < sprites.Length; i++)
        {
            // Rename each sprite to match the format: FileName_0, FileName_1, ...
            sprites[i].name = $"{baseName}_{i}";
        }
    }
}
