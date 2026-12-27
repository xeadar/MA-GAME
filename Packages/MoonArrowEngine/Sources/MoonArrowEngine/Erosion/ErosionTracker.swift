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
        case "ch12.middleFingerMetalized":
            if !next.metalizedFingers.contains("右手中指") {
                next.metalizedFingers.append("右手中指")
            }
        case "ch20.wrapCloth":
            next.wrappedInCloth = true
        case "ch06.detect.1.1":
            next.detectedRateText = "1.1%"
        case "ch04.fruitContact":
            next.notes.append("觸碰藍色果實後，右手食指劇烈發熱。赤紅紋路亮了數次。食指與掌骨相接的皮膚下，一道細小暗紅緩慢向上延伸。")
        case "ch05.mechResonance":
            next.notes.append("靠近駕駛位時，右手再次發熱。掌骨下方那圈赤紋又向手腕推進了少許。")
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
