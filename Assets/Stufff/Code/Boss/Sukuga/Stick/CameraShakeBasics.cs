using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShakeBasics : MonoBehaviour
{
    public CameraSukugaCuts Cam;
    public Unity.Cinemachine.CinemachineImpulseSource Jump;
    public Unity.Cinemachine.CinemachineImpulseSource Land;
    public Unity.Cinemachine.CinemachineImpulseSource Rumble;
    private Unity.Cinemachine.CinemachineBasicMultiChannelPerlin perlinNoise;

    void Start()
    {
        perlinNoise = Cam.virtualCamera.GetCinemachineComponent<Unity.Cinemachine.CinemachineBasicMultiChannelPerlin>();
    }

    bool IsCameraShaking()
    {
        if (perlinNoise == null) return false;

        return perlinNoise.AmplitudeGain > 0f || perlinNoise.FrequencyGain > 0f;
    }

    public void JumpShake(float sha)
    {
       
        if (Cam == null || Jump == null)
        {
            return;
        }

        Cam.CameraShake(Jump, sha);
    }

    public void RumbleShake(float sha)
    {

        if (IsCameraShaking()) return;


        if (Cam == null || Land == null)
        {
            return;
        }

        Cam.CameraShake(Rumble, sha);
    }
    public void LandShake(float sha)
    {

        if (Cam == null || Land == null)
        {
            return;
        }

        Cam.CameraShake(Land, sha);
    }
}
