import Foundation

public enum ScenePresentationKind: String, Codable, Sendable {
    case text
    case sprite2D
    case scene3D
}

public struct ScenePresentationRequest: Codable, Sendable, Equatable {
    public var sceneId: String
    public var kind: ScenePresentationKind
    public var fallbackText: String
}

/// 場景呈現接口。第一期以文字場面為準，缺資源時回退文字。
public protocol ScenePresentationProtocol: Sendable {
    func present(_ request: ScenePresentationRequest) -> String
}

public struct TextScenePresenter: ScenePresentationProtocol {
    public init() {}

    public func present(_ request: ScenePresentationRequest) -> String {
        request.fallbackText
    }
}
