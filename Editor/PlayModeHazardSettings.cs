using UnityEditor;
using UnityEngine;

namespace PlayModeHazard
{
    /// <summary>
    /// Per-user settings for the Play Mode hazard stripes. Values are stored in the user's
    /// editor preferences, so they apply to every project and persist between sessions.
    /// They are also editable under Preferences &gt; Play Mode Hazard Stripes.
    ///
    /// A change takes effect immediately on windows that are already covered.
    /// </summary>
    public static class PlayModeHazardSettings
    {
        /// <summary>Default value of <see cref="Enabled"/>.</summary>
        public const bool DefaultEnabled = true;

        /// <summary>Default value of <see cref="Opacity"/>.</summary>
        public const float DefaultOpacity = 0.05f;

        /// <summary>Lowest accepted <see cref="Opacity"/>: fully transparent.</summary>
        public const float MinOpacity = 0f;

        /// <summary>Highest accepted <see cref="Opacity"/>.</summary>
        public const float MaxOpacity = 0.5f;

        /// <summary>Default value of <see cref="StripeWidth"/>.</summary>
        public const int DefaultStripeWidth = 23;

        /// <summary>Lowest accepted <see cref="StripeWidth"/>.</summary>
        public const int MinStripeWidth = 4;

        /// <summary>Highest accepted <see cref="StripeWidth"/>.</summary>
        public const int MaxStripeWidth = 128;

        /// <summary>Default value of <see cref="Angle"/>: stripes falling from left to right.</summary>
        public const float DefaultAngle = 135f;

        /// <summary>Lowest accepted <see cref="Angle"/>: horizontal stripes.</summary>
        public const float MinAngle = 0f;

        /// <summary>Highest accepted <see cref="Angle"/>: horizontal stripes.</summary>
        public const float MaxAngle = 180f;

        /// <summary>Default value of <see cref="PrimaryColor"/>: hazard yellow.</summary>
        public static readonly Color DefaultPrimaryColor = new Color(1f, 0.8f, 0f, 1f);

        /// <summary>Default value of <see cref="SecondaryColor"/>: black.</summary>
        public static readonly Color DefaultSecondaryColor = new Color(0f, 0f, 0f, 1f);

        private const string EnabledKey = "PlayModeHazard.Enabled";
        private const string OpacityKey = "PlayModeHazard.Opacity";
        private const string StripeWidthKey = "PlayModeHazard.StripeWidth";
        private const string AngleKey = "PlayModeHazard.Angle";
        private const string PrimaryColorKey ="PlayModeHazard.PrimaryColor";
        private const string SecondaryColorKey = "PlayModeHazard.SecondaryColor";

        /// <summary>
        /// Whether the hazard cover is used at all. Setting it to <c>false</c> removes the cover
        /// from every window, and <see cref="PlayModeHazardStripes.Show"/> then does nothing.
        /// Setting it to <c>true</c> covers the windows straight away only when Play Mode is active.
        /// </summary>
        public static bool Enabled
        {
            get => EditorPrefs.GetBool(EnabledKey, DefaultEnabled);
            set
            {
                EditorPrefs.SetBool(EnabledKey, value);
                PlayModeHazardStripes.OnSettingsChanged();
            }
        }

        /// <summary>
        /// Opacity of the stripes, from <see cref="MinOpacity"/> to <see cref="MaxOpacity"/>.
        /// Values outside that range are clamped to it.
        /// </summary>
        public static float Opacity
        {
            get => Mathf.Clamp(EditorPrefs.GetFloat(OpacityKey, DefaultOpacity), MinOpacity, MaxOpacity);
            set
            {
                EditorPrefs.SetFloat(OpacityKey, Mathf.Clamp(value, MinOpacity, MaxOpacity));
                PlayModeHazardStripes.OnSettingsChanged();
            }
        }

        /// <summary>
        /// Thickness of a single stripe in pixels, measured across the stripe, from
        /// <see cref="MinStripeWidth"/> to <see cref="MaxStripeWidth"/>.
        /// Values outside that range are clamped to it.
        /// </summary>
        public static int StripeWidth
        {
            get => Mathf.Clamp(EditorPrefs.GetInt(StripeWidthKey, DefaultStripeWidth), MinStripeWidth, MaxStripeWidth);
            set
            {
                EditorPrefs.SetInt(StripeWidthKey, Mathf.Clamp(value, MinStripeWidth, MaxStripeWidth));
                PlayModeHazardStripes.OnSettingsChanged();
            }
        }

        /// <summary>
        /// Direction the stripes run in, in degrees counter-clockwise from horizontal, from
        /// <see cref="MinAngle"/> to <see cref="MaxAngle"/>: 0 and 180 are horizontal, 90 is
        /// vertical, 45 rises from left to right and 135 falls from left to right.
        /// Values outside that range are clamped to it.
        /// </summary>
        public static float Angle
        {
            get => Mathf.Clamp(EditorPrefs.GetFloat(AngleKey, DefaultAngle), MinAngle, MaxAngle);
            set
            {
                EditorPrefs.SetFloat(AngleKey, Mathf.Clamp(value, MinAngle, MaxAngle));
                PlayModeHazardStripes.OnSettingsChanged();
            }
        }

        /// <summary>
        /// Color of the first stripe of each pair. Its alpha is ignored and always reads as 1:
        /// <see cref="Opacity"/> alone controls how strongly the stripes show.
        /// </summary>
        public static Color PrimaryColor
        {
            get => GetColor(PrimaryColorKey, DefaultPrimaryColor);
            set => SetColor(PrimaryColorKey, value);
        }

        /// <summary>
        /// Color of the second stripe of each pair. Its alpha is ignored and always reads as 1:
        /// <see cref="Opacity"/> alone controls how strongly the stripes show.
        /// </summary>
        public static Color SecondaryColor
        {
            get => GetColor(SecondaryColorKey, DefaultSecondaryColor);
            set => SetColor(SecondaryColorKey, value);
        }

        /// <summary>
        /// Restores every setting to its default value.
        /// </summary>
        public static void ResetToDefaults()
        {
            EditorPrefs.DeleteKey(EnabledKey);
            EditorPrefs.DeleteKey(OpacityKey);
            EditorPrefs.DeleteKey(StripeWidthKey);
            EditorPrefs.DeleteKey(AngleKey);
            foreach (var colorKey in new[] { PrimaryColorKey, SecondaryColorKey })
            {
                EditorPrefs.DeleteKey(colorKey + ".r");
                EditorPrefs.DeleteKey(colorKey + ".g");
                EditorPrefs.DeleteKey(colorKey + ".b");
            }

            PlayModeHazardStripes.OnSettingsChanged();
        }

        private static Color GetColor(string key, Color defaultColor)
        {
            return new Color(
                EditorPrefs.GetFloat(key + ".r", defaultColor.r),
                EditorPrefs.GetFloat(key + ".g", defaultColor.g),
                EditorPrefs.GetFloat(key + ".b", defaultColor.b),
                1f);
        }

        private static void SetColor(string key, Color color)
        {
            EditorPrefs.SetFloat(key + ".r", color.r);
            EditorPrefs.SetFloat(key + ".g", color.g);
            EditorPrefs.SetFloat(key + ".b", color.b);
            PlayModeHazardStripes.OnSettingsChanged();
        }
    }
}
