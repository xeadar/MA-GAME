using System.Collections.Generic;
using System.Linq;
using MoonArrow.Engine.Knowledge;
using MoonArrow.Engine.Models;
using MoonArrow.Engine.Narrative;
using NUnit.Framework;

namespace MoonArrow.Engine.Tests
{
    public sealed class KnowledgeBoundaryTests
    {
        [Test]
        public void AuthorFactsNeverEnterCodexOrJournal()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.StartNewGame();
            var visible = session.VisibleCodexFacts();
            Assert.IsFalse(visible.Any(f => f.Layer == KnowledgeLayer.Author));
            Assert.IsFalse(visible.Any(f => f.Text.Contains("輪迴裂隙本身")));
            Assert.IsFalse(visible.Any(f => f.Text.Contains("露露納德已死")));
            Assert.IsFalse(visible.Any(f => f.Text.Contains("天音")));

            var journalText = string.Concat(session.Snapshot().Journal.Select(j => j.Body));
            Assert.IsFalse(journalText.Contains("輪迴裂隙本身"));
            Assert.IsFalse(journalText.Contains("已死"));
        }

        [Test]
        public void JournalOnlyShowsExperiencedEntries()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.StartNewGame();
            Assert.IsEmpty(session.Snapshot().Journal);

            session.Inspect("hotspot.ch000.eighthPillar");
            var journal = session.Snapshot().Journal;
            Assert.AreEqual(1, journal.Count);
            Assert.IsTrue(journal[0].Experienced);
            Assert.AreEqual("第八根石柱", journal[0].Title);
        }

        [Test]
        public void UnnamedTravelerDoesNotSeeAuthorNameEarly()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.StartNewGame();
            Assert.AreEqual("視角：無名旅者", session.Snapshot().ViewpointLabel);
            session.Inspect("hotspot.ch000.eighthPillar");
            var blob = string.Concat(session.Snapshot().Journal.Select(j => j.Title + j.Body));
            Assert.IsFalse(blob.Contains("希拉達"));
            Assert.IsFalse(blob.Contains("龍蛋"));
        }

        [Test]
        public void CharacterFactRequiresExperienceAndRevealFlag()
        {
            var boundary = new KnowledgeBoundary();
            var fact = new Fact(
                "fact.character.azureEyes",
                KnowledgeLayer.Character,
                new List<string> { "char.lulunarde" },
                "ch02.luluSawEyes",
                "那雙眼睛是蒼藍色。");

            var hidden = boundary.VisibleFacts(new[] { fact }, new Dictionary<string, bool>(), new HashSet<string>());
            Assert.IsEmpty(hidden);

            var stillHidden = boundary.VisibleFacts(
                new[] { fact },
                new Dictionary<string, bool> { ["ch02.luluSawEyes"] = true },
                new HashSet<string>());
            Assert.IsEmpty(stillHidden);

            var shown = boundary.VisibleFacts(
                new[] { fact },
                new Dictionary<string, bool> { ["ch02.luluSawEyes"] = true },
                new HashSet<string> { "fact.character.azureEyes" });
            Assert.AreEqual(1, shown.Count);
        }

        [Test]
        public void InspectingHandsRevealsCharacterMemoryFact()
        {
            var content = PlaythroughSupport.LoadCatalog();
            var session = new GameSession(content);
            session.StartNewGame();
            session.Perform("action.ch000.toFront");
            session.Perform("action.ch000.finish");
            session.Perform("action.ch001.wake");

            var before = session.VisibleCodexFacts();
            Assert.IsFalse(before.Any(f => f.Id == "fact.character.noMemory"));
            Assert.IsFalse(before.Any(f => f.Layer == KnowledgeLayer.Author));

            session.Inspect("hotspot.ch001.hands");
            var after = session.VisibleCodexFacts();
            Assert.IsTrue(after.Any(f => f.Id == "fact.character.noMemory"));
            Assert.IsTrue(after.Any(f => f.Text.Contains("名字、來處、醒來以前的事，全是空白。")));
            Assert.IsFalse(after.Any(f => f.Layer == KnowledgeLayer.Author));
            Assert.IsFalse(after.Any(f => f.Id == "fact.character.azureEyes"));
            Assert.IsFalse(after.Any(f => f.Text.Contains("天音")));
            CollectionAssert.Contains(session.Save.ExperiencedFactIds, "fact.character.noMemory");
        }
    }
}
