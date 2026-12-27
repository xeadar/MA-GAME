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
        if state.wrappedInCloth {
            return "\(fingers)已金屬化，並以灰布遮掩。"
        }
        return "\(fingers)已金屬化。"
    }
}
