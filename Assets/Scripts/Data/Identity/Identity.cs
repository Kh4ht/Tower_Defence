using System;
using NaughtyAttributes;
using UnityEngine;

[Serializable]
public class Identity
{
    [HideInInspector]
    public string ID;

    [SerializeField, Tooltip("This Field Is Read-Only To Show the ID, You Can't Change It Manually.")]
    private string _ID;

    [SerializeField]
    private string _displayName;

    [SerializeField, ShowAssetPreview, Tooltip("The image that represents the owner.")]
    private Sprite _displayIcon;

    [Space, SerializeField, TextArea(2, 10)]
    private string _description;

    public string DisplayName => _displayName;
    public string Description => _description;
    public Sprite DisplayIcon => _displayIcon;

    public void SetDisplayNameAs(string newName)
    {
        _displayName = newName;
    }

    public void SetDescriptionAs(string newDescription)
    {
        _description = newDescription;
    }

    public void SetDisplayIconAs(Sprite newIcon)
    {
        _displayIcon = newIcon;
    }

    /// <summary>
    /// Get all identity fields as out parameters.
    /// </summary>
    public void GetIdentityAs(out string id, out string name, out Sprite icon, out string desc)
    {
        id = ID;
        name = _displayName;
        icon = _displayIcon;
        desc = _description;
    }

#if UNITY_EDITOR
    public void OnValidate()
    {
        // Show the ID in inspector (read-only)
        _ID = ID;
    }
#endif

#if UNITY_EDITOR
    /// <summary>
    /// Generate a unique ID if empty.
    /// You must pass the owner ScriptableObject or MonoBehaviour
    /// so that SetDirty can mark it for saving.
    /// </summary>
    public void GenerateIDIfEmpty(UnityEngine.Object owner)
    {
        if (string.IsNullOrEmpty(ID))
        {
            ID = owner.name + "__" + Guid.NewGuid().ToString().Substring(0, 8);
            UnityEditor.EditorUtility.SetDirty(owner);
        }
    }
#endif
#if UNITY_EDITOR
    /// <summary>
    /// Empty the ID.
    /// You must pass the owner ScriptableObject or MonoBehaviour
    /// so that SetDirty can mark it for saving.
    /// Use it for one time, then remove it to avoid unwanted ID resets.
    /// </summary>
    public void ResetID(UnityEngine.Object owner)
    {
        if (!string.IsNullOrEmpty(ID))
        {
            ID = "";
            UnityEditor.EditorUtility.SetDirty(owner);
        }
    }
#endif
}
