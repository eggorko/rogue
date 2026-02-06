using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public sealed class AudioManager : MonoBehaviour
{
    public AudioSource MusicSource;
    public AudioSource AmbientSource;
    public AudioSource SfxSource;
    public AudioSource UISource;

    public List<AudioClipAsset> MusicClips;
    public List<AudioClipAsset> AmbientClips;
    public List<AudioClipAsset> SfxClips;
    public List<AudioClipAsset> UiClips;

    public void PlayMusic(AudioClipAsset clipAsset, bool loop = true)
    {
        PlayOnSource(MusicSource, clipAsset, loop);
    }

    public void PlayAmbient(AudioClipAsset clipAsset, bool loop = true)
    {
        PlayOnSource(AmbientSource, clipAsset, loop);
    }

    public void PlaySfx(AudioClipAsset clipAsset)
    {
        PlayOnSource(SfxSource, clipAsset, false);
    }

    public void PlayUI(AudioClipAsset clipAsset)
    {
        PlayOnSource(UISource, clipAsset, false);
    }

    private static void PlayOnSource(AudioSource source, AudioClipAsset clipAsset, bool loop)
    {
        if (source == null || clipAsset == null || clipAsset.Clip == null) return;
        source.clip = clipAsset.Clip;
        source.loop = loop;
        source.Play();
    }

    public void PlayMusic(string id)
    {
        if(string.IsNullOrEmpty(id)){
            MusicSource.Stop();
            return;
        }
        PlayMusic(MusicClips.FirstOrDefault(c => c.id == id), true);
    }

    public void PlayAmbient(string id)
    {   
        PlayAmbient(AmbientClips.FirstOrDefault(c => c.id == id), true);
    }

    public void PlaySfx(string id)
    {
        PlaySfx(SfxClips.FirstOrDefault(c => c.id == id));
    }

    public void PlayUI(string id)
    {
        PlayUI(UiClips.FirstOrDefault(c => c.id == id));
    }
}
