using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MoonArrow.Engine.Scene
{
    [JsonConverter(typeof(StringEnumConverter))]
    public enum ScenePresentationKind
    {
        [EnumMember(Value = "text")] Text,
        [EnumMember(Value = "sprite2D")] Sprite2D,
        [EnumMember(Value = "scene3D")] Scene3D
    }

    public sealed class ScenePresentationRequest
    {
        [JsonProperty("sceneId")] public string SceneId { get; set; } = string.Empty;
        [JsonProperty("kind")] public ScenePresentationKind Kind { get; set; }
        [JsonProperty("fallbackText")] public string FallbackText { get; set; } = string.Empty;
    }

    /// <summary>
    /// 場景呈現接口。第一期以文字場面為準，缺資源時回退文字。
    /// </summary>
    public interface IScenePresentation
    {
        string Present(ScenePresentationRequest request);
    }

    public sealed class TextScenePresenter : IScenePresentation
    {
        public string Present(ScenePresentationRequest request)
        {
            return request?.FallbackText ?? string.Empty;
        }
    }
}
