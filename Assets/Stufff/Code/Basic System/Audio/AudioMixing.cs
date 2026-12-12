using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioMixing : MonoBehaviour
{
    public void PlayAudio(AudioSource AudioP, AudioClip SFX)
    {
        AudioP.PlayOneShot(SFX);
    }

    public void PlayAudio(AudioSource AudioP, AudioClip SFX, float pitch)
    {
        AudioP.pitch = pitch;
        AudioP.PlayOneShot(SFX);
    }
    public void PlayAudio(AudioSource AudioP, AudioClip SFX, float pitch, bool ReturnOG)
    {
        AudioP.pitch = pitch;
        AudioP.PlayOneShot(SFX);
        if(ReturnOG)
        {
            AudioP.pitch = 0;
        }
    }
    public void PlayAudio(AudioSource AudioP, AudioClip[] SFX)
    {
        AudioClip sfxNew = SFX[UnityEngine.Random.Range(0, SFX.Length)];
        AudioP.PlayOneShot(sfxNew);
    }
    public void PlayAudio(AudioSource AudioP, AudioClip[] SFX, float pitch)
    {
        AudioP.pitch = pitch;
        AudioClip sfxNew = SFX[UnityEngine.Random.Range(0, SFX.Length)];
        AudioP.PlayOneShot(sfxNew);
    }
}
