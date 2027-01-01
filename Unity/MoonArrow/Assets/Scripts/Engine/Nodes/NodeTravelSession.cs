using System;
using System.Collections.Generic;
using System.Linq;

namespace MoonArrow.Engine.Nodes
{
    public enum NodeMoveResult
    {
        Moved,
        NotAdjacent,
        Locked,
        EdgeStopped,
        BlockedDuringCg
    }

    /// <summary>
    /// 只能點相鄰節點。已走過的節點維持可回去。暫定（吹吹）。
    /// 塔主 2027-01-02 01:33：樣本只開骨原與鏡壁。戰鬥結束才能去下一節點。
    /// </summary>
    public sealed class NodeTravelSession
    {
        private readonly RiftNodeGraph _graph;
        private readonly HashSet<string> _visited = new HashSet<string>();
        private readonly HashSet<string> _playedCg = new HashSet<string>();
        private readonly HashSet<string> _cleared = new HashSet<string>();

        public string CurrentNodeId { get; private set; }
        public bool CgPlaying { get; set; }
        public bool Chapter01Cleared { get; set; }
        public int ChapterIndex { get; set; } = 1;
        public IReadOnlyCollection<string> Visited => _visited;

        public NodeTravelSession(RiftNodeGraph graph = null)
        {
            _graph = graph ?? new RiftNodeGraph();
            CurrentNodeId = RiftNodeIds.Bone;
            _visited.Add(CurrentNodeId);
        }

        public RiftNodeGraph Graph => _graph;

        public static bool IsSampleNode(string nodeId)
        {
            return nodeId == RiftNodeIds.Bone || nodeId == RiftNodeIds.Mirror;
        }

        public bool IsOpen(string nodeId)
        {
            if (!_graph.Contains(nodeId)) return false;
            if (!IsSampleNode(nodeId)) return false;
            if (nodeId == RiftNodeIds.Mirror) return HasCleared(RiftNodeIds.Bone) || HasVisited(RiftNodeIds.Mirror);
            return true;
        }

        public bool CanLeaveCurrentNode()
        {
            return HasCleared(CurrentNodeId);
        }

        public IReadOnlyList<string> TappableNeighbors()
        {
            if (CgPlaying) return Array.Empty<string>();
            if (!CanLeaveCurrentNode()) return Array.Empty<string>();
            var next = CurrentNodeId == RiftNodeIds.Bone ? RiftNodeIds.Mirror : RiftNodeIds.Bone;
            if (!IsOpen(next)) return Array.Empty<string>();
            return new[] { next };
        }

        public NodeMoveResult TryMove(string targetId)
        {
            if (CgPlaying) return NodeMoveResult.BlockedDuringCg;
            if (!IsSampleNode(targetId) || !IsSampleNode(CurrentNodeId)) return NodeMoveResult.Locked;
            if (targetId == CurrentNodeId) return NodeMoveResult.Moved;
            if (!CanLeaveCurrentNode()) return NodeMoveResult.Locked;
            if (!IsOpen(targetId)) return NodeMoveResult.Locked;

            var sampleAdjacent = (CurrentNodeId == RiftNodeIds.Bone && targetId == RiftNodeIds.Mirror)
                || (CurrentNodeId == RiftNodeIds.Mirror && targetId == RiftNodeIds.Bone);
            if (!sampleAdjacent) return NodeMoveResult.NotAdjacent;

            CurrentNodeId = targetId;
            _visited.Add(targetId);
            return NodeMoveResult.Moved;
        }

        public bool HasVisited(string nodeId) => _visited.Contains(nodeId);

        public bool HasPlayed(string cgId) => _playedCg.Contains(cgId);

        public bool HasCleared(string nodeId) => _cleared.Contains(nodeId);

        public void MarkPlayed(string cgId)
        {
            if (!string.IsNullOrEmpty(cgId)) _playedCg.Add(cgId);
        }

        public void MarkCleared(string nodeId)
        {
            if (!string.IsNullOrEmpty(nodeId)) _cleared.Add(nodeId);
        }

        public void ForceCurrent(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId)) return;
            CurrentNodeId = nodeId;
            _visited.Add(nodeId);
        }
    }
}
