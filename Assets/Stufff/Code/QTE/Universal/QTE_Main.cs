using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class QTE_Main : MonoBehaviour
{
    public bool Started;
    public KeyCode[] KeyCodes;
    public GameObject[] KeysUI;
    public ClickerManagerQTE ClickerManagerQTE;
    public bool ForceTimed;
    public float Duration;
    public float CurrentDuration;
    public bool WinQTE;
    public bool finished;
    public AudioSource AudioP;
    public AudioClip QTEButtonPOP;
    public AudioClip Fail;
    public Slider Slider;
    public TimeManager TimeManager;
    public Volume GraphicsSloMo;
    public float SloMoSpeed;

    /// remembner arjun you gotta remeber that you can only use this script by starting the
    /// QTE by reference
    public IEnumerator QTE()
    {
        if (Started) yield break;
        Started = true;
        Debug.Log("Started QTE");
        CurrentDuration = 0;
        finished = false;
        WinQTE = false;

        if (KeyCodes == null || KeyCodes.Length == 0)
        {
            Debug.LogError("QTE has no KeyCodes assigned on " + gameObject.name);
            WinQTE = true;
            finished = true;
            Started = false;
            yield break;
        }

        int index = 0;
        List<KeyCode> playerInput = new List<KeyCode>();

        KeyCode[] qteSequence = KeyCodes;
        int keyCount = Mathf.Min(KeysUI.Length, qteSequence.Length);

        for (int i = 0; i < keyCount; i++)
        {
            yield return new WaitForSecondsRealtime(0.01f);

            if (AudioP != null && QTEButtonPOP != null) AudioP.PlayOneShot(QTEButtonPOP);

            KeysUI[i].SetActive(true);

            Animator anim = KeysUI[i].GetComponent<Animator>();
            if (anim != null) anim.CrossFade("Keynorm", 0, 0);

            TextMeshProUGUI text = KeysUI[i].GetComponentInChildren<TextMeshProUGUI>(true);
            if (text != null)
            {
                text.gameObject.SetActive(true);
                text.text = qteSequence[i].ToString();
            }
        }

        while (CurrentDuration <= Duration)
        {
            CurrentDuration += Time.unscaledDeltaTime;

            if (Input.GetKeyDown(qteSequence[index]))
            {
                playerInput.Add(qteSequence[index]);

                Animator anim = KeysUI[index].GetComponent<Animator>();
                TextMeshProUGUI text =
                    KeysUI[index].GetComponentInChildren<TextMeshProUGUI>(true);

                if (text != null) text.gameObject.SetActive(false);
                if (anim != null) anim.CrossFade("KeyCrackFX", 0, 0);

                if (AudioP != null && ClickerManagerQTE != null)
                    AudioP.PlayOneShot(ClickerManagerQTE.ClickSFX());

                index++;
                Debug.Log("Correct key, index now " + index + " / " + keyCount);
            }
            else if (Input.anyKeyDown)
            {
                if (AudioP != null && Fail != null) AudioP.PlayOneShot(Fail);
                Debug.Log("QTE FAILED: wrong key");
                WinQTE = false;
                finished = true;
                Started = false;
                yield break;
            }

            if (Slider != null)
            {
                Slider.value = Mathf.Lerp(
                    100f,
                    0f,
                    CurrentDuration / Duration
                );
            }

            if (index >= keyCount)
            {
                Debug.Log("QTE WON");
                WinQTE = true;
                finished = true;
                Started = false;
                yield break;
            }

            yield return null;
        }

        if (AudioP != null && Fail != null) AudioP.PlayOneShot(Fail);
        Debug.Log("QTE FAILED: timeout");
        WinQTE = false;
        finished = true;
        Started = false;
    }

    public IEnumerator SloMoSetUp()
    {
        TimeManager.SloMO();
        while (!finished) 
        {
            GraphicsSloMo.blendDistance += 1 * Time.fixedUnscaledDeltaTime;
            yield return null;
        }
        while (GraphicsSloMo.blendDistance < 0)
        {
            GraphicsSloMo.blendDistance -= 6 * Time.fixedUnscaledDeltaTime;
            yield return null;
        }
        yield break;
    }
}
