
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EmbryCloseUpLink : MonoBehaviour
{

    public StickCloseUpSuk StickCloseUpSuk;
    public AudioSource AudioP;
    public AudioClip SFX;
    public EmbrySukugaCut EmbrySukugaCut;
    public int HP;
    [SerializeField]private float IFram = 0.08f;
    private float IFramLast;
    public float CamShake;
    public CameraSukugaCuts CameraSukugaCuts;
    public float Hitstop;
    public GameObject PlayerDamageFX;
    public GameObject EnemyDamageFX;
    public Transform EnemyDMG_FX_POS;
    public Transform PLayerDMG_FX_;
    public AudioClip Miss;
    public int MaxPunches;
    public float Zoom;
    private float OG_CAMSIZE;

    public Transform Targ;


    public Animator Anim;

    // AI
    public bool FirstPhaseAI;
    public int Punches;
    public float TimeForNoPunch;
    public AudioClip StaggerSFX;


    //Movement stuff
    public float TimePlayerFarEnemy;
    public float MinDisMove;
    public float DisMove;
    public float MoveSpeed;
    public AudioSource FootSteps;
    public AudioClip KickSmashPLayer;
    public Transform CamFinisher;
    public Transform CamStaggerAnim;


    public Transform EmbryHandPoint;
    public Transform StickHandPoint;
    public Vector3 MidPoint;

    // Start is called before the first frame update
    void Start()
    {
        HP = EmbrySukugaCut.HP;
        OG_CAMSIZE = CameraSukugaCuts.virtualCamera.m_Lens.FieldOfView;
    }

    private void OnEnable()
    {
        HP = EmbrySukugaCut.HP;
        OG_CAMSIZE = CameraSukugaCuts.virtualCamera.m_Lens.FieldOfView;
    }

    private bool FightFin;
    public bool BroCooked;
    // Update is called once per frame
    private bool IframeFinInitial;
    void Update()
    {
        if(StickCloseUpSuk.In_IFrame)
        {
            if (IframeFinInitial)
            {
                return;
            }
            Anim.CrossFade("EmbryIFRAMESTILL",0,0);
            IframeFinInitial = true;
            return;
        }
        if (StickCloseUpSuk.HeavyPunchActive && !AlrDidPunchAnimCam)
        {
            Cam.Targ = CamStaggerAnim.transform;
            AlrDidPunchAnimCam = true;
        }
        if (AlrDidPunchAnimCam && !StickCloseUpSuk.HeavyPunchActive && Punches < MaxPunches)
        {
            Cam.Targ = CamStaggerAnim.transform;
            AlrDidPunchAnimCam = false;
        }

        if (Punches >= MaxPunches)
        {
            StickCloseUpSuk.QuitScriptAfterFInisher = true;

            if ( !StickCloseUpSuk.IFrame && StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy && Time.time >= IFram + IFramLast)
            {
                if (BroCooked)
                {
                    return;
                }
                FightFin = true;
                StickCloseUpSuk.FinisherKickNeeded = true;
                
            }
            if (StickCloseUpSuk.FinisherKickNeeded && StickCloseUpSuk.ExtraAnimKeyForStuffIDk && !confusedStarted)
            {
                confusedStarted = true;
                if (BroCooked)
                {
                    return;
                }
                Debug.Log("Lowk Confuzzled");
                Anim.SetBool("Confused", true);
                Cam.Targ = CamFinisher.transform;

                Anim.CrossFade("Confused", 0, 0);
            }
            if(FightFin && StickCloseUpSuk.InPunch && StickCloseUpSuk.FinisherKickNeeded == true && StickCloseUpSuk.FinisherKicky && StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy)
            {
                StickCloseUpSuk.Speed = 0;
                StickCloseUpSuk.OGSpeed = 0;
                if(BroCooked)
                {
                    return ;
                }
                IFramLast = Time.time;

                StartCoroutine(ShakeExgaerate(2, 1.2f));
                //StartCoroutine(CameraSukugaCuts.Zoom(Zoom-2.5f, true, GapForCamZoom, StickCloseUpSuk.transform, true));


                AudioP.pitch = UnityEngine.Random.Range(0.9f, 1.3f);
                Punches += 1;
                AudioP.PlayOneShot(KickSmashPLayer);
                GameObject FX = Instantiate(ParryFX, EnemyDMG_FX_POS.position, Quaternion.identity);

                Anim.CrossFade("Finished", 0, 0);
                BroCooked = true;
            }

           


        }

        if(FightFin) return;
        EmbrySukugaCut.HP = HP;

        if (!StickCloseUpSuk.Attack) hitThisSwing = false;

        if (StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy && StickCloseUpSuk.Attack && !hitThisSwing)
        {
            hitThisSwing = true;
            PunchSFX();
        }

        if (FirstPhaseAI)
        {
            FirstPhase();

            if(StickCloseUpSuk.isMovingSum)
            {

                StartCoroutine(CameraSukugaCuts.SwitchTargets(transform));
            }
        }

       

        DisMove = Vector2.Distance(transform.position, StickCloseUpSuk.transform.position);

        if(DisMove > MinDisMove)
        {
            TimePlayerFarEnemy += Time.deltaTime;
        }
        else
        {
            TimePlayerFarEnemy = 0;
        }



        if(TimePlayerFarEnemy >= MaxTimeAFK)
        {
            MoveTowardsStick();
        }
        else
        {
            Anim.SetBool("Move", false);

        }

        //MidPoint = (EmbryHandPoint.position + StickHandPoint.position) / 2f;

    }
    private bool AlrDidPunchAnimCam;
    public float MaxTimeAFK;
    public void MoveTowardsStick()
    {
        if(DisMove > MinDisMove)
        {
            Vector3 FakeStick = new Vector3(StickCloseUpSuk.transform.position.x, transform.position.y, transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, FakeStick, MoveSpeed * Time.deltaTime);
            Anim.SetBool("Move", true);
        }
        else
        {
            Anim.SetBool("Move", false);

        }

    }
    private bool hitThisSwing;
    public float QuickDrawCD;
    private float LastQuickDraw;

    public float PuntCD;
    private float LastPunt;
    public void FirstPhase()
    {
        if(QuickDrawCD+ LastQuickDraw <= Time.time)
        {
            Anim.ResetTrigger("Hurt");

            Anim.SetTrigger("QuickDraw");
            LastQuickDraw = Time.time;
        }
        if(Punches >= 3 && StickCloseUpSuk.Attack && StickCloseUpSuk.MinDisEnemy >= StickCloseUpSuk.DisEnemy)
        {
            StartCoroutine(PuntCor());
            LastPunt = Time.time;
        }
    }
    private bool PuntCorRunning;
    private IEnumerator PuntCor()
    {
        // ts line ->             LastQuickDraw = Time.time;     i added it to not interfere with punt i dont want this as combo attack


        LastQuickDraw = Time.time;

        if (PuntCorRunning)
        {
            yield break;
        }
        PuntCorRunning =true;
        while (StickCloseUpSuk.Attack)
        {
            yield return null;
        }
        LastQuickDraw = Time.time;
        Anim.ResetTrigger("Hurt");

        Anim.SetTrigger("Punt");
        LastPunt = Time.time;
        PuntCorRunning = false;
        yield break;

    }
    public void PuntAttack()
    {

       
        if ((StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy && !StickCloseUpSuk.InBackflip && StickCloseUpSuk.Grounded))
        {
           
            AudioP.PlayOneShot(SFX);
            int kickk = 40;
            StickCloseUpSuk.Health = Mathf.Max(StickCloseUpSuk.Health - kickk, 1);
            ShakeCam(CamShake * 1.4f, true);
            CameraSukugaCuts cameraSukugaCuts = CameraSukugaCuts;
            if (cameraSukugaCuts != null)
            {
                /// cameraSukugaCuts.ZoomAnim(Zoom);
                StartCoroutine(CameraSukugaCuts.Zoom(Zoom, true, GapForCamZoom, StickCloseUpSuk.transform, true));

            }

        }
        else if (StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy + 6 && !StickCloseUpSuk.InBackflip && !StickCloseUpSuk.Grounded && StickCloseUpSuk.StickAnim.GetBool("Jump"))
        {

            AudioP.PlayOneShot(Miss);
            ShakeCam(CamShake * 2.3f, true);

            CameraSukugaCuts cameraSukugaCuts = CameraSukugaCuts;
            if (cameraSukugaCuts != null)
            {
                /// cameraSukugaCuts.ZoomAnim(Zoom);
                StartCoroutine(CameraSukugaCuts.Zoom(Zoom, true, GapForCamZoom, StickCloseUpSuk.transform, true));

            }

        }
    }


    // public Transform HandPosStick;
    public float VelocityShakeCam;
   
    
   
    public void PunchSFX()
    {
        if (!StickCloseUpSuk.IFrame && StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy && Time.time >= IFram + IFramLast)
        {

            IFramLast = Time.time;
            AudioP.pitch = UnityEngine.Random.Range(0.9f, 1.3f);

            Punches += 1;
            if (Punches + 1 >= MaxPunches)
            {
                StickCloseUpSuk.NextShallBeHold();

            }
            AudioClip rnd = StickCloseUpSuk.PunchHit[UnityEngine.Random.Range(0, StickCloseUpSuk.PunchHit.Length)];
            AudioP.PlayOneShot(rnd);



            if (StickCloseUpSuk.Attack)
            {

                if (Punches >= MaxPunches && StickCloseUpSuk.HeavyPunchActive)
                {
                    HP -= 1;
                    GameObject FX1 = Instantiate(ParryFX, EnemyDMG_FX_POS.position, Quaternion.identity);
                    AudioP.PlayOneShot(StaggerSFX);
                    Anim.CrossFade("EmbryPunchStaggerBreak", 0, 0);
                    StickCloseUpSuk.ClearHold();
                    GameObject FX = Instantiate(EnemyDamageFX, EnemyDMG_FX_POS.position, Quaternion.identity);
                    StickCloseUpSuk.CallNoCanPunch(TimeForNoPunch);

                    //StartCoroutine(CameraSukugaCuts.Zoom(45, true, GapForCamZoom * 1.2f, GetComponent<CinemachineImpulseSource>(), CamShake));
                    AudioP.PlayOneShot(StaggerSFX);

                    StartCoroutine(ShakeExgaerate(3, 1.2f));
                    Cam.Targ = Cam.OGTarg.transform;


                }
                else
                {
                    HP -= 1;
                    Anim.SetTrigger("Hurt");
                    GameObject FX = Instantiate(EnemyDamageFX, EnemyDMG_FX_POS.position, Quaternion.identity);


                    StartCoroutine(CameraSukugaCuts.Zoom(45, true, GapForCamZoom * 1.2f, GetComponent<Unity.Cinemachine.CinemachineImpulseSource>(), CamShake));


                    ShakeCam(CamShake);
                }
                

            }

            // Vector2 trans = new Vector2((EmbryAim.position.x + StickAim.transform.position.x / 2), (EmbryAim.position.y + StickAim.transform.position.y / 2));

            // GameObject FX = Instantiate(RadFX.gameObject, EmbryAim.position, Quaternion.identity);

        }

    }

    public IEnumerator ShakeExgaerate(float time, float intnsity)
    {
    
        float curTi = 0;
        while (curTi <= time)
        {
            curTi += 1;
            ShakeCam(CamShake * intnsity);
            yield return new WaitForSecondsRealtime(0.001f);
            yield return null;
        }
        yield break;
    }

    private bool confusedStarted;
    public AnimationClip[] AnimCLipsHurtStick;

    public void StickHurtAnimPLay(int i)
    {
        if (CheckForParry())
        {
            return;
        }
        if(StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy && !StickCloseUpSuk.InBackflip && StickCloseUpSuk.Grounded && !CheckForParry())
        {
            GameObject FX = Instantiate(PlayerDamageFX, PLayerDMG_FX_.transform.position, Quaternion.identity);

            Debug.Log("Playing" + AnimCLipsHurtStick[i].name);
            StickCloseUpSuk.StickAnim.CrossFade(AnimCLipsHurtStick[i].name, 0, 0);

        }

        return;
    }

    
    public float GapForCamZoom;
    public AudioClip ParrySFX;
    public GameObject ParryFX;
    public Transform HandPointMidPoint;
    public void Parried()
    {
        // yo thats so coool
        Debug.Log("He parried!!!");
        StickCloseUpSuk.Stamina += 5.7f; // idk i though this number looked cool
        StickCloseUpSuk.Health += 4.5f;

        GameObject FX = Instantiate(ParryFX, EnemyDMG_FX_POS.position, Quaternion.identity);

        AudioP.PlayOneShot(ParrySFX);
        TimeScale_MOD Mod = FindAnyObjectByType<TimeScale_MOD>();
        ShakeCam(CamShake);
        Mod.SloMO(1,0.2f);
        //Punches += 2;
        return;


    }

    public void Attack(float DMG)
    {
       
        if((StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy && !StickCloseUpSuk.InBackflip  && StickCloseUpSuk.Grounded))
        {
            if (CheckForParry())
            {
                Parried();
                return;
            }
            AudioP.PlayOneShot(SFX);
            StickCloseUpSuk.Health -= DMG;
            ShakeCam(CamShake * 1.4f, true);
            CameraSukugaCuts cameraSukugaCuts = CameraSukugaCuts;
            if (cameraSukugaCuts != null)
            {
               /// cameraSukugaCuts.ZoomAnim(Zoom);
                StartCoroutine(CameraSukugaCuts.Zoom(Zoom,true, GapForCamZoom, StickCloseUpSuk.transform, true));

            }

        }
        else if(StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy + 6 && !StickCloseUpSuk.InBackflip && !StickCloseUpSuk.Grounded && StickCloseUpSuk.StickAnim.GetBool("Jump"))
        {
            // if player is jumping make it cool 
            AudioP.PlayOneShot(Miss);
            ShakeCam(CamShake * 2.3f, true);

            CameraSukugaCuts cameraSukugaCuts = CameraSukugaCuts;
            if (cameraSukugaCuts != null)
            {
                /// cameraSukugaCuts.ZoomAnim(Zoom);
                StartCoroutine(CameraSukugaCuts.Zoom(Zoom, true, GapForCamZoom, StickCloseUpSuk.transform, true));

            }

        }
    }

    public void Attack_HURT(string name)
    {
        // exact frame in animation when attack hits
        if (CheckForParry())
        {
            Parried();
            return;
        }

        // make sure its liteeraly same frame as dmg frame
        if ((StickCloseUpSuk.DisEnemy <= StickCloseUpSuk.MinDisEnemy && !StickCloseUpSuk.InBackflip) && !CheckForParry())
        {
            StickCloseUpSuk.StickAnim.CrossFade(name, 0, 0);

        }
    }

    public void AttackWhoosh()
    {
        AudioP.pitch = UnityEngine.Random.Range(0.9f, 1.3f);


        AudioClip rnd = StickCloseUpSuk.PunchWhooshes[UnityEngine.Random.Range(0, StickCloseUpSuk.PunchWhooshes.Length)];
        AudioP.PlayOneShot(rnd);
    }

    public void ShakeCam()
    {
       // CinemachineImpulseManager.Instance.IgnoreTimeScale = true;
        GetComponent<Unity.Cinemachine.CinemachineImpulseSource>().GenerateImpulse(CamShake);
        //CameraSukugaCuts CSC = FindAnyObjectByType<CameraSukugaCuts>();
       // CameraSukugaCuts.CameraShake(gameObject.GetComponent<CinemachineImpulseSource>(), CamShake);
    }
    public void ShakeCam(float s)
    {
        // CinemachineImpulseManager.Instance.IgnoreTimeScale = true;
       
        GetComponent<Unity.Cinemachine.CinemachineImpulseSource>().GenerateImpulse(s);
    }


    public void ShakeCam(float s, bool hitsto)
    {
        // CinemachineImpulseManager.Instance.IgnoreTimeScale = true;
        if (Hitstop > 0)
        {
            TimeScale_MOD Mod = FindAnyObjectByType<TimeScale_MOD>();

            if (Mod != null)
            {
                Mod.Stop(Hitstop, 0.1f);
            }
        }

        GetComponent<Unity.Cinemachine.CinemachineImpulseSource>().GenerateImpulse(s);
    }


    private float parryWindow = 0.2f;

    public bool CheckForParry()
    {
        float sincePress = Time.time - StickCloseUpSuk.LastPunchTimePressed;
        return sincePress <= parryWindow && !StickCloseUpSuk.isSpamming && DisMove <= 82.47009f; /// got this numebr from copy paste in game
    }


    public CameraSukugaCuts Cam;
    public bool Flip;
    public void DiretionCamShake(float HoriShake)
    {
        CameraSukugaCuts CS = Cam;
        StartCoroutine(CS.ShakeCamDirection(HoriShake, 0.2f, transform, Flip));
    }
}
