using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static NoiseEmitted;

/// <summary>
/// Gắn vào 1 GameObject bất kỳ trong scene (vd. "Cheats").
/// F1 master | F2 AlwaysHeadshot | F3 AutoAimHead | F4 NoSpread | F5 NoRecoil
/// F6 InfiniteAmmo | F7 AlwaysMeleeCrit | F8 OneHitKill | F9 ẩn/hiện overlay
/// </summary>
public class CheatOverlay : MonoBehaviour
{
    [SerializeField] private bool _showOverlay = true;
    [SerializeField] private int _maxLogLines = 5;

    private readonly Queue<string> _log = new Queue<string>();
    private GUIStyle _style;

    private void OnEnable()
    {
        Bus<DamageDealt>.OnEvent += OnDamageDealt;
        Bus<BleedChanged>.OnEvent += OnBleedChanged;
    }
    private void OnDisable()
    {
        Bus<DamageDealt>.OnEvent -= OnDamageDealt;
        Bus<BleedChanged>.OnEvent -= OnBleedChanged;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.f1Key.wasPressedThisFrame) CheatFlags.MasterEnabled = !CheatFlags.MasterEnabled;
        if (kb.f2Key.wasPressedThisFrame) CheatFlags.Toggle(Cheat.AlwaysHeadshot);
        if (kb.f3Key.wasPressedThisFrame) CheatFlags.Toggle(Cheat.AutoAimHead);
        if (kb.f4Key.wasPressedThisFrame) CheatFlags.Toggle(Cheat.NoSpread);
        if (kb.f5Key.wasPressedThisFrame) CheatFlags.Toggle(Cheat.NoRecoil);
        if (kb.f6Key.wasPressedThisFrame) CheatFlags.Toggle(Cheat.InfiniteAmmo);
        if (kb.f7Key.wasPressedThisFrame) CheatFlags.Toggle(Cheat.AlwaysMeleeCrit);
        if (kb.f8Key.wasPressedThisFrame) CheatFlags.Toggle(Cheat.OneHitKill);
        if (kb.f9Key.wasPressedThisFrame) _showOverlay = !_showOverlay;
    }

    private void OnDamageDealt(DamageDealt e)
    {
        string tag = e._isHeadshot ? "HEADSHOT!" : e._isCrit ? "CRIT!" : "hit";
        string target = e._target != null ? e._target.name : "?";
        _log.Enqueue($"{tag}  {e._amount:0.#}  ->  {target}");
        while (_log.Count > _maxLogLines) _log.Dequeue();
    }
    private void OnBleedChanged(BleedChanged e)
    {
        string target = e._character != null ? e._character.name : "?";
        _log.Enqueue(e._stacks > 0
            ? $"<color=red>BLEEDING x{e._stacks}</color>  ->  {target}"
            : $"bleed ended  ->  {target}");
        while (_log.Count > _maxLogLines) _log.Dequeue();
    }
    private void OnGUI()
    {
        if (!_showOverlay) return;

        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true };
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"[F1] CHEATS: {OnOff(CheatFlags.MasterEnabled)}");
        Line(sb, "F2", "Always Headshot", Cheat.AlwaysHeadshot);
        Line(sb, "F3", "Auto Aim Head", Cheat.AutoAimHead);
        Line(sb, "F4", "No Spread", Cheat.NoSpread);
        Line(sb, "F5", "No Recoil", Cheat.NoRecoil);
        Line(sb, "F6", "Infinite Ammo", Cheat.InfiniteAmmo);
        Line(sb, "F7", "Always Melee Crit", Cheat.AlwaysMeleeCrit);
        Line(sb, "F8", "One Hit Kill", Cheat.OneHitKill);
        sb.AppendLine();
        foreach (string line in _log) sb.AppendLine(line);

        GUI.Label(new Rect(12, 12, 420, 400), sb.ToString(), _style);
    }

    private static void Line(System.Text.StringBuilder sb, string key, string label, Cheat cheat)
    {
        // Công tắc bật nhưng master tắt -> hiện xám để biết chưa có tác dụng
        bool toggled = CheatFlags.IsToggledOn(cheat);
        string state = toggled ? (CheatFlags.MasterEnabled ? OnOff(true) : "<color=grey>ON (master off)</color>") : OnOff(false);
        sb.AppendLine($"[{key}] {label}: {state}");
    }

    private static string OnOff(bool on) => on ? "<color=lime>ON</color>" : "<color=red>OFF</color>";
}
