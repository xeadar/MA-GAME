using System;
using System.Collections.Generic;
using MoonArrow.Engine.Nodes;

namespace MoonArrow.Engine.Narrative
{
    public enum NodeStepKind
    {
        Cg,
        Dialogue,
        Fight
    }

    public sealed class NodeStep
    {
        public string Id { get; }
        public NodeStepKind Kind { get; }
        public string CgId { get; }
        public string CgLabel { get; }
        public string ShotName { get; }
        public string ImageRelativePath { get; }
        public string DialogueText { get; }
        public string FightId { get; }
        public string ProvisionalNote { get; }

        public NodeStep(
            string id,
            NodeStepKind kind,
            string cgId = null,
            string cgLabel = null,
            string shotName = null,
            string imageRelativePath = null,
            string dialogueText = null,
            string fightId = null,
            string provisionalNote = null)
        {
            Id = id;
            Kind = kind;
            CgId = cgId ?? string.Empty;
            CgLabel = cgLabel ?? string.Empty;
            ShotName = shotName ?? string.Empty;
            ImageRelativePath = imageRelativePath ?? string.Empty;
            DialogueText = dialogueText ?? string.Empty;
            FightId = fightId ?? string.Empty;
            ProvisionalNote = provisionalNote ?? string.Empty;
        }

        public static NodeStep Cg(string id, string cgId, string cgLabel, string shotName, string imageRelativePath, string provisionalNote = null)
        {
            return new NodeStep(id, NodeStepKind.Cg, cgId, cgLabel, shotName, imageRelativePath, provisionalNote: provisionalNote);
        }

        public static NodeStep Dialogue(string id)
        {
            return new NodeStep(id, NodeStepKind.Dialogue, dialogueText: PlayerFacingCopy.DialoguePlaceholder);
        }

        public static NodeStep Fight(string id, string fightId)
        {
            return new NodeStep(id, NodeStepKind.Fight, fightId: fightId);
        }
    }

    public sealed class NodeSequence
    {
        public string NodeId { get; }
        public string PlayerLabel { get; }
        public IReadOnlyList<NodeStep> Steps { get; }

        public NodeSequence(string nodeId, string playerLabel, IReadOnlyList<NodeStep> steps)
        {
            NodeId = nodeId;
            PlayerLabel = playerLabel;
            Steps = steps ?? Array.Empty<NodeStep>();
        }
    }

    /// <summary>
    /// 塔主 2027-01-02 01:33／01:34：樣本節點是資料驅動步驟。
    /// CG 對 PV 開場鏡頭。台詞一律「台詞佔位」。
    /// 塔主 2027-01-02 01:58：CG 改為白盒鏡頭推拉，不再用靜態字卡。
    /// 節點二鏡壁的 CG 對應標暫定（吹吹）。
    /// </summary>
    public static class NodeSequenceCatalog
    {
        public const string DialoguePlaceholder = "台詞佔位";
        public const string NodeTwoProvisionalNote = "暫定（吹吹）";

        public static readonly NodeSequence Bone = new NodeSequence(
            RiftNodeIds.Bone,
            "骨原",
            new[]
            {
                NodeStep.Cg(
                    "n1.cg1",
                    "cg1",
                    "CG1",
                    "白髮少年漂在虛無中，黃帶轉成紅能量",
                    "Prototype/cg/cg1.png"),
                NodeStep.Dialogue("n1.line1"),
                NodeStep.Cg(
                    "n1.cg2",
                    "cg2",
                    "CG2醒來",
                    "雨中泥地醒來，四周是巨大肋骨",
                    "Prototype/cg/cg2.png"),
                NodeStep.Dialogue("n1.line2"),
                NodeStep.Cg(
                    "n1.cg3",
                    "cg3",
                    "CG3",
                    "奔跑、爬進肋骨下躲藏，烏鴉飛過",
                    "Prototype/cg/cg3.png"),
                NodeStep.Dialogue("n1.line3"),
                NodeStep.Dialogue("n1.line4"),
                NodeStep.Fight("n1.fight", "fight.bone")
            });

        public static readonly NodeSequence Mirror = new NodeSequence(
            RiftNodeIds.Mirror,
            "鏡壁",
            new[]
            {
                NodeStep.Cg(
                    "n2.cg1",
                    "cg4",
                    "CG",
                    "紅衣貓耳少女凍在冰中，藍色墜飾碎冰",
                    "Prototype/cg/cg4.png",
                    NodeTwoProvisionalNote),
                NodeStep.Dialogue("n2.line1"),
                NodeStep.Cg(
                    "n2.cg2",
                    "cg5",
                    "CG",
                    "銀色裝置在表面做出液態波紋與紅色裂紋",
                    "Prototype/cg/cg5.png",
                    NodeTwoProvisionalNote),
                NodeStep.Dialogue("n2.line2"),
                NodeStep.Fight("n2.fight", "fight.mirror")
            });

        public static IReadOnlyList<NodeSequence> SampleNodes { get; } = new[] { Bone, Mirror };

        public static NodeSequence ForNode(string nodeId)
        {
            if (nodeId == RiftNodeIds.Bone) return Bone;
            if (nodeId == RiftNodeIds.Mirror) return Mirror;
            return null;
        }

        public static string NextSampleNode(string nodeId)
        {
            if (nodeId == RiftNodeIds.Bone) return RiftNodeIds.Mirror;
            return null;
        }
    }

    /// <summary>
    /// 戰鬥血條與「身」同步。畫面層只讀這個比例。
    /// </summary>
    public static class CombatHudSync
    {
        public static float HealthFill(int playerHp, int playerHpMax)
        {
            if (playerHpMax <= 0) return 0f;
            if (playerHp <= 0) return 0f;
            if (playerHp >= playerHpMax) return 1f;
            return (float)playerHp / playerHpMax;
        }
    }
}
