using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
    public class LineRendererHelper : MonoBehaviour
    {
        public LineRenderer lineRenderer;
        public List<Transform> positions;

        void Start()
        {
            lineRenderer.positionCount = positions.Count;
        }

        void Update()
        {
            for (int i = 0; i < positions.Count; i++)
            {
                lineRenderer.SetPosition(i, positions[i].position);
            }
        }
    }
}
