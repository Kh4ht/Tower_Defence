using UnityEngine;

public class VillagersSys : MonoBehaviour
{
    public static VillagersSys Ins { get; private set; }

    private const int MAX_VILLAGERS = 20;

    private int _villagers = MAX_VILLAGERS;
    public int Villagers
    {
        get => _villagers;
        private set
        {
            if (Mathf.Clamp(value, 0, MAX_VILLAGERS) == _villagers)
                return;

            if (_villagers < value)
            {
                _villagers = value;
                OnVillagersIncrease();

                if (_villagers >= MAX_VILLAGERS)
                    OnMaxVillagers();
            }
            else
            {
                _villagers = value;
                OnVillagersDecrease();
            }

            HasLost = _villagers <= 0;
        }
    }

    public bool HasLost { get; private set; }

    //[Header("« Components »–––––––––––––––––––––––––––––––––––––––––––––––––––––")]

    // █████████████████████████████████████████████████████████████████████████ //

    #region ––––––––––––––––« UNITY EVENT FUNCTIONS »–––––––––––––––––––––––––––

    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    #endregion

    // █████████████████████████████████████████████████████████████████████████ //

    #region ––––––––––––––––« METHODS »–––––––––––––––––––––––––––––––––––––––––

    public void OnMaxVillagers() { }

    public void OnVillagersIncrease() { }

    public void OnVillagersDecrease() { }

    public void AddVillagers(int amount)
        => Villagers += amount;

    public void RemoveVillagers(int amount)
        => Villagers -= amount;

    #endregion
}