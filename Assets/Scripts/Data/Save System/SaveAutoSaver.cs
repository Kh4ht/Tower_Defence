using System.Collections;
using KH;
using NaughtyAttributes;
using UnityEngine;

[DisallowMultipleComponent]
public class SaveAutoSaver : MonoBehaviour
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    public static SaveAutoSaver Ins;

    #region SERIALIZABLE FIELDS █ █ █

    [HorizontalLine(color: EColor.Green)]

    [Tooltip("Enable periodic autosave")]
    public bool enableAutoSave = true;

    [Tooltip("Save every N seconds when enabled")]
    public float autoSaveInterval = 30f;

    #endregion
    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
            DontDestroyOnLoad(this);
        }
        else Destroy(gameObject);

        // Ensure save system loaded
        SaveManager.Load();
    }

    private void OnEnable()
    {
        if (enableAutoSave)
            StartCoroutine(AutoSaveCoroutine());
    }

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    private IEnumerator AutoSaveCoroutine()
    {
        while (enableAutoSave)
        {
            yield return new WaitForSeconds(autoSaveInterval);
            SaveManager.Save();
            Debug.Log("[SaveAutoSaver] Auto-saved.");
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) 
            SaveManager.Save();
    }

    private void OnApplicationQuit()
    {
        SaveManager.Save();
    }

    [Button("Save")]
    private void ManualSave()
    {
        SaveManager.Save();
        KHDebug.Log("[SaveAutoSaver] Manually-saved.");
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████



    #endregion
}