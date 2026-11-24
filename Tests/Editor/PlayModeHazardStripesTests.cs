using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PlayModeHazard.Tests
{
    public class PlayModeHazardStripesTests
    {
        private class OrdinaryWindow : EditorWindow
        {
        }

        private OrdinaryWindow _window;
        private bool _savedEnabled;

        [SetUp]
        public void SetUp()
        {
            // The setting is the user's own preference: put it back afterwards.
            _savedEnabled = PlayModeHazardSettings.Enabled;
            PlayModeHazardSettings.Enabled = true;
            _window = ScriptableObject.CreateInstance<OrdinaryWindow>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_window);
            // EditMode tests run outside Play Mode, where no window is covered.
            PlayModeHazardStripes.Hide();
            PlayModeHazardSettings.Enabled = _savedEnabled;
        }

        private int CoverCount()
        {
            return _window.rootVisualElement.Query<VisualElement>(PlayModeHazardStripes.CoverName).ToList().Count;
        }

        [Test]
        public void Show_CoversAnOrdinaryWindow()
        {
            PlayModeHazardStripes.Show();

            Assert.IsTrue(PlayModeHazardStripes.IsCovered(_window));
            Assert.AreEqual(1, CoverCount());
        }

        [Test]
        public void Show_CalledTwice_LeavesASingleCover()
        {
            PlayModeHazardStripes.Show();
            PlayModeHazardStripes.Show();

            Assert.AreEqual(1, CoverCount());
        }

        [Test]
        public void Hide_RemovesTheCover()
        {
            PlayModeHazardStripes.Show();

            PlayModeHazardStripes.Hide();

            Assert.IsFalse(PlayModeHazardStripes.IsCovered(_window));
            Assert.AreEqual(0, CoverCount());
        }

        [Test]
        public void Hide_WithNothingCovered_DoesNothing()
        {
            Assert.DoesNotThrow(PlayModeHazardStripes.Hide);
            Assert.IsFalse(PlayModeHazardStripes.IsCovered(_window));
        }

        [Test]
        public void Cover_DoesNotInterceptInput()
        {
            PlayModeHazardStripes.Show();

            var cover = _window.rootVisualElement.Q<VisualElement>(PlayModeHazardStripes.CoverName);
            var covering = cover.Query<VisualElement>().ToList().Append(cover);
            Assert.IsTrue(covering.All(element => element.pickingMode == PickingMode.Ignore));
        }

        [Test]
        public void IsEligible_OrdinaryWindow_IsTrue()
        {
            Assert.IsTrue(PlayModeHazardStripes.IsEligible(typeof(OrdinaryWindow)));
        }

        [Test]
        public void IsEligible_SceneView_IsFalse()
        {
            Assert.IsFalse(PlayModeHazardStripes.IsEligible(typeof(SceneView)));
        }

        [Test]
        public void IsEligible_GameView_IsFalse()
        {
            var gameViewType = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            Assert.IsNotNull(gameViewType);

            Assert.IsFalse(PlayModeHazardStripes.IsEligible(gameViewType));
        }
    }
}
