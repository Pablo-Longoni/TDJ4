using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FigureHighlight : MonoBehaviour
{
    [Header("Outline Settings")]
    [SerializeField] private string _outlineProperty = "_OutlineScale";
    [SerializeField] private string _outlineColorProperty = "_OutlineColor";

    [SerializeField] private Color _outlineColor = Color.white;
    [SerializeField] private float _outlineOnValue = 1.03f;
    [SerializeField] private float _outlineOffValue = 0f;

    [Header("Blink Settings")]
    [SerializeField] private Color _blinkColor = Color.white;
    [SerializeField, Range(0f, 1f)]
    private float _blinkIntensity = 0.3f;
    [SerializeField] private float _blinkSpeed = 2f;

    [Header("Pivot Point")]
    [SerializeField] private GameObject _pivotPoint;

    [Header("Highlight Filter")]
    [SerializeField] private LayerMask _ignoreHighlight;

    private Material[][] _materials;
    private Color[][] _originalColors;
    private Coroutine _blinkCoroutine;
    [SerializeField] private MeshRenderer[] renderers; 
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    [SerializeField] private bool _shouldHighlight = true;
    private void Awake()
    {
        MeshRenderer[] allRenderers = GetComponentsInChildren<MeshRenderer>(true);

        List<MeshRenderer> filteredRenderers = new List<MeshRenderer>();

        foreach (MeshRenderer renderer in allRenderers)
        {
            if (((1 << renderer.gameObject.layer) & _ignoreHighlight.value) != 0)
            {
                continue;
            }

            filteredRenderers.Add(renderer);
        }

        renderers = filteredRenderers.ToArray();

        _materials = new Material[renderers.Length][];
        _originalColors = new Color[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            _materials[i] = renderers[i].materials;
            _originalColors[i] = new Color[_materials[i].Length];

            for (int j = 0; j < _materials[i].Length; j++)
            {
                Material mat = _materials[i][j];

                if (mat.HasProperty(BaseColor))
                {
                    _originalColors[i][j] = mat.GetColor(BaseColor);
                }
            }
        }

        SetHighlight(false);
    }

    public void SetHighlight(bool enabled)
    {

        if (!_shouldHighlight)
        {
            return;
        }

       // SetOutline(enabled);

        if (_pivotPoint != null)
            _pivotPoint.SetActive(enabled);

        if (enabled)
        {
            if (_blinkCoroutine == null)
                _blinkCoroutine = StartCoroutine(Blink());
        }
        else
        {
            if (_blinkCoroutine != null)
            {
                StopCoroutine(_blinkCoroutine);
                _blinkCoroutine = null;
            }

            RestoreColors();
        }
    }


    private void SetOutline(bool enabled)
    {
        float value = enabled
            ? _outlineOnValue
            : _outlineOffValue;

        foreach (Material[] materials in _materials)
        {
            foreach (Material mat in materials)
            {
                if (mat.HasProperty(_outlineProperty))
                {
                    mat.SetFloat(_outlineProperty, value);
                }

                if (mat.HasProperty(_outlineColorProperty))
                {
                    mat.SetColor(_outlineColorProperty, _outlineColor);
                }
            }
        }
    }
    private IEnumerator Blink()
    {
        float timer = 0f;

        while (true)
        {
            timer += Time.deltaTime * _blinkSpeed;

            float t = (1f - Mathf.Cos(timer)) * 0.5f;

            for (int i = 0; i < _materials.Length; i++)
            {
                for (int j = 0; j < _materials[i].Length; j++)
                {
                    Material mat = _materials[i][j];

                    if (!mat.HasProperty(BaseColor))
                        continue;

                    Color original = _originalColors[i][j];

                    Color current = Color.Lerp(original, _blinkColor, t * _blinkIntensity);

                    current.a = original.a;

                    mat.SetColor(BaseColor, current);
                }
            }

            yield return null;
        }
    }

    private void RestoreColors()
    {
        for (int i = 0; i < _materials.Length; i++)
        {
            for (int j = 0; j < _materials[i].Length; j++)
            {
                Material mat = _materials[i][j];

                if (mat.HasProperty(BaseColor))
                {
                    mat.SetColor(BaseColor, _originalColors[i][j]);
                }
            }
        }
    }

    private void OnDisable()
    {
        if (_materials != null)
            SetHighlight(false);
    }
}