using UnityEngine;

namespace ExtensionRange
{
    // The reach of one station: a sphere, plus the slice of that sphere at the height being built at.
    internal sealed class RangeMarker
    {
        private const int Segments = 72;
        private const float RingWidth = 0.08f;
        private const float SphereWidth = 0.03f;

        private static readonly Vector3[] Points = new Vector3[Segments];

        private readonly GameObject _root;
        private readonly LineRenderer _ring;
        private readonly LineRenderer[] _sphere = new LineRenderer[3];

        public RangeMarker(Transform parent, Material material)
        {
            _root = new GameObject("ExtensionRangeMarker");
            _root.transform.SetParent(parent, false);
            _ring = NewLine(material, RingWidth);
            for (int i = 0; i < _sphere.Length; i++)
            {
                _sphere[i] = NewLine(material, SphereWidth);
            }
        }

        public void Show(Vector3 center, float reach, float? buildHeight, bool showSphere, Color color, float widthScale)
        {
            _root.SetActive(true);
            _ring.startWidth = _ring.endWidth = RingWidth * widthScale;

            // The slice is empty when the build height is above or below the whole sphere.
            float dy = buildHeight.HasValue ? buildHeight.Value - center.y : reach;
            bool sliceExists = Mathf.Abs(dy) < reach;
            _ring.enabled = sliceExists;
            if (sliceExists)
            {
                float radius = Mathf.Sqrt(reach * reach - dy * dy);
                Circle(_ring, center + Vector3.up * dy, Vector3.right, Vector3.forward, radius, color);
            }

            Color faint = new Color(color.r, color.g, color.b, color.a * 0.45f);
            foreach (LineRenderer line in _sphere)
            {
                line.enabled = showSphere;
            }
            if (showSphere)
            {
                Circle(_sphere[0], center, Vector3.right, Vector3.forward, reach, faint);
                Circle(_sphere[1], center, Vector3.right, Vector3.up, reach, faint);
                Circle(_sphere[2], center, Vector3.forward, Vector3.up, reach, faint);
            }
        }

        public void Hide()
        {
            _root.SetActive(false);
        }

        public void Destroy()
        {
            Object.Destroy(_root);
        }

        private LineRenderer NewLine(Material material, float width)
        {
            var go = new GameObject("Line");
            go.transform.SetParent(_root.transform, false);
            var line = go.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.loop = true;
            line.positionCount = Segments;
            line.startWidth = line.endWidth = width;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            return line;
        }

        private static void Circle(LineRenderer line, Vector3 center, Vector3 axisA, Vector3 axisB, float radius, Color color)
        {
            for (int i = 0; i < Segments; i++)
            {
                float angle = i * 2f * Mathf.PI / Segments;
                Points[i] = center + (axisA * Mathf.Cos(angle) + axisB * Mathf.Sin(angle)) * radius;
            }
            line.SetPositions(Points);
            line.startColor = line.endColor = color;
        }
    }
}
