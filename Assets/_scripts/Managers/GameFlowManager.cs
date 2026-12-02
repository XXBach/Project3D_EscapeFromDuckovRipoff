using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private CharacterDataManager _mainCharacter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        _gameOverPanel.SetActive(false);

    }
    private void OnCharacterDied(CharacterDied e)
    {
        Debug.Log("Character Died: " + e._character.name);
        if (e._character == _mainCharacter)
        {
            _gameOverPanel.SetActive(true);
        }
    }
    private void OnEnable()
    {
        Bus<CharacterDied>.OnEvent += OnCharacterDied;
    }
    private void OnDisable()
    {
        Bus<CharacterDied>.OnEvent -= OnCharacterDied;
    }
}
