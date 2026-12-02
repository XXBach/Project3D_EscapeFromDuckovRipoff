using UnityEngine;

public class WorldCanvasBillboard : MonoBehaviour
{
    private Camera _cam;

    private void LateUpdate()
    {
        if (_cam == null) _cam = Camera.main;
        if (_cam == null) return;
        transform.rotation = _cam.transform.rotation;
    }
}