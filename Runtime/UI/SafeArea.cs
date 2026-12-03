using UnityEngine;
using Screen = UnityEngine.Device.Screen;

namespace Commons
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        public Rect Bounds { get; private set; } = new Rect(0f, 0f, 1f, 1f);

        [SerializeField] private bool followDeviceRotation;
        [SerializeField] private RectEdge conform = RectEdge.All;

        private Canvas _canvas;
        private RectTransform _rect;
        private RectEdge _lastScreenEdges;
        private Rect _lastSafeArea;
        private int _lastWidth;
        private int _lastHeight;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            TryGetComponent(out _canvas);
        }

        private void OnEnable() 
            => Apply(GetScreenEdges());

        private void Update()
        {
            var edges = GetScreenEdges();
            if (edges != _lastScreenEdges || Screen.safeArea != _lastSafeArea || Screen.width != _lastWidth || Screen.height != _lastHeight)
                Apply(edges);
        }

        private RectEdge GetScreenEdges()
            => followDeviceRotation ? RotateFromPortrait(conform, Screen.orientation) : conform;

        private static RectEdge RotateFromPortrait(RectEdge edges, ScreenOrientation orientation)
        {
            if (edges == RectEdge.All || edges == RectEdge.None)
                return edges;

            return orientation switch
            {
                ScreenOrientation.LandscapeLeft => MapEdges(edges, RectEdge.Left, RectEdge.Top, RectEdge.Right, RectEdge.Bottom),
                ScreenOrientation.LandscapeRight => MapEdges(edges, RectEdge.Right, RectEdge.Bottom, RectEdge.Left, RectEdge.Top),
                ScreenOrientation.PortraitUpsideDown => MapEdges(edges, RectEdge.Bottom, RectEdge.Left, RectEdge.Top, RectEdge.Right),
                _ => edges
            };
        }

        private static RectEdge MapEdges(RectEdge edges, RectEdge top, RectEdge right, RectEdge bottom, RectEdge left)
        {
            var result = RectEdge.None;
            if ((edges & RectEdge.Top) != 0) result |= top;
            if ((edges & RectEdge.Right) != 0) result |= right;
            if ((edges & RectEdge.Bottom) != 0) result |= bottom;
            if ((edges & RectEdge.Left) != 0) result |= left;
            return result;
        }

        private void Apply(RectEdge edges)
        {
            _lastScreenEdges = edges;
            _lastSafeArea = Screen.safeArea;
            _lastWidth = Screen.width;
            _lastHeight = Screen.height;

            if (_lastWidth <= 0 || _lastHeight <= 0)
                return;

            var min = _lastSafeArea.min;
            var max = _lastSafeArea.max;

            min.x /= _lastWidth;
            min.y /= _lastHeight;
            max.x /= _lastWidth;
            max.y /= _lastHeight;

            if ((edges & RectEdge.Left) == 0) min.x = 0f;
            if ((edges & RectEdge.Bottom) == 0) min.y = 0f;
            if ((edges & RectEdge.Right) == 0) max.x = 1f;
            if ((edges & RectEdge.Top) == 0) max.y = 1f;

            Bounds = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            if (_canvas && _canvas.isRootCanvas && _canvas.renderMode != RenderMode.WorldSpace)
                return;

            _rect.anchorMin = min;
            _rect.anchorMax = max;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }

#if UNITY_EDITOR
        public static string NameOfFollowDeviceRotation()
            => nameof(followDeviceRotation);

        public static string NameOfConform()
            => nameof(conform);
#endif
    }
}
