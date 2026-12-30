using DG.Tweening;
using MyNamespace;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField] private SoundDataSO soundDataSO;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource[] fxSources;        // xoay vong de cac tieng khong cat nhau
    private int fxIndex;
    private SoundID soundID = SoundID.None;

    private PlayerSaveData Save => DataManager.Instance.PlayerData.Save;

    // phat 1 tieng ngan, pitch de doi cao do
    public void PlayFx(FxID id, float pitch = 1f)
    {
        if (!Save.isSoundOn || !soundDataSO.TryGetFx(id, out AudioClip clip, out float volume, out float basePitch)) return;
        AudioSource source = fxSources[fxIndex];
        fxIndex = (fxIndex + 1) % fxSources.Length;
        source.clip = clip;
        source.volume = volume;
        source.pitch = basePitch * pitch;
        source.Play();
    }

    // doi nhac nen, tieng to dan trong time giay
    public void ChangeSound(SoundID id, float time)
    {
        soundID = id;
        musicSource.DOKill();
        if (!soundDataSO.TryGetSound(id, out AudioClip clip, out float volume) || !Save.isMusicOn)
        {
            musicSource.Stop();
            return;
        }
        if (musicSource.clip != clip || !musicSource.isPlaying)
        {
            musicSource.clip = clip;
            musicSource.volume = 0f;
            musicSource.Play();
        }
        musicSource.DOFade(volume, time).SetLink(gameObject);
    }

    // goi khi nguoi choi bat / tat nhac trong Settings
    public void RefreshMusic() => ChangeSound(soundID, 0.3f);
}
