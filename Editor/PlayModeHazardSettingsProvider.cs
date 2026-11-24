using UnityEditor;
using UnityEngine;

namespace PlayModeHazard
{
    /// <summary>
    /// Adds the Play Mode Hazard Stripes page to the Preferences window, where the values
    /// of <see cref="PlayModeHazardSettings"/> are edited.
    /// </summary>
    internal static class PlayModeHazardSettingsProvider
    {
        [SettingsProvider]
        private static SettingsProvider Create()
        {
            return new SettingsProvider("Preferences/Play Mode Hazard Stripes", SettingsScope.User)
            {
                guiHandler = _ => DrawGui(),
                keywords = new[] { "play", "mode", "hazard", "stripes", "tint", "opacity", "color", "angle" },
            };
        }

        private static void DrawGui()
        {
            EditorGUILayout.HelpBox(
                "Unity's own Play Mode tint is separate and still applies on top of the stripes. "
                + "To use the stripes alone, set Preferences > Colors > General > Playmode tint to white.",
                MessageType.Info);
            EditorGUILayout.Space();

            EditorGUI.BeginChangeCheck();
            var enabled = EditorGUILayout.Toggle(
                new GUIContent("Enabled", "Cover the Editor's windows with hazard stripes while Play Mode is active."),
                PlayModeHazardSettings.Enabled);
            if (EditorGUI.EndChangeCheck())
                PlayModeHazardSettings.Enabled = enabled;

            using (new EditorGUI.DisabledScope(!enabled))
            {
                EditorGUI.BeginChangeCheck();
                var opacity = EditorGUILayout.Slider(
                    new GUIContent("Opacity", "How strongly the stripes show over the Editor."),
                    PlayModeHazardSettings.Opacity, PlayModeHazardSettings.MinOpacity, PlayModeHazardSettings.MaxOpacity);
                if (EditorGUI.EndChangeCheck())
                    PlayModeHazardSettings.Opacity = opacity;

                EditorGUI.BeginChangeCheck();
                var stripeWidth = EditorGUILayout.IntSlider(
                    new GUIContent("Stripe Width", "Thickness of a single stripe in pixels."),
                    PlayModeHazardSettings.StripeWidth, PlayModeHazardSettings.MinStripeWidth, PlayModeHazardSettings.MaxStripeWidth);
                if (EditorGUI.EndChangeCheck())
                    PlayModeHazardSettings.StripeWidth = stripeWidth;

                EditorGUI.BeginChangeCheck();
                var angle = EditorGUILayout.Slider(
                    new GUIContent("Angle", "Direction of the stripes in degrees, counter-clockwise from horizontal. 90 is vertical."),
                    PlayModeHazardSettings.Angle, PlayModeHazardSettings.MinAngle, PlayModeHazardSettings.MaxAngle);
                if (EditorGUI.EndChangeCheck())
                    PlayModeHazardSettings.Angle = angle;

                EditorGUI.BeginChangeCheck();
                var primaryColor = EditorGUILayout.ColorField(
                    new GUIContent("Primary Color", "Color of the first stripe of each pair."),
                    PlayModeHazardSettings.PrimaryColor, showEyedropper: true, showAlpha: false, hdr: false);
                if (EditorGUI.EndChangeCheck())
                    PlayModeHazardSettings.PrimaryColor = primaryColor;

                EditorGUI.BeginChangeCheck();
                var secondaryColor = EditorGUILayout.ColorField(
                    new GUIContent("Secondary Color", "Color of the second stripe of each pair."),
                    PlayModeHazardSettings.SecondaryColor, showEyedropper: true, showAlpha: false, hdr: false);
                if (EditorGUI.EndChangeCheck())
                    PlayModeHazardSettings.SecondaryColor = secondaryColor;
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Reset to Defaults", GUILayout.Width(140f)))
                PlayModeHazardSettings.ResetToDefaults();
        }
    }
}
