using System.Linq;
using MoonArrow.Runtime;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MoonArrow.Engine.Tests
{
    public sealed class RiftW1WhiteboxTests
    {
        [Test]
        public void LayoutRelativePositionsMatchRegionSpec()
        {
            Assert.Less(RiftW1Layout.Spawn.z, RiftW1Layout.Site1BonePlain.z);
            Assert.Less(RiftW1Layout.Site1BonePlain.z, RiftW1Layout.Site2MirrorWall.z);
            Assert.Less(RiftW1Layout.Site2MirrorWall.x, RiftW1Layout.Site1BonePlain.x);
            Assert.Greater(RiftW1Layout.Site3Village.z, RiftW1Layout.Site2MirrorWall.z);
            Assert.Greater(RiftW1Layout.Site3Village.x, RiftW1Layout.Site2MirrorWall.x);
            Assert.Greater(RiftW1Layout.Site4Watchtower.x, RiftW1Layout.Site3Village.x);
            Assert.Less(RiftW1Layout.Site4Watchtower.z, RiftW1Layout.Site3Village.z);
            Assert.Greater(RiftW1Layout.BrokenMirror.z, RiftW1Layout.Site3Village.z);
            Assert.Greater(RiftW1Layout.UpperArrival.y, RiftW1Layout.BrokenMirror.y + 10f);
            Assert.Greater(RiftW1Layout.Site5Platform.y, RiftW1Layout.UpperArrival.y);
            Assert.Greater(RiftW1Layout.Site6Gate.z, RiftW1Layout.Site5Platform.z);
            Assert.Greater(RiftW1Layout.EastPlaceholder.x, RiftW1Layout.Site4Watchtower.x);
            Assert.AreEqual("無名旅者", RiftW1Layout.PlayerTitle);
        }

        [Test]
        public void BuiltSceneContainsRequiredWhiteboxPiecesAndOmitsSite7()
        {
            var scene = EditorSceneManager.OpenScene(RiftW1Layout.ScenePath, OpenSceneMode.Single);
            Assert.IsTrue(scene.IsValid());

            Assert.NotNull(GameObject.Find("Marker_1"));
            Assert.NotNull(GameObject.Find("Marker_2"));
            Assert.NotNull(GameObject.Find("Marker_3"));
            Assert.NotNull(GameObject.Find("Marker_4"));
            Assert.NotNull(GameObject.Find("Marker_5"));
            Assert.NotNull(GameObject.Find("Marker_6"));
            Assert.NotNull(GameObject.Find("Marker_BrokenMirror"));
            Assert.NotNull(GameObject.Find("LowerLayerBarrier"));
            Assert.NotNull(GameObject.Find("HalfCollapsedPavilion"));
            Assert.NotNull(GameObject.Find("SouthGateLeft"));
            Assert.IsNull(GameObject.Find("Marker_7"));
            Assert.IsFalse(Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Any(t => t.name.Contains("瓦爾贊") || t.name.Contains("Valzan")));

            var east = Object.FindObjectsByType<RiftW1EastPlaceholder>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(1, east.Length);
            Assert.NotNull(east[0].VisualRoot);
            Assert.IsFalse(east[0].VisualRoot.activeSelf);

            Assert.IsFalse(Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Any(t => t.name.Contains("曙光") || t.name.Contains("ShenTing")));

            var labels = Object.FindObjectsByType<RiftW1HudController>(FindObjectsSortMode.None);
            Assert.AreEqual(1, labels.Length);

            var m1 = GameObject.Find("Marker_1").transform.position;
            var m2 = GameObject.Find("Marker_2").transform.position;
            var m3 = GameObject.Find("Marker_3").transform.position;
            var m4 = GameObject.Find("Marker_4").transform.position;
            var m5 = GameObject.Find("Marker_5").transform.position;
            var m6 = GameObject.Find("Marker_6").transform.position;
            Assert.Less(m2.x, m1.x);
            Assert.Greater(m3.x, m2.x);
            Assert.Greater(m4.x, m3.x);
            Assert.Greater(m5.y, m3.y + 10f);
            Assert.Greater(m6.z, m5.z);
        }

        [Test]
        public void PlayerFacingWhiteboxStringsAvoidAuthorLayerWords()
        {
            var forbidden = new[]
            {
                "天音", "天引", "龍蛋", "1998", "已死", "傑西卡即", "祀月曆",
                "輪迴裂隙", "遺失大陸", "遺棄大陸", "回收領域", "機械領域", "結界"
            };
            foreach (var word in forbidden)
            {
                StringAssert.DoesNotContain(word, RiftW1Layout.PlayerTitle);
            }
        }
    }
}
