using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSys : MonoBehaviour
{
    public static MainMenuSys Ins;

    [SerializeField] private TextMeshProUGUI lvlName;
    [SerializeField] private TextMeshProUGUI lvlDescription;

    private LevelData selectedLevelData;

    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

    void Awake()
    {
        if (Ins == null)
            Ins = this;
        else
            Destroy(this);
    }

    #endregion
    #region METHODS ████████████████████████████████████████████████████████████████████████████████████████████

    public void SetSelectedLevelData(LevelData ld) => selectedLevelData = ld;

    public void LoadSelectedLevelScene()
    {
        SceneManager.LoadScene(selectedLevelData.sceneName);
    }

    public void SetLvlPanelTxt()
    {
        lvlName.text = selectedLevelData.Identity.DisplayName;
        lvlDescription.text = selectedLevelData.Identity.Description;
    }

    #endregion
}
