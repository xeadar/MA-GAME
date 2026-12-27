import Foundation

/// 遭遇模式。數值與即時操作全部走此擴充接口，第一期不實裝大型戰鬥。
public enum EncounterMode: String, Codable, Sendable {
    case observe
    case avoid
    case coreStop
    case partyClash
    case trialRecord
}

public struct EncounterRequest: Codable, Sendable, Equatable {
    public var encounterId: String
    public var mode: EncounterMode
    public var participants: [String]
    public var dutyId: String?
    public var combatProfileId: String?
}

public struct EncounterOutcome: Codable, Sendable, Equatable {
    public var encounterId: String
    public var resolved: Bool
    public var summary: String
}

/// 戰鬥擴充位。後期接入實作，不改存檔主結構。
public protocol CombatModuleProtocol: Sendable {
    func resolve(_ request: EncounterRequest) -> EncounterOutcome
}

/// 第一期空實作：只回傳未接入說明，不假裝已有戰鬥。
public struct ReservedCombatModule: CombatModuleProtocol {
    public init() {}

    public func resolve(_ request: EncounterRequest) -> EncounterOutcome {
        EncounterOutcome(
            encounterId: request.encounterId,
            resolved: false,
            summary: "戰鬥擴充位尚未接入。"
        )
    }
}
