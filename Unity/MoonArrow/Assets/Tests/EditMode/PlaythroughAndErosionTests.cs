using System.Collections.Generic;
using System.Linq;
using MoonArrow.Engine.Combat;
using MoonArrow.Engine.Narrative;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class PlaythroughAndErosionTests
    {
        [Test]
        public void OpeningPlaythroughRecordsErosionWithoutAuthorLeak()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.StartNewGame();

            session.Perform("action.ch000.toFront");
            session.Inspect("hotspot.ch000.stele");
            session.Perform("action.ch000.finish");
            Assert.AreEqual("v1.ch001", session.Save.ChapterId);

            session.Inspect("hotspot.ch001.lightBands");
            session.Perform("action.ch001.wake");
            session.Inspect("hotspot.ch001.bones");
            session.Inspect("hotspot.ch001.hands");
            session.Perform("action.ch001.hide");
            session.Inspect("hotspot.ch001.beast");
            session.Perform("action.ch001.walk");
            session.Inspect("hotspot.ch001.cry");
            session.Perform("action.ch001.approachMirror");
            session.Inspect("hotspot.ch001.mirrors");
            session.Perform("action.ch001.touchMirror");

            CollectionAssert.Contains(session.Save.ErosionState.MetalizedFingers, "右手食指");
            Assert.IsTrue(session.Save.Flags["weapon.form.moonEclipse.fragment"]);

            session.Inspect("hotspot.ch001.finger");
            session.Perform("action.ch001.finish");
            CollectionAssert.Contains(session.Save.CompletedChapterIds, "v1.ch001");
            Assert.AreEqual("v1.ch002", session.Save.ChapterId);

            var journal = string.Concat(session.Snapshot().Journal.Select(j => j.Title + j.Body));
            Assert.IsFalse(journal.Contains("龍蛋"));
            Assert.IsFalse(journal.Contains("發熱"));
            Assert.IsFalse(journal.Contains("天引"));
        }

        [Test]
        public void ReservedCombatDoesNotPretendBattleExists()
        {
            var outcome = new ReservedCombatModule().Resolve(new EncounterRequest
            {
                EncounterId = "enc.sample",
                Mode = EncounterMode.PartyClash,
                Participants = new List<string> { "char.shirada" },
                DutyId = null,
                CombatProfileId = null
            });

            Assert.IsFalse(outcome.Resolved);
            StringAssert.Contains("尚未接入", outcome.Summary);
        }
    }
}
