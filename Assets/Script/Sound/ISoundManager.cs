public enum SoundType
{
    BGM,
    SFX
}

public interface ISoundManager
{
    void SetMuteState(bool isMute);
    SoundType GetSoundType();
}
