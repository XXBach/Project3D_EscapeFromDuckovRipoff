using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Gắn lên Player. Quét vật tương tác gần nhất (mỗi 0.1s), bấm Interact (F) để tương tác.</summary>
public class Interactor : MonoBehaviour
{
    [SerializeField] private float _radius = 2.5f;
    [SerializeField] private float _scanInterval = 0.1f;
    [Tooltip("Layer Interactable. Để trống sẽ tự dùng layer tên 'Interactable'")]
    [SerializeField] private LayerMask _interactableMask;
    [Tooltip("Không bắt buộc. Để trống thì gợi ý được vẽ bằng OnGUI")]
    [SerializeField] private TMP_Text _promptText;

    private readonly Collider[] _hits = new Collider[16];
    private PlayerInput _playerInput;
    private IInteractable _current;
    private MonoBehaviour _currentBehaviour;     // để kiểm tra Unity-null (interface không có)
    private float _nextScanTime;
    private string _prompt = string.Empty;

    private void Awake() => _playerInput = GetComponent<PlayerInput>();

    private void Update()
    {
        if (Time.time >= _nextScanTime)
        {
            _nextScanTime = Time.time + _scanInterval;
            Scan();
        }

        if (_current != null && _currentBehaviour == null) ClearCurrent();   // vật vừa bị Destroy

        if (_current != null && _current.CanInteract && InputUtility.WasPressed(_playerInput, "Interact", Key.F))
            _current.Interact(gameObject);
    }

    private void Scan()
    {
        int mask = _interactableMask.value != 0 ? _interactableMask.value : LayerMask.GetMask("Interactable");
        int count = Physics.OverlapSphereNonAlloc(transform.position, _radius, _hits, mask, QueryTriggerInteraction.Collide);

        IInteractable best = null;
        MonoBehaviour bestBehaviour = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            IInteractable candidate = _hits[i].GetComponentInParent<IInteractable>();
            if (candidate == null || !candidate.CanInteract) continue;
            float d = (_hits[i].bounds.center - transform.position).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = candidate;
                bestBehaviour = candidate as MonoBehaviour;
            }
        }

        if (best == null) { ClearCurrent(); return; }
        _current = best;
        _currentBehaviour = bestBehaviour;
        SetPrompt($"[F] {best.InteractionPrompt}");
    }

    private void ClearCurrent()
    {
        _current = null;
        _currentBehaviour = null;
        SetPrompt(string.Empty);
    }

    private void SetPrompt(string text)
    {
        _prompt = text;
        if (_promptText != null) _promptText.text = text;
    }

    private void OnGUI()
    {
        if (_promptText != null || string.IsNullOrEmpty(_prompt) || InventoryPanelManager.IsInventoryOpen) return;
        var style = new GUIStyle(GUI.skin.box) { fontSize = 20, alignment = TextAnchor.MiddleCenter };
        GUI.Box(new Rect(Screen.width * 0.5f - 150f, Screen.height - 120f, 300f, 40f), _prompt, style);
    }
}
