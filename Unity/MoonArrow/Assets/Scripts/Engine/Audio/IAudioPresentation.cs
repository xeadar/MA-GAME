namespace MoonArrow.Engine.Audio
{
    /// <summary>
    /// 音訊呈現接口。影音資料夾本輪未讀，先留空實作。
    /// </summary>
    public interface IAudioPresentation
    {
        void PlayCue(string cueId);
        void StopAll();
    }

    public sealed class SilentAudioPresentation : IAudioPresentation
    {
        public void PlayCue(string cueId) { }
        public void StopAll() { }
    }
}
