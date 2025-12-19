using System;
using DG.Tweening;
using UnityEngine;

namespace Coloride
{
    [RequireComponent(typeof(MeshRenderer))]
    public class ColorideChange : MonoBehaviour
    {
        
        public float duration = .2f;
        public Color startColor =  Color.white;
        public MeshRenderer meshRenderer;
        
        private Color _correctColor;

        private void OnValidate()
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

        private void Start()
        {
            _correctColor = meshRenderer.materials[0].GetColor("_Color");
            LerpColor();
        }

        private void LerpColor()
        {
            meshRenderer.materials[0].SetColor("_Color", startColor);
            meshRenderer.materials[0].DOColor(_correctColor, duration).SetDelay(.5f);
        }
    }
}
