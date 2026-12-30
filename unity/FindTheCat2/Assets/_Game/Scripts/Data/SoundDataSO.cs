using System;
using MyNamespace;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundDataSO", menuName = "Game/SoundDataSO")]
public class SoundDataSO : ScriptableObject
{
    [Serializable] private struct Fx { public FxID id; public AudioClip clip; public float volume; public float pitch; }
    [Serializable] private struct Sound { public SoundID id; public AudioClip clip; public float volume; }

    [SerializeField] private Fx[] fxs;
    [SerializeField] private Sound[] sounds;

    // tim tieng ngan theo id, tra ve false neu chua khai bao
    public bool TryGetFx(FxID id, out AudioClip clip, out float volume, out float pitch)
    {
        foreach (Fx fx in fxs)
        {
            if (fx.id != id) continue;
            clip = fx.clip;
            volume = fx.volume;
            pitch = fx.pitch;
            return true;
        }
        clip = null;
        volume = pitch = 1f;
        return false;
    }

    // tim nhac nen theo id
    public bool TryGetSound(SoundID id, out AudioClip clip, out float volume)
    {
        foreach (Sound sound in sounds)
        {
            if (sound.id != id) continue;
            clip = sound.clip;
            volume = sound.volume;
            return true;
        }
        clip = null;
        volume = 0f;
        return false;
    }
}
