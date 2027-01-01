import Foundation

public struct ErosionTracker: Sendable {
    public init() {}

    public func apply(event: String, to state: ErosionState) -> ErosionState {
        var next = state
        switch event {
        case "ch01.indexFingerMetalized":
            if !next.metalizedFingers.contains("右手食指") {
                next.metalizedFingers.append("右手食指")
            }
            next.notes.append("右手食指已被銀白結構取代。")
        case "ch11.cliffReact":
            next.notes.append("峭壁下方有窄縫。右手食指對岩壁起了反應。灼熱停在指尖。")
        case "ch12.middleFingerMetalized":
            if !next.metalizedFingers.contains("右手中指") {
                next.metalizedFingers.append("右手中指")
            }
            next.notes.append("破開鏡界後，右手中指也已金屬化。短刃尚未現形。")
        case "ch12.gripRock":
            next.notes.append("兩根金屬手指扣入黑岩，留下兩道細白裂痕。")
        case "ch17.potteryTouch":
            next.notes.append("金屬雙指碰上陶面後，指根傳來細微割裂痛。痛感停了數息才散去。")
        case "ch19.coverHand":
            next.notes.append("依對方要求，重新用披風遮住右手。")
        case "ch20.wrapCloth":
            next.wrappedInCloth = true
            next.notes.append("右手食指與中指已用灰布纏住。")
        case "ch24.rewrapCloth":
            next.wrappedInCloth = true
            next.notes.append("出門前重新纏緊右手灰布。")
        case "ch24.redLight":
            next.wrappedInCloth = true
            next.notes.append("右手抵住木箱時，指根灼痛。赤紅細光穿過灰布。指尖灰布碎裂。")
        case "ch25.rewrapFingers":
            next.wrappedInCloth = true
            next.notes.append("指尖灰布只剩焦捲線頭。已用備用布條重新纏上。")
        case "ch06.detect.1.1":
            next.detectedRateText = "1.1%"
            next.notes.append("石碑亮起時，掌骨深處湧起灼熱。終端顯示「侵蝕反應：1.1%」。")
        case "ch04.fruitContact":
            next.notes.append("觸碰藍色果實後，右手食指劇烈發熱。赤紅紋路亮了數次。食指與掌骨相接的皮膚下，一道細小暗紅緩慢向上延伸。")
        case "ch05.mechResonance":
            next.notes.append("靠近駕駛位時，右手再次發熱。掌骨下方那圈赤紋又向手腕推進了少許。")
        case "ch08.badgeContact":
            next.notes.append("銀白食指碰到徽章邊緣後，掌骨深處灼熱。赤紅紋路亮起，隨後黯淡。")
        case "ch08.observatoryHandle":
            next.notes.append("靠近觀測裝置時，右手食指灼熱，赤紅紋路亮起。碰觸黑色把手後，眼前只剩無月的天空。")
        case "ch09.inspectorPass":
            next.notes.append("那道身影經過身旁時，右手食指灼熱，赤紅紋路隨胸口搏動明滅。")
        case "ch10.standbySync":
            next.notes.append("靠近待命艙時，右手食指灼熱。待命艙晶體與胸口赤紅物質依序明滅。")
        default:
            break
        }
        return next
    }

    public func visibleSummary(_ state: ErosionState) -> String {
        if state.metalizedFingers.isEmpty {
            return "尚未見金屬化。"
        }
        let fingers = state.metalizedFingers.joined(separator: "、")
        var summary: String
        if state.wrappedInCloth {
            summary = "\(fingers)已金屬化，並以灰布遮掩。"
        } else {
            summary = "\(fingers)已金屬化。"
        }
        if let last = state.notes.last, !last.isEmpty {
            summary += last
        }
        return summary
    }
}
