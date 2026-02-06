using UnityEngine;

[CreateAssetMenu(fileName = "AudioClipAsset", menuName = "Rogue/Audio/Audio Clip Asset")]
public sealed class AudioClipAsset : ScriptableObject
{
    public string id;
    public AudioClip Clip;
}
