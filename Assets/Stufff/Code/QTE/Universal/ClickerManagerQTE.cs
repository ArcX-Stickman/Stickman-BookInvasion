using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickerManagerQTE : MonoBehaviour
{
    public AudioClip[] SFX;



    public AudioClip ClickSFX()
    {
        // Empty SFX list used to throw IndexOutOfRange and kill the whole QTE
        if (SFX == null || SFX.Length == 0) return null;
        return SFX[UnityEngine.Random.Range(0, SFX.Length)];

    }
}
