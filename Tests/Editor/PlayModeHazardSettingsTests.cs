using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayModeHazard.Tests
{
    public class PlayModeHazardSettingsTests
    {
        private class OrdinaryWindow : EditorWindow
        {
        }

        private const float Tolerance = 0.0001f;

        private OrdinaryWindow _window;
        private bool _savedEnabled;
        private float _savedOpacity;
        private int _savedStripeWidth;
        private float _savedAngle;
        private Color _savedPrimaryColor;
        private Color _savedSecondaryColor;

        [SetUp]
        public void SetUp()
        {
            // The settings are the user's own preferences: put them back afterwards.
            _savedEnabled = PlayModeHazardSettings.Enabled;
            _savedOpacity = PlayModeHazardSettings.Opacity;
            _savedStripeWidth = PlayModeHazardSettings.StripeWidth;
            _savedAngle = PlayModeHazardSettings.Angle;
            _savedPrimaryColor = PlayModeHazardSettings.PrimaryColor;
            _savedSecondaryColor = PlayModeHazardSettings.SecondaryColor;

            PlayModeHazardSettings.ResetToDefaults();
            _window = ScriptableObject.CreateInstance<OrdinaryWindow>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_window);
            PlayModeHazardStripes.Hide();

            PlayModeHazardSettings.Enabled = _savedEnabled;
            PlayModeHazardSettings.Opacity = _savedOpacity;
            PlayModeHazardSettings.StripeWidth = _savedStripeWidth;
            PlayModeHazardSettings.Angle = _savedAngle;
            PlayModeHazardSettings.PrimaryColor = _savedPrimaryColor;
            PlayModeHazardSettings.SecondaryColor = _savedSecondaryColor;
        }

        private int CoverCount()
        {
            return _window.rootVisualElement.Query<VisualElement>(PlayModeHazardStripes.CoverName).ToList().Count;
        }

        private static void AssertColor(Color expected, Color actual)
        {
            Assert.AreEqual(expected.r, actual.r, Tolerance);
            Assert.AreEqual(expected.g, actual.g, Tolerance);
            Assert.AreEqual(expected.b, actual.b, Tolerance);
            Assert.AreEqual(expected.a, actual.a, Tolerance);
        }

        [Test]
        public void ResetToDefaults_RestoresTheColors()
        {
            PlayModeHazardSettings.PrimaryColor = Color.red;
            PlayModeHazardSettings.SecondaryColor = Color.white;

            PlayModeHazardSettings.ResetToDefaults();

            AssertColor(new Color(1f, 0.8f, 0f, 1f), PlayModeHazardSettings.PrimaryColor);
            AssertColor(new Color(0f, 0f, 0f, 1f), PlayModeHazardSettings.SecondaryColor);
        }

        [Test]
        public void PrimaryColor_IsKept()
        {
            PlayModeHazardSettings.PrimaryColor = new Color(0.1f, 0.2f, 0.3f, 1f);

            AssertColor(new Color(0.1f, 0.2f, 0.3f, 1f), PlayModeHazardSettings.PrimaryColor);
        }

        [Test]
        public void SecondaryColor_IsKept()
        {
            PlayModeHazardSettings.SecondaryColor = new Color(0.4f, 0.5f, 0.6f, 1f);

            AssertColor(new Color(0.4f, 0.5f, 0.6f, 1f), PlayModeHazardSettings.SecondaryColor);
        }

        [Test]
        public void Colors_AreIndependent()
        {
            PlayModeHazardSettings.PrimaryColor = Color.red;
            PlayModeHazardSettings.SecondaryColor = Color.blue;

            AssertColor(Color.red, PlayModeHazardSettings.PrimaryColor);
            AssertColor(Color.blue, PlayModeHazardSettings.SecondaryColor);
        }

        [Test]
        public void Colors_IgnoreAlpha()
        {
            PlayModeHazardSettings.PrimaryColor = new Color(0.1f, 0.2f, 0.3f, 0.4f);
            PlayModeHazardSettings.SecondaryColor = new Color(0.4f, 0.5f, 0.6f, 0f);

            AssertColor(new Color(0.1f, 0.2f, 0.3f, 1f), PlayModeHazardSettings.PrimaryColor);
            AssertColor(new Color(0.4f, 0.5f, 0.6f, 1f), PlayModeHazardSettings.SecondaryColor);
        }

        [Test]
        public void ResetToDefaults_RestoresEverySetting()
        {
            PlayModeHazardSettings.Enabled = false;
            PlayModeHazardSettings.Opacity = 0.3f;
            PlayModeHazardSettings.StripeWidth = 100;
            PlayModeHazardSettings.Angle = 10f;

            PlayModeHazardSettings.ResetToDefaults();

            Assert.IsTrue(PlayModeHazardSettings.Enabled);
            Assert.AreEqual(0.05f, PlayModeHazardSettings.Opacity, Tolerance);
            Assert.AreEqual(23, PlayModeHazardSettings.StripeWidth);
            Assert.AreEqual(135f, PlayModeHazardSettings.Angle, Tolerance);
        }

        [Test]
        public void Angle_InRange_IsKept()
        {
            PlayModeHazardSettings.Angle = 60f;

            Assert.AreEqual(60f, PlayModeHazardSettings.Angle, Tolerance);
        }

        [Test]
        public void Angle_OutOfRange_IsClamped()
        {
            PlayModeHazardSettings.Angle = -10f;
            Assert.AreEqual(PlayModeHazardSettings.MinAngle, PlayModeHazardSettings.Angle, Tolerance);

            PlayModeHazardSettings.Angle = 500f;
            Assert.AreEqual(PlayModeHazardSettings.MaxAngle, PlayModeHazardSettings.Angle, Tolerance);
        }

        [TestCase(0f)]
        [TestCase(1f)]
        [TestCase(45f)]
        [TestCase(90f)]
        [TestCase(179f)]
        [TestCase(180f)]
        public void Show_AtAnyAngle_CoversAnOrdinaryWindow(float angle)
        {
            PlayModeHazardSettings.Angle = angle;

            PlayModeHazardStripes.Show();

            Assert.AreEqual(1, CoverCount());
        }

        [Test]
        public void Opacity_InRange_IsKept()
        {
            PlayModeHazardSettings.Opacity = 0.2f;

            Assert.AreEqual(0.2f, PlayModeHazardSettings.Opacity, Tolerance);
        }

        [Test]
        public void Opacity_OutOfRange_IsClamped()
        {
            PlayModeHazardSettings.Opacity = -1f;
            Assert.AreEqual(PlayModeHazardSettings.MinOpacity, PlayModeHazardSettings.Opacity, Tolerance);

            PlayModeHazardSettings.Opacity = 5f;
            Assert.AreEqual(PlayModeHazardSettings.MaxOpacity, PlayModeHazardSettings.Opacity, Tolerance);
        }

        [Test]
        public void StripeWidth_InRange_IsKept()
        {
            PlayModeHazardSettings.StripeWidth = 48;

            Assert.AreEqual(48, PlayModeHazardSettings.StripeWidth);
        }

        [Test]
        public void StripeWidth_OutOfRange_IsClamped()
        {
            PlayModeHazardSettings.StripeWidth = 0;
            Assert.AreEqual(PlayModeHazardSettings.MinStripeWidth, PlayModeHazardSettings.StripeWidth);

            PlayModeHazardSettings.StripeWidth = 100000;
            Assert.AreEqual(PlayModeHazardSettings.MaxStripeWidth, PlayModeHazardSettings.StripeWidth);
        }

        [Test]
        public void Show_WhenDisabled_CoversNothing()
        {
            PlayModeHazardSettings.Enabled = false;

            PlayModeHazardStripes.Show();

            Assert.IsFalse(PlayModeHazardStripes.IsCovered(_window));
        }

        [Test]
        public void Disabling_RemovesTheCover()
        {
            PlayModeHazardStripes.Show();

            PlayModeHazardSettings.Enabled = false;

            Assert.IsFalse(PlayModeHazardStripes.IsCovered(_window));
        }

        [Test]
        public void Enabling_OutsidePlayMode_CoversNothing()
        {
            PlayModeHazardSettings.Enabled = false;

            PlayModeHazardSettings.Enabled = true;

            Assert.IsFalse(PlayModeHazardStripes.IsCovered(_window));
        }

        [Test]
        public void ChangingAppearance_KeepsASingleCover()
        {
            PlayModeHazardStripes.Show();

            PlayModeHazardSettings.Opacity = 0.2f;
            PlayModeHazardSettings.StripeWidth = 48;
            PlayModeHazardSettings.Angle = 60f;
            PlayModeHazardSettings.PrimaryColor = Color.red;
            PlayModeHazardSettings.SecondaryColor = Color.white;

            Assert.AreEqual(1, CoverCount());
        }
    }
}
