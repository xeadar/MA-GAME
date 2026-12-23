// swift-tools-version: 6.0
import PackageDescription

let package = Package(
    name: "MoonArrowEngine",
    platforms: [
        .iOS(.v18),
        .macOS(.v15)
    ],
    products: [
        .library(name: "MoonArrowEngine", targets: ["MoonArrowEngine"])
    ],
    targets: [
        .target(
            name: "MoonArrowEngine",
            exclude: ["Resources"]
        ),
        .testTarget(
            name: "MoonArrowEngineTests",
            dependencies: ["MoonArrowEngine"]
        )
    ]
)
