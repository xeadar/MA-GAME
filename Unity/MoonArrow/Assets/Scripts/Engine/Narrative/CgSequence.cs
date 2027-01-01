using System;
using System.Collections.Generic;

namespace MoonArrow.Engine.Narrative
{
    public enum CgKind
    {
        EntryClip,
        Novel
    }

    public sealed class CgBeat
    {
        public string Id { get; }
        public CgKind Kind { get; }
        public IReadOnlyList<string> Paragraphs { get; }

        public CgBeat(string id, CgKind kind, IReadOnlyList<string> paragraphs)
        {
            Id = id;
            Kind = kind;
            Paragraphs = paragraphs ?? Array.Empty<string>();
        }
    }

    /// <summary>
    /// 進入世界先播片段，再進入 Ch.01 文字。暫定（吹吹）。
    /// CG 可以跳過，也可以重看。暫定（吹吹）。
    /// </summary>
    public sealed class CgSequence
    {
        private readonly List<CgBeat> _beats;
        private int _beatIndex;
        private int _paragraphIndex;
        private readonly HashSet<string> _seen = new HashSet<string>();

        public bool IsPlaying { get; private set; }
        public CgBeat CurrentBeat => IsPlaying && _beatIndex < _beats.Count ? _beats[_beatIndex] : null;
        public int ParagraphIndex => _paragraphIndex;
        public IReadOnlyList<CgBeat> Beats => _beats;

        public CgSequence(IEnumerable<CgBeat> beats)
        {
            _beats = new List<CgBeat>(beats ?? Array.Empty<CgBeat>());
        }

        public static CgSequence Opening()
        {
            return new CgSequence(new[]
            {
                new CgBeat("cg.enter.world", CgKind.EntryClip, Array.Empty<string>()),
                new CgBeat("cg.ch01.void", CgKind.Novel, Ch01NovelScript.Void)
            });
        }

        public static CgSequence ForNodeArrival(string nodeId)
        {
            switch (nodeId)
            {
                case Nodes.RiftNodeIds.Spawn:
                    return new CgSequence(new[] { new CgBeat("cg.ch01.wake", CgKind.Novel, Ch01NovelScript.Wake) });
                case Nodes.RiftNodeIds.Bone:
                    return new CgSequence(new[] { new CgBeat("cg.ch01.beast", CgKind.Novel, Ch01NovelScript.Beast) });
                case Nodes.RiftNodeIds.Cliff:
                    return new CgSequence(new[] { new CgBeat("cg.ch01.cry", CgKind.Novel, Ch01NovelScript.Cry) });
                case Nodes.RiftNodeIds.Mirror:
                    return new CgSequence(new[]
                    {
                        new CgBeat("cg.ch01.mirrors", CgKind.Novel, Ch01NovelScript.Mirrors),
                        new CgBeat("cg.ch01.collapse", CgKind.Novel, Ch01NovelScript.Collapse),
                        new CgBeat("cg.ch01.finger", CgKind.Novel, Ch01NovelScript.Finger)
                    });
                default:
                    return new CgSequence(Array.Empty<CgBeat>());
            }
        }

        public static CgSequence WalkToCliff()
        {
            return new CgSequence(new[] { new CgBeat("cg.ch01.walk", CgKind.Novel, Ch01NovelScript.Walk) });
        }

        public void Start()
        {
            _beatIndex = 0;
            _paragraphIndex = 0;
            IsPlaying = _beats.Count > 0;
        }

        public string CurrentParagraph()
        {
            var beat = CurrentBeat;
            if (beat == null || beat.Kind != CgKind.Novel) return string.Empty;
            if (_paragraphIndex < 0 || _paragraphIndex >= beat.Paragraphs.Count) return string.Empty;
            return beat.Paragraphs[_paragraphIndex];
        }

        public bool Advance()
        {
            if (!IsPlaying) return false;
            var beat = CurrentBeat;
            if (beat == null)
            {
                Finish();
                return false;
            }

            if (beat.Kind == CgKind.EntryClip)
            {
                _seen.Add(beat.Id);
                return MoveToNextBeat();
            }

            _paragraphIndex++;
            if (_paragraphIndex >= beat.Paragraphs.Count)
            {
                _seen.Add(beat.Id);
                return MoveToNextBeat();
            }

            return true;
        }

        public void Skip()
        {
            if (!IsPlaying) return;
            foreach (var beat in _beats) _seen.Add(beat.Id);
            Finish();
        }

        public void Replay()
        {
            Start();
        }

        public bool HasSeen(string cgId) => _seen.Contains(cgId);

        public bool ContainsCrystalRescue => false;

        private bool MoveToNextBeat()
        {
            _beatIndex++;
            _paragraphIndex = 0;
            if (_beatIndex >= _beats.Count)
            {
                Finish();
                return false;
            }
            return true;
        }

        private void Finish()
        {
            IsPlaying = false;
            _beatIndex = _beats.Count;
            _paragraphIndex = 0;
        }
    }
}
