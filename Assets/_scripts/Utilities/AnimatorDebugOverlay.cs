using System.Text;
using UnityEngine;

/// <summary>Script debug tạm: gắn lên Player, kéo đúng Animator đang gán trong ThirdPersonController vào.</summary>
public class AnimatorDebugOverlay : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private void Start()
    {
        if (_animator == null) _animator = GetComponentInChildren<Animator>();
        if (_animator == null || _animator.runtimeAnimatorController == null)
        {
            Debug.LogError("Không có Animator hoặc Animator chưa gán Controller", this);
            enabled = false;
            return;
        }

        // Tên tham số phân biệt HOA/thường
        foreach (string name in new[] { "SpeedX", "SpeedZ", "motionSpeed", "isDodging", "isInteracting" })
        {
            bool found = false;
            foreach (var p in _animator.parameters)
                if (p.name == name) found = true;
            if (!found) Debug.LogError($"Animator THIẾU tham số '{name}'", this);
        }

        // apparentSpeed = tốc độ root motion của clip (clip In Place sẽ ra gần 0)
        foreach (var clip in _animator.runtimeAnimatorController.animationClips)
            Debug.Log($"Clip {clip.name}: dài {clip.length:0.00}s, tốc độ {clip.apparentSpeed:0.00} m/s, loop {clip.isLooping}");
    }

    private void OnGUI()
    {
        var sb = new StringBuilder();
        AnimatorStateInfo state = _animator.GetCurrentAnimatorStateInfo(0);

        sb.AppendLine($"SpeedX      = {_animator.GetFloat("SpeedX"):0.00}");
        sb.AppendLine($"SpeedY      = {_animator.GetFloat("SpeedZ"):0.00}");
        sb.AppendLine($"motionSpeed = {_animator.GetFloat("motionSpeed"):0.00}");
        sb.AppendLine($"state.speed = {state.speed:0.00}");
        sb.AppendLine($"state.speedMultiplier = {state.speedMultiplier:0.00}");
        sb.AppendLine($"animator.speed = {_animator.speed:0.00}");
        sb.AppendLine($"Đang chuyển state: {_animator.IsInTransition(0)}");

        foreach (var info in _animator.GetCurrentAnimatorClipInfo(0))
            sb.AppendLine($"  {info.clip.name}: weight {info.weight:0.00}");
        sb.AppendLine($"Đọc từ: {_animator.name}, id={_animator.GetEntityId()}");
        GUI.Box(new Rect(Screen.width - 360, 10, 350, 260), sb.ToString());
    }
}
