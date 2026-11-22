using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class QTE_Main : MonoBehaviour
{
    [Header("Pattern Type")]
    [System.NonSerialized] public bool Started;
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
    public GameObject[] ActivateObjectsOnQTESucess;
    public GameObject[] DeactivateObjectsOnQTESucess;
    public float DelayBeforeEnd;

    [Header("Spam Type")]
    public bool Spam;
    public int MaxSpams;
    public AudioClip SpamAudio;
    public bool PitchWanted;
    public bool PitchMinToMax;
    public int CurrentSpams;
    public string Anim; // YO ARCX this is a ANIM BOOOOOOLLLLLLLL ZEHAHAHAHAH
    public Animator Animator;
    public float delayforPause;
    public bool SpamWin;
    public KeyCode SpamKey;
    public float delayPress;
    public float LastPress;
    public int PunishMentDecrease;
    public string VictoryAnim;
    public string pressAnim;
    public Animator KeyboardAnim;
    public string KeyBreakAnim;
    public AudioSource KeyBoardAudioP;
    private void Awake()
    {
        Started = false;
        finished = false;
        WinQTE = false;
        CurrentDuration = 0;
    }


    public void Update()
    {
        if(!Spam) return;
        if(CurrentSpams <= 0)
        {
            CurrentSpams = 0;
        }

        if (Input.GetKeyDown(SpamKey) && Time.time >= LastPress + delayPress)
        {
            if(KeyboardAnim != null)
            {
                KeyboardAnim.SetTrigger(pressAnim);
            }
            LastPress = Time.time;
            Animator.SetBool(Anim,true);
            if(KeyBoardAudioP != null)
            {
                KeyBoardAudioP.PlayOneShot(SpamAudio);
                if (PitchWanted)
                {
                    KeyBoardAudioP.pitch = UnityEngine.Random.Range(0.7f, 1.3f);
                }
                if (PitchMinToMax)
                {
                    KeyBoardAudioP.pitch += 0.1f;
                }
            }
            CurrentSpams++;
        }
       
        if(!Input.GetKeyDown(SpamKey) && Time.time >= LastPress + delayforPause && Input.anyKeyDown || Time.time >= LastPress + DelayBeforeEnd && !Input.GetKeyDown(SpamKey))
        {
            Animator.SetBool(Anim, false);
            CurrentSpams -= PunishMentDecrease;
            if(KeyBoardAudioP != null)
            {
                KeyBoardAudioP.pitch -= 0.1f;
                if(KeyBoardAudioP.pitch < 0.93f)
                {
                    KeyBoardAudioP.pitch = 0.93f;
                }
            }
            //LastPress = Time.time;

        }

        if (CurrentSpams < MaxSpams) return;

        if(VictoryAnim != "" && VictoryAnim != " ")
        {
            Animator.SetTrigger(VictoryAnim);
            if(KeyBreakAnim != "" && KeyBreakAnim != " ")
            {
                KeyboardAnim.CrossFade(KeyBreakAnim, 0, 0);
            }
            SpamWin = true;
            Spam = false;
        }



    }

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
                yield return new WaitForSecondsRealtime(DelayBeforeEnd);
                if(ActivateObjectsOnQTESucess.Length > 0)
                {
                    for (int i = 0; i < ActivateObjectsOnQTESucess.Length; i++)
                    {
                        ActivateObjectsOnQTESucess[i].gameObject.SetActive(true);
                    }
                }
                if (DeactivateObjectsOnQTESucess.Length > 0)
                {
                    for (int i = 0; i < DeactivateObjectsOnQTESucess.Length; i++)
                    {
                        DeactivateObjectsOnQTESucess[i].gameObject.SetActive(false);
                    }
                }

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
        Debug.Log("SloMo Set");
        if (TimeManager != null) TimeManager.SloMO();
        if (GraphicsSloMo == null) yield break;
        GraphicsSloMo.gameObject.SetActive(true);
        while (!finished) 
        {
            GraphicsSloMo.weight += 15 * Time.fixedUnscaledDeltaTime;
            yield return null;

        }
        Debug.Log("Zehahah");
        while (GraphicsSloMo.weight > 0)
        {
            GraphicsSloMo.weight -= 7 * Time.fixedUnscaledDeltaTime;
            yield return null;
        }
        yield break;
    }
}
