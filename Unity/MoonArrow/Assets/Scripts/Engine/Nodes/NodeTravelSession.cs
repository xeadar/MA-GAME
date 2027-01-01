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
    /// </summary>
    public sealed class NodeTravelSession
    {
        private readonly RiftNodeGraph _graph;
        private readonly HashSet<string> _visited = new HashSet<string>();
        private readonly HashSet<string> _playedCg = new HashSet<string>();

        public string CurrentNodeId { get; private set; }
        public bool CgPlaying { get; set; }
        public bool Chapter01Cleared { get; set; }
        public int ChapterIndex { get; set; } = 1;
        public IReadOnlyCollection<string> Visited => _visited;

        public NodeTravelSession(RiftNodeGraph graph = null)
        {
            _graph = graph ?? new RiftNodeGraph();
            CurrentNodeId = RiftNodeIds.Spawn;
            _visited.Add(CurrentNodeId);
        }

        public RiftNodeGraph Graph => _graph;

        /// <summary>
        /// 塔主 2027-01-02 00:59：樣本節點只從出生點走到骨原。
        /// </summary>
        public static bool IsSampleNode(string nodeId)
        {
            return nodeId == RiftNodeIds.Spawn || nodeId == RiftNodeIds.Bone;
        }

        public bool IsOpen(string nodeId)
        {
            if (!_graph.Contains(nodeId)) return false;
            return IsSampleNode(nodeId);
        }

        public IReadOnlyList<string> TappableNeighbors()
        {
            if (CgPlaying) return Array.Empty<string>();
            return _graph.Neighbors(CurrentNodeId)
                .Where(IsOpen)
                .ToList();
        }

        public NodeMoveResult TryMove(string targetId)
        {
            if (CgPlaying) return NodeMoveResult.BlockedDuringCg;
            if (!_graph.AreAdjacent(CurrentNodeId, targetId)) return NodeMoveResult.NotAdjacent;

            var target = _graph.Get(targetId);
            if (target.EdgeStop)
            {
                return NodeMoveResult.EdgeStopped;
            }

            if (!IsOpen(targetId)) return NodeMoveResult.Locked;

            CurrentNodeId = targetId;
            _visited.Add(targetId);
            return NodeMoveResult.Moved;
        }

        public bool HasVisited(string nodeId) => _visited.Contains(nodeId);

        public bool HasPlayed(string cgId) => _playedCg.Contains(cgId);

        public void MarkPlayed(string cgId)
        {
            if (!string.IsNullOrEmpty(cgId)) _playedCg.Add(cgId);
        }
    }
}
