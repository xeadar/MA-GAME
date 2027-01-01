using System;
using System.Collections.Generic;
using System.Linq;

namespace MoonArrow.Engine.Nodes
{
    public sealed class RiftNode
    {
        public string Id { get; }
        public string PlayerLabel { get; }
        public bool Chapter01Open { get; }
        public bool EdgeStop { get; }

        public RiftNode(string id, string playerLabel, bool chapter01Open, bool edgeStop = false)
        {
            Id = id;
            PlayerLabel = playerLabel;
            Chapter01Open = chapter01Open;
            EdgeStop = edgeStop;
        }
    }

    /// <summary>
    /// 輪迴區域節點圖。相鄰依 region-spec-rift。
    /// 樣本 00:59 只開放出生點到骨原。晶窟留待 Ch.02。7 不放置。
    /// </summary>
    public sealed class RiftNodeGraph
    {
        private readonly Dictionary<string, RiftNode> _nodes;
        private readonly Dictionary<string, List<string>> _edges;

        public IReadOnlyDictionary<string, RiftNode> Nodes => _nodes;

        public RiftNodeGraph()
        {
            _nodes = new Dictionary<string, RiftNode>
            {
                [RiftNodeIds.Spawn] = new RiftNode(RiftNodeIds.Spawn, "醒來處", true),
                [RiftNodeIds.Bone] = new RiftNode(RiftNodeIds.Bone, "骨原", true),
                [RiftNodeIds.Cliff] = new RiftNode(RiftNodeIds.Cliff, "峭壁前", true),
                [RiftNodeIds.Mirror] = new RiftNode(RiftNodeIds.Mirror, "鏡壁", true),
                [RiftNodeIds.Cave] = new RiftNode(RiftNodeIds.Cave, "洞窟", false),
                [RiftNodeIds.Waste] = new RiftNode(RiftNodeIds.Waste, "荒原", false),
                [RiftNodeIds.Village] = new RiftNode(RiftNodeIds.Village, "村莊", false),
                [RiftNodeIds.North] = new RiftNode(RiftNodeIds.North, "北緣", false),
                [RiftNodeIds.Tower] = new RiftNode(RiftNodeIds.Tower, "高塔", false),
                [RiftNodeIds.Break] = new RiftNode(RiftNodeIds.Break, "破鏡處", false),
                [RiftNodeIds.UpperAscent] = new RiftNode(RiftNodeIds.UpperAscent, "上行", false),
                [RiftNodeIds.Platform] = new RiftNode(RiftNodeIds.Platform, "平台", false),
                [RiftNodeIds.Gate] = new RiftNode(RiftNodeIds.Gate, "關門", false),
                [RiftNodeIds.EdgeLower] = new RiftNode(RiftNodeIds.EdgeLower, "止步", true, edgeStop: true)
            };

            _edges = new Dictionary<string, List<string>>();
            Link(RiftNodeIds.Spawn, RiftNodeIds.Bone);
            Link(RiftNodeIds.Bone, RiftNodeIds.Cliff);
            Link(RiftNodeIds.Bone, RiftNodeIds.EdgeLower);
            Link(RiftNodeIds.Cliff, RiftNodeIds.Mirror);
            Link(RiftNodeIds.Mirror, RiftNodeIds.Cave);
            Link(RiftNodeIds.Cave, RiftNodeIds.Waste);
            Link(RiftNodeIds.Waste, RiftNodeIds.Village);
            Link(RiftNodeIds.Waste, RiftNodeIds.EdgeLower);
            Link(RiftNodeIds.Village, RiftNodeIds.Tower);
            Link(RiftNodeIds.Village, RiftNodeIds.North);
            Link(RiftNodeIds.North, RiftNodeIds.Break);
            Link(RiftNodeIds.Break, RiftNodeIds.UpperAscent);
            Link(RiftNodeIds.UpperAscent, RiftNodeIds.Platform);
            Link(RiftNodeIds.Platform, RiftNodeIds.Gate);
        }

        public bool Contains(string id) => !string.IsNullOrEmpty(id) && _nodes.ContainsKey(id);

        public RiftNode Get(string id)
        {
            if (!Contains(id)) throw new ArgumentException("未知節點", nameof(id));
            return _nodes[id];
        }

        public IReadOnlyList<string> Neighbors(string id)
        {
            if (!Contains(id) || !_edges.ContainsKey(id)) return Array.Empty<string>();
            return _edges[id];
        }

        public bool AreAdjacent(string from, string to)
        {
            return Neighbors(from).Contains(to);
        }

        public bool HasSite7 => _nodes.Keys.Any(id => id.IndexOf("p7", StringComparison.OrdinalIgnoreCase) >= 0);

        private void Link(string a, string b)
        {
            AddEdge(a, b);
            AddEdge(b, a);
        }

        private void AddEdge(string from, string to)
        {
            if (!_edges.TryGetValue(from, out var list))
            {
                list = new List<string>();
                _edges[from] = list;
            }
            if (!list.Contains(to)) list.Add(to);
        }
    }
}
