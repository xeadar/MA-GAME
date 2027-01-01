using System.Collections.Generic;
using MoonArrow.Engine.Models;

namespace MoonArrow.Engine.Erosion
{
    public sealed class ErosionTracker
    {
        public ErosionState Apply(string eventId, ErosionState state)
        {
            var next = (state ?? ErosionState.Opening()).Clone();
            switch (eventId)
            {
                case "ch01.indexFingerMetalized":
                    if (!next.MetalizedFingers.Contains("右手食指"))
                    {
                        next.MetalizedFingers.Add("右手食指");
                    }
                    next.Notes.Add("右手食指已被銀白結構取代。");
                    break;
                case "ch11.cliffReact":
                    next.Notes.Add("峭壁下方有窄縫。右手食指對岩壁起了反應。灼熱停在指尖。");
                    break;
                case "ch12.middleFingerMetalized":
                    if (!next.MetalizedFingers.Contains("右手中指"))
                    {
                        next.MetalizedFingers.Add("右手中指");
                    }
                    next.Notes.Add("破開鏡界後，右手中指也已金屬化。短刃尚未現形。");
                    break;
                case "ch12.gripRock":
                    next.Notes.Add("兩根金屬手指扣入黑岩，留下兩道細白裂痕。");
                    break;
                case "ch17.potteryTouch":
                    next.Notes.Add("金屬雙指碰上陶面後，指根傳來細微割裂痛。痛感停了數息才散去。");
                    break;
                case "ch19.coverHand":
                    next.Notes.Add("依對方要求，重新用披風遮住右手。");
                    break;
                case "ch20.wrapCloth":
                    next.WrappedInCloth = true;
                    next.Notes.Add("右手食指與中指已用灰布纏住。");
                    break;
                case "ch24.rewrapCloth":
                    next.WrappedInCloth = true;
                    next.Notes.Add("出門前重新纏緊右手灰布。");
                    break;
                case "ch24.redLight":
                    next.WrappedInCloth = true;
                    next.Notes.Add("右手抵住木箱時，指根灼痛。赤紅細光穿過灰布。指尖灰布碎裂。");
                    break;
                case "ch25.rewrapFingers":
                    next.WrappedInCloth = true;
                    next.Notes.Add("指尖灰布只剩焦捲線頭。已用備用布條重新纏上。");
                    break;
                case "ch06.detect.1.1":
                    next.DetectedRateText = "1.1%";
                    next.Notes.Add("石碑亮起時，掌骨深處湧起灼熱。終端顯示「侵蝕反應：1.1%」。");
                    break;
                case "ch04.fruitContact":
                    next.Notes.Add("觸碰藍色果實後，右手食指劇烈發熱。赤紅紋路亮了數次。食指與掌骨相接的皮膚下，一道細小暗紅緩慢向上延伸。");
                    break;
                case "ch05.mechResonance":
                    next.Notes.Add("靠近駕駛位時，右手再次發熱。掌骨下方那圈赤紋又向手腕推進了少許。");
                    break;
                case "ch08.badgeContact":
                    next.Notes.Add("銀白食指碰到徽章邊緣後，掌骨深處灼熱。赤紅紋路亮起，隨後黯淡。");
                    break;
                case "ch08.observatoryHandle":
                    next.Notes.Add("靠近觀測裝置時，右手食指灼熱，赤紅紋路亮起。碰觸黑色把手後，眼前只剩無月的天空。");
                    break;
                case "ch09.inspectorPass":
                    next.Notes.Add("那道身影經過身旁時，右手食指灼熱，赤紅紋路隨胸口搏動明滅。");
                    break;
                case "ch10.standbySync":
                    next.Notes.Add("靠近待命艙時，右手食指灼熱。待命艙晶體與胸口赤紅物質依序明滅。");
                    break;
            }
            return next;
        }

        public string VisibleSummary(ErosionState state)
        {
            if (state == null || state.MetalizedFingers == null || state.MetalizedFingers.Count == 0)
            {
                return "尚未見金屬化。";
            }

            var fingers = string.Join("、", state.MetalizedFingers);
            var summary = state.WrappedInCloth
                ? $"{fingers}已金屬化，並以灰布遮掩。"
                : $"{fingers}已金屬化。";

            if (state.Notes != null && state.Notes.Count > 0)
            {
                var last = state.Notes[state.Notes.Count - 1];
                if (!string.IsNullOrEmpty(last))
                {
                    summary += last;
                }
            }
            return summary;
        }
    }
}
