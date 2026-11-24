using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayModeHazard
{
    /// <summary>
    /// Covers the Editor's windows with translucent yellow and black hazard stripes
    /// while Play Mode is active, so it is obvious at a glance that Play Mode is engaged.
    ///
    /// The cover appears automatically when Play Mode is entered and disappears when it
    /// is exited, including for windows opened during the session. It never intercepts
    /// mouse or keyboard input. Windows that show a rendered viewport (Scene and Game
    /// views) are left clear. <see cref="PlayModeHazardSettings"/> turns the cover off
    /// and controls how it looks.
    /// </summary>
    [InitializeOnLoad]
    public static class PlayModeHazardStripes
    {
        /// <summary>
        /// Name of the cover element added to a covered window's <see cref="EditorWindow.rootVisualElement"/>.
        /// </summary>
        public const string CoverName = "playmode-hazard";

        private const double RefreshIntervalSeconds = 0.5;

        // PlayModeView (base of GameView and the Simulator) is internal to UnityEditor.
        private static readonly Type PlayModeViewType = typeof(EditorWindow).Assembly.GetType("UnityEditor.PlayModeView");

        private const int MaxTextureSize = 1024;

        // Stripes closer to an axis than this (about half a degree) are drawn exactly along it,
        // which keeps the repeating tile from growing without bound.
        private const float AxisSnap = 0.01f;

        private static Texture2D _stripes;
        // Size in pixels at which _stripes repeats on screen.
        private static Vector2 _tileSize;
        private static double _nextRefreshTime;

        static PlayModeHazardStripes()
        {
            if (Application.isBatchMode)
                return;

            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.update += OnEditorUpdate;
            AssemblyReloadEvents.beforeAssemblyReload += DestroyStripes;
        }

        /// <summary>
        /// Adds the hazard cover to every open eligible window that does not have one.
        /// Calling it again leaves already covered windows with a single cover.
        /// Does nothing while <see cref="PlayModeHazardSettings.Enabled"/> is <c>false</c>.
        /// </summary>
        public static void Show()
        {
            if (PlayModeHazardSettings.Enabled)
                Refresh(addMissing: true);
        }

        /// <summary>
        /// Removes the hazard cover from every open window. Does nothing when no window is covered.
        /// </summary>
        public static void Hide()
        {
            foreach (var window in Resources.FindObjectsOfTypeAll<EditorWindow>())
                window.rootVisualElement?.Q<VisualElement>(CoverName)?.RemoveFromHierarchy();
        }

        /// <summary>
        /// Reports whether a window currently has the hazard cover.
        /// </summary>
        /// <param name="window">The window to inspect.</param>
        /// <returns><c>true</c> when the window has the cover.</returns>
        public static bool IsCovered(EditorWindow window)
        {
            return window.rootVisualElement?.Q<VisualElement>(CoverName) != null;
        }

        /// <summary>
        /// Reports whether windows of a type receive the hazard cover.
        /// </summary>
        /// <param name="windowType">An <see cref="EditorWindow"/> type.</param>
        /// <returns>
        /// <c>false</c> for Scene views and Game views (and other Play Mode views), whose
        /// rendered image stays clear; <c>true</c> for every other window type.
        /// </returns>
        public static bool IsEligible(Type windowType)
        {
            if (typeof(SceneView).IsAssignableFrom(windowType))
                return false;

            return PlayModeViewType == null || !PlayModeViewType.IsAssignableFrom(windowType);
        }

        /// <summary>
        /// Applies the current <see cref="PlayModeHazardSettings"/> to the open windows.
        /// </summary>
        internal static void OnSettingsChanged()
        {
            DestroyStripes();

            if (!PlayModeHazardSettings.Enabled)
            {
                Hide();
                return;
            }

            Refresh(addMissing: EditorApplication.isPlaying);
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            switch (state)
            {
                case PlayModeStateChange.EnteredPlayMode:
                    Show();
                    break;
                case PlayModeStateChange.EnteredEditMode:
                    Hide();
                    break;
            }
        }

        // Covers windows opened during Play Mode and keeps the stripes aligned as windows move.
        private static void OnEditorUpdate()
        {
            if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < _nextRefreshTime)
                return;

            _nextRefreshTime = EditorApplication.timeSinceStartup + RefreshIntervalSeconds;
            Show();
        }

        private static void Refresh(bool addMissing)
        {
            var stripes = GetStripes();

            foreach (var window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (!IsEligible(window.GetType()))
                    continue;

                var root = window.rootVisualElement;
                if (root == null)
                    continue;

                var cover = root.Q<VisualElement>(CoverName);
                if (cover == null)
                {
                    if (!addMissing)
                        continue;

                    cover = CreateCover();
                    root.Add(cover);
                }

                cover.style.backgroundImage = stripes;
                cover.style.backgroundSize = new BackgroundSize(_tileSize.x, _tileSize.y);

                // Each window draws its own copy of the pattern. Offsetting it by the window's
                // screen position makes the stripes line up from one window to the next.
                var position = window.position;
                cover.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left, -Mathf.Repeat(position.x, _tileSize.x));
                cover.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, -Mathf.Repeat(position.y, _tileSize.y));
            }
        }

        private static VisualElement CreateCover()
        {
            var cover = new VisualElement { name = CoverName, pickingMode = PickingMode.Ignore };
            cover.style.position = Position.Absolute;
            cover.style.left = 0;
            cover.style.right = 0;
            cover.style.top = 0;
            cover.style.bottom = 0;
            cover.style.backgroundRepeat = new BackgroundRepeat(Repeat.Repeat, Repeat.Repeat);
            return cover;
        }

        // One repeating tile of the stripe pattern. Also sets _tileSize.
        private static Texture2D GetStripes()
        {
            if (_stripes != null)
                return _stripes;

            // Thickness of one stripe pair, measured across the stripes.
            var period = PlayModeHazardSettings.StripeWidth * 2f;

            // Unit vector across the stripes, in screen coordinates (y pointing down).
            var radians = PlayModeHazardSettings.Angle * Mathf.Deg2Rad;
            var normal = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
            if (Mathf.Abs(normal.x) < AxisSnap)
                normal = new Vector2(0f, Mathf.Sign(normal.y));
            else if (Mathf.Abs(normal.y) < AxisSnap)
                normal = new Vector2(Mathf.Sign(normal.x), 0f);

            // Slanted stripes repeat every period / |normal| pixels along each axis, so a
            // rectangle of that size tiles seamlessly. Along an axis the stripes run parallel
            // to, the pattern is constant and any size works.
            _tileSize = new Vector2(
                normal.x == 0f ? period : period / Mathf.Abs(normal.x),
                normal.y == 0f ? period : period / Mathf.Abs(normal.y));

            var width = Mathf.Clamp(Mathf.CeilToInt(_tileSize.x), 1, MaxTextureSize);
            var height = Mathf.Clamp(Mathf.CeilToInt(_tileSize.y), 1, MaxTextureSize);
            _stripes = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
            };

            var opacity = PlayModeHazardSettings.Opacity;
            Color32 primary = WithAlpha(PlayModeHazardSettings.PrimaryColor, opacity);
            Color32 secondary = WithAlpha(PlayModeHazardSettings.SecondaryColor, opacity);
            var pixels = new Color32[width * height];
            for (var row = 0; row < height; row++)
            {
                // Texture rows run bottom to top; screen y runs top to bottom.
                var y = (1f - (row + 0.5f) / height) * _tileSize.y;
                for (var column = 0; column < width; column++)
                {
                    var x = (column + 0.5f) / width * _tileSize.x;
                    var phase = Mathf.Repeat((x * normal.x + y * normal.y) / period, 1f);
                    pixels[row * width + column] = phase < 0.5f ? primary : secondary;
                }
            }

            _stripes.SetPixels32(pixels);
            _stripes.Apply();
            return _stripes;
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        // The texture is not saved with the Editor, so it would otherwise leak on every script
        // reload and every change of appearance.
        private static void DestroyStripes()
        {
            if (_stripes != null)
                UnityEngine.Object.DestroyImmediate(_stripes);
        }
    }
}
