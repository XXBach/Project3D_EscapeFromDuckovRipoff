using UnityEngine;

[CreateAssetMenu(fileName = "KeyStats", menuName = "Scriptable Objects/KeyStats")]
public class KeyStats : ItemIdentifier
{
    [SerializeField] private string _keyID;
    public string KeyID => _keyID;
}
