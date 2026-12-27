import Foundation

/// 音訊呈現接口。影音資料夾本輪未讀，先留空實作。
public protocol AudioPresentationProtocol: Sendable {
    func playCue(_ cueId: String)
    func stopAll()
}

public struct SilentAudioPresentation: AudioPresentationProtocol {
    public init() {}

    public func playCue(_ cueId: String) {}

    public func stopAll() {}
}
