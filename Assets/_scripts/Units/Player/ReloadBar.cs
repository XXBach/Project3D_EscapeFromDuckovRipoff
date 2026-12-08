using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Thanh tiến độ reload. Nghe ReloadStarted (thời gian reload thật của súng); duration &lt;= 0 = hủy.</summary>
public class ReloadBar : MonoBehaviour
{
    [SerializeField] private Slider _reloadBar;
    [SerializeField] private CanvasGroup _reloadBarCanvasGroup;
    private Coroutine _routine;

    private void Awake()
    {
        if (_reloadBar == null) _reloadBar = GetComponent<Slider>();
        HideReloadBar();
        Bus<ReloadStarted>.OnEvent += OnReloadStarted;
    }
    private void OnDestroy() => Bus<ReloadStarted>.OnEvent -= OnReloadStarted;

    public void UpdateReloadBar(float progress) => _reloadBar.value = progress;
    public void ShowReloadBar() => _reloadBarCanvasGroup.alpha = 1f;
    public void HideReloadBar() => _reloadBarCanvasGroup.alpha = 0f;

    private void OnReloadStarted(ReloadStarted e)
    {
        if (_routine != null) { StopCoroutine(_routine); _routine = null; }
        if (e._duration <= 0f) { HideReloadBar(); return; }

        ShowReloadBar();
        _routine = StartCoroutine(ReloadCoroutine(e._duration));
    }

    private IEnumerator ReloadCoroutine(float reloadDuration)
    {
        float elapsedTime = 0f;
        UpdateReloadBar(0f);
        while (elapsedTime < reloadDuration)
        {
            elapsedTime += Time.deltaTime;
            UpdateReloadBar(Mathf.Clamp01(elapsedTime / reloadDuration));
            yield return null;
        }
        _routine = null;
        HideReloadBar();
    }
}