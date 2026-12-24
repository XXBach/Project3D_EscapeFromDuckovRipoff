using System.Collections.Generic;
using StarterAssets;
using UnityEngine;

public class GhostTrail : MonoBehaviour
{
    [SerializeField] private ThirdPersonController _controller;
    [Tooltip("Kéo SkinnedMeshRenderer hoặc MeshRenderer của nhân vật vào")]
    [SerializeField] private Renderer[] _sources;
    [SerializeField] private Material _ghostMaterial;
    [SerializeField] private Color _color = new Color(0.3f, 0.8f, 1f, 0.5f);
    [SerializeField] private float _interval = 0.04f;
    [SerializeField] private float _lifetime = 0.25f;

    private class Ghost
    {
        public Mesh Mesh;       // mesh sẽ vẽ
        public Mesh Baked;      // mesh riêng để bake skinned mesh
        public Matrix4x4 Matrix;
        public float Age;
    }

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private readonly List<Ghost> _active = new List<Ghost>();
    private readonly Stack<Ghost> _pool = new Stack<Ghost>();
    private MaterialPropertyBlock _block;
    private float _timer;

    private void Awake()
    {
        _block = new MaterialPropertyBlock();
        if (_controller == null) _controller = GetComponent<ThirdPersonController>();
    }

    // LateUpdate: lúc này animation đã áp pose xong
    private void LateUpdate()
    {
        _timer -= Time.deltaTime;
        if (_controller.MCState == PlayerState.Dodge && _timer <= 0f)
        {
            _timer = _interval;
            foreach (Renderer source in _sources) Capture(source);
        }

        for (int i = _active.Count - 1; i >= 0; i--)
        {
            Ghost g = _active[i];
            g.Age += Time.deltaTime;
            if (g.Age >= _lifetime)
            {
                _active.RemoveAt(i);
                _pool.Push(g);
                continue;
            }

            Color c = _color;
            c.a *= 1f - g.Age / _lifetime;
            _block.SetColor(BaseColor, c);

            var rp = new RenderParams(_ghostMaterial) { matProps = _block };
            for (int s = 0; s < g.Mesh.subMeshCount; s++)
                Graphics.RenderMesh(rp, g.Mesh, s, g.Matrix);
        }
    }

    private void Capture(Renderer source)
    {
        if (source == null || !source.enabled || !source.gameObject.activeInHierarchy) return;

        Ghost g = _pool.Count > 0 ? _pool.Pop() : new Ghost();

        if (source is SkinnedMeshRenderer skinned)
        {
            if (g.Baked == null) g.Baked = new Mesh();
            skinned.BakeMesh(g.Baked, true);
            g.Mesh = g.Baked;
        }
        else if (source.TryGetComponent(out MeshFilter filter))
        {
            g.Mesh = filter.sharedMesh;   // mesh tĩnh (capsule, súng) dùng lại luôn
        }
        else
        {
            _pool.Push(g);
            return;
        }

        g.Matrix = source.localToWorldMatrix;
        g.Age = 0f;
        _active.Add(g);
    }

    private void OnDestroy()
    {
        foreach (Ghost g in _active) if (g.Baked != null) Destroy(g.Baked);
        foreach (Ghost g in _pool) if (g.Baked != null) Destroy(g.Baked);
    }
}
