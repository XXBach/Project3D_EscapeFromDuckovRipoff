using UnityEngine;
[System.Serializable]
public class Ammo
{
    [SerializeField] protected AmmoBaseStats _baseStats;
    public AmmoBaseStats BaseStats
    {
        get { return _baseStats; }
        set { _baseStats = value; }
    }
}
