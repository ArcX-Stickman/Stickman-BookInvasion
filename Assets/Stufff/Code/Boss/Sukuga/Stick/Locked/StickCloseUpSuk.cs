
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StickCloseUpSuk : MonoBehaviour
{
   [Header("vars")]
    public StickCinematicVer_BossFight StickSUK_OG;
    public Rigidbody2D rb;
    public float Speed;
    public float JumpForce;
    public bool Grounded;
    public LayerMask WhatsGround;
    public Animator StickAnim;
    private float horizontalInput;
    public GameObject Enemy;
    public float MinDisEnemy;
    public float DisEnemy;
    public AudioSource FootSteps;
    public bool Jumping;

    public float MeleeCD;
    public float LastMelee;
    public AudioClip[] PunchWhooshes;
    public AudioClip[] PunchMiss;
    public AudioClip[] PunchHit;
    public AudioClip StaminaOut;
    public bool inPunchVoidAnim;
    public LayerMask WhatsTheBookLayer;
    public float RayDistance;
    public AudioSource PunchAudioP;
    public bool Attack;

    public bool RequireFirstPunchDone;
    private bool FirstPunDone;
    public bool InPunch;

    public bool PunchA;
    public bool KickA;

    public float Stamina;
    [SerializeField] private float MaxStamina;
    [SerializeField] private float StaminaIncreaseRate;

    public float Health;


    public Slider HealthSlider;
    public Slider StaminaSlider;
    private bool StaminaPaused;

    public float MinStaminaForMelee;
    public float StaminaRecovery;

    public AudioClip BackFlipSFX;
    public float LastBackflipTime;
    public float BackflipCD;
    public float BackFlipForce;
    public float BackFlipHorizontalForce;
    public AudioClip JumpSfx;
    public AudioSource Footsteps;

    public bool CanJump;
    public float LastJump;

    public float OGSpeed;

    [SerializeField] private Unity.Cinemachine.CinemachineImpulseSource CinemachineImpulseSource;
    [SerializeField] private ContinousShakeCam ShakeCamManager;
    public CameraShakeBasics Basics;
    public bool ShakeCamOnMove;
    public float ShakeCamIntesity;

    public bool IFrame;


    public bool AnimForBackflipKey; // make anim forced backflip when back when animation plays after duck thats when player backflips


    // I frame stuff
    public GameObject IFrameBG;
    public bool In_IFrame;
    public GameObject IFrameVideo;


    void Start()
    {
        OGSpeed = Speed;

        Time.timeScale = 1;
        Time.fixedDeltaTime = 0.02f;

        // Stats Set-up
        CanJump = true;
        // Stamina
        MaxStamina = Stamina;
        StaminaSlider.maxValue = MaxStamina;

        // Health
        HealthSlider.maxValue = StickSUK_OG.Health;



       

    }
    public void NOMoreIFrame()
    {
        In_IFrame = false;
    }
    public void IFrameManageBG()
    {
        //IFrameBG.gameObject.SetActive(true);
        In_IFrame = true;


    }

    public void TurnOnIFrameVideo()
    {
        In_IFrame = true;
        IFrameVideo.gameObject.SetActive(true );
    }

    private void OnEnable()
    {
        if(MaxStamina > 0)
        {
            Stamina = MaxStamina;
        }
        StaminaUpdate();
    }


    void Update()
    {
        if (isMovingSum) return;
        HealthUpdate();
        RunImportantCrap();
        InputManager();
        AnimForJump();
        StaminaUpdate();
        DisEnemy = Vector2.Distance(transform.position, Enemy.gameObject.transform.position);

    }

    private float TimeGrounded;
    public void FixedUpdate()
    {
        if (Grounded )
        {
            TimeGrounded += Time.deltaTime;
        }
        else
        {
            TimeGrounded = 0;
        }
    }

    public void AnimForJump()
    {
        // StickAnim.SetBool("Jump", !Grounded && !CheckIfGrounded());
        if (Grounded)
        {
            Jumping = false;
            if (TimeGrounded >= 0.001f && StickAnim.GetBool("Jump"))
            {
                StickAnim.SetBool("Jump", false);

            }
        }
        
        //if(!Grounded && StickAnim.GetBool("Jump") && coyoteTime !=  coyoteTimeCounter)
        //{
        //    Jumping = true;

        //}


    }

    public void StaminaUpdate()
    {
        if (RunningPausedStam || StaminaPaused) return;  // woah that stamina is paused, YOOOO THATS BADDDD AAAAAAAAAAAAAAAAAAAAHHHH!!!!!!!

        float stamIn = StaminaIncreaseRate;

        if (Stamina < MaxStamina / 3)
        {
            stamIn -= 2.5f; // prevent da spammingggg
        }
        else if (Stamina < MaxStamina / 2)
        {
            stamIn -= 0.5f;
        }
        else
        {
            stamIn = StaminaIncreaseRate;
        }


        if (Stamina < MaxStamina)
        {
            Stamina += stamIn * Time.deltaTime;
        }
        StaminaSlider.value = Stamina;
        StickSUK_OG.Stamina = Stamina;
    }

    public void HealthUpdate()
    {
        HealthSlider.value = Health;
        StickSUK_OG.Health = Health;


    }

    private bool RunningPausedStam;
    public IEnumerator PauseStamina(float t)
    {
        if (RunningPausedStam) yield break;
        RunningPausedStam = true;
        StaminaPaused = true;

        if (Stamina > 10)
        {
            t += 1;
        }
        else if (Stamina < MaxStamina / 3)
        {
            t += 0.5f;
        }


        yield return new WaitForSecondsRealtime(t);
        RunningPausedStam = false;

        StaminaPaused = false;

        yield break;
    }

    public float TimePressedPunch;
    public float TimeExpectedNextPunch;
    public float LastPunchTimePressed;
    public bool isSpamming;
    public void InputManager()
    {
        if (Input.GetKeyDown(KeyCode.Space) && CanJump && Grounded && CheckIfGrounded())
        {
            LastJump = Time.time;
            Jumping = true;
            Jump();
        }


        if (Input.GetButtonDown("Fire2") && Time.time >= MeleeCD + LastMelee)
        {
            float SpamChecker = Time.time;
            if(SpamChecker < TimeExpectedNextPunch)
            {
                isSpamming = true;
            }
            else
            {
                isSpamming = false;
            }
            LastMelee = Time.time;
            LastPunchTimePressed = Time.time;
            TimeExpectedNextPunch = LastPunchTimePressed + 0.5f; // i do this to check spam detecgtion
            if (!StickAnim.GetBool("Spam"))
            {
                Punch();

            }
            else
            {
                Spammer();
            }
        }
        else if (Input.GetButtonDown("Fire2"))
        {
            LastPunchTimePressed = Time.time;
            TimeExpectedNextPunch = Time.time + MeleeCD;

        }

        if (Input.GetKeyDown(KeyCode.Q) && Grounded && !InBackflip && Stamina >= 8 || Input.GetKeyDown(KeyCode.Q) && !Grounded && !InBackflip && Stamina >= 8)
        {
            if (BackflipCD + LastBackflipTime <= Time.time)
            {
                LastBackflipTime = Time.time;
                InBackflip = true;
                StartCoroutine(Backflip());
            }

        }
        else if (Stamina <= 6 && Input.GetKeyDown(KeyCode.Q))
        {
            PunchAudioP.PlayOneShot(StaminaOut);
        }
    }

    public bool HeldPunchATKBool;

    public void HeldBOOlTRue_ANIMBOOL()
    {
        HeldPunchATKBool = true;
    }

    private void Spammer()
    {

        if (HoldPunchFromShallBeHoldWhatIsthisNAMEEEE || FinisherKickNeeded)
        {
            Punch();
            return;
        }
        if (StaminaSlider.gameObject.activeSelf)
        {
            StaminaSlider.gameObject.SetActive(false);
            HealthSlider.gameObject.SetActive(false);
        }

        MeleeCD = 0.2f;
        Stamina = 30;
        // skibi stuff go here
        bool DontMakeMoreIndexxGrr = false;

        inPunchVoidAnim = true;

        if (EnemyClose())
        {
            PunchWhoosh_NonMiss_SFX();
        }
        else
        {
            PunchMiss_SFX();
        }


        switch (punchIndex)
        {

            case 0:
                StickAnim.CrossFade("PUNCH1HOLD", 1, 0);
                PunchA = true;
                break;

            case 1:
                StickAnim.CrossFade("PUNCH2HOLD", 0, 0);
                PunchA = true;
                break;

            default:
                StickAnim.CrossFade("Punch", 0, 0);
                PunchA = true;
                break;
        }


        if (!DontMakeMoreIndexxGrr)
        {
            DontMakeMoreIndexxGrr = true;

            punchIndex += 1;

        }

        if (punchIndex > 2)
            punchIndex = 0;
        inPunchVoidAnim = false;
        return;
    }

    public void InPunchAnimKey()
    {
        InPunch = true;
    }

    public void InPunchAnimKeyFalse()
    {
        InPunch = false;
    }
    public bool ExtraAnimKeyForStuffIDk;

    public void ExtraAnimBOOOOOOOOOLLLL()
    {
        ExtraAnimKeyForStuffIDk = true;
    }
    private bool CheckIfGrounded()
    {

        float extraHeight = 1.3f;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, GetComponent<BoxCollider2D>().bounds.extents.y + extraHeight, WhatsGround);
        Debug.DrawRay(transform.position, Vector2.down * (GetComponent<BoxCollider2D>().bounds.extents.y + extraHeight), Color.red);
        //if (hit.collider != null)
        //{
        //    StickAnim.SetBool("Jump", false);
        //}

        return hit.collider != null;
    }

    public void RunImportantCrap()
    {
        Move();
        CheckIfGrounded();
        DirectionCrap();
    }

    [SerializeField] private bool NoNeedDirectionCrap;
    private void DirectionCrap()
    {
        if (!NoNeedDirectionCrap)
        {
            if (Enemy.transform.localScale.x > 0)
            {
                transform.localScale = Vector3.one;

            }
            else if (Enemy.transform.localScale.x <= 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);

            }
        }


    }

    public bool FinisherKicky;
    public bool QuitScriptAfterFInisher;
    public void KickFinisher()
    {
        FinisherKicky = true;
        if(QuitScriptAfterFInisher)
        {
            this.enabled = false;
        }
    }


    public int punchIndex;
    public void Punch()
    {
        // put stuff for prediticing enemy
      
        if (Grounded && !FinisherKickNeeded)
        {
            PunchAnim();
        }
        if (FinisherKickNeeded) 
        {
            StickAnim.CrossFade("KickFinisherVer", 0, 0);
            FinisherKickNeeded = false;
        }


    }

    public bool FinisherKickNeeded;

    public float RumbleA;
    public void Move()
    {

        horizontalInput = Input.GetAxis("Horizontal");
        float horizontalInputT = Input.GetAxis("Horizontal");
        StickAnim.SetBool("Move", horizontalInput != 0);
        if (rb.linearVelocity != (Vector2.zero) && CheckIfGrounded() || rb.linearVelocity != Vector2.zero && Grounded)
        {
            if (Basics != null && ShakeCamOnMove)
            {
                Basics.RumbleShake(RumbleA);
            }
            Footsteps.enabled = true;
        }
        else
        {
            Footsteps.enabled = false;
        }

        rb.linearVelocity = new Vector2(horizontalInput * Speed, rb.linearVelocity.y);

        if (horizontalInputT > 0.01)
        {

            transform.localScale = Vector3.one;

        }
        else if (horizontalInputT < -0.01)
        {
            transform.localScale = new Vector3(-1, 1, 1);

        }



        float dir = Mathf.Sign(horizontalInput);

        if (horizontalInput != 0 && dir != lastDirection)
        {
            StopCoroutine(Acceleration());
            inAcc = false;
            lastDirection = dir;
        }


    }
    private float lastDirection;
    private bool inAcc;
    public float accelGain;
    public IEnumerator Acceleration()
    {
        if (rb.linearVelocity == Vector2.zero)
        {
            yield return null;
        }
        Speed = OGSpeed / 3f;

        while (Speed < OGSpeed)
        {
            if (rb.linearVelocity == Vector2.zero)
            {
                yield return null;
            }

            if (rb.linearVelocity != Vector2.zero)
            {
                Speed = Mathf.MoveTowards(Speed, OGSpeed, accelGain * Time.deltaTime);
            }


            yield return null;
        }

        while (Mathf.Abs(horizontalInput) > 0.01f)
            yield return null;

        Speed = OGSpeed;
        inAcc = false;
    }


    public AudioClip GroundImpact;
    public void GroundedSFX()
    {
        if (Grounded || CheckIfGrounded())
        {
            PunchAudioP.PlayOneShot(GroundImpact);

        }
    }

    public void Jump()
    {
        Grounded = false;
        TimeGrounded = 0f;
        Jumping = true;

        StickAnim.SetBool("Ground", false);
        StickAnim.SetBool("Jump", true);

        PunchAudioP.pitch = Random.Range(0.7f, 1.0f);
        Stamina -= 3;
        PunchAudioP.PlayOneShot(JumpSfx);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpForce);
        StartCoroutine(WaitForGroundedSFX());
    }


    private IEnumerator WaitForGroundedSFX()
    {
        // Wait until the ground ray no longer detects the floor.
        yield return new WaitUntil(() => !CheckIfGrounded());

        // Wait for actual ground contact.
        yield return new WaitUntil(() => Grounded);

        PunchAudioP.PlayOneShot(GroundImpact);
    }

    public void AnimFirstPunchDone()
    {
        FirstPunDone = true;
    }

    public bool ForceSoundPunch_WHOOSH;
    public void PunchAnim()
    {
        if (IFrame) return;
        if (RequireFirstPunchDone && !FirstPunDone) return;
        if (InPunch) return;
        if (inPunchVoidAnim) return;




        bool KickAnim = (StickAnim.GetCurrentAnimatorStateInfo(0).IsName("Kick"));
        bool DontMakeMoreIndexxGrr = false;

        inPunchVoidAnim = true;

        if (EnemyClose())
        {
            PunchWhoosh_NonMiss_SFX();
        }
        else
        {
            PunchMiss_SFX();
        }


        if (HoldPunchFromShallBeHoldWhatIsthisNAMEEEE && Grounded && Stamina >= MinStaminaForMelee)
        {
            Debug.Log("yup Namee");
            StickAnim.CrossFade("PunchHoldWithAtkBool_STICK_SUK", 0, 0);
            PunchA = true;
            HeavyPunchActive = true;
            inPunchVoidAnim = false;
            return;
        }

        if (Grounded && !KickAnim && Stamina >= MinStaminaForMelee)
        {
            switch (punchIndex)
            {



                case 0:
                    StickAnim.CrossFade("Punch", 1, 0);
                    PunchA = true;
                    break;

                case 1:
                    StickAnim.CrossFade("Punch2", 0, 0);
                    PunchA = true;
                    break;

                case 2:
                    StickAnim.CrossFade("Punch", 0, 0);
                    PunchA = true;
                    break;
                default:
                    StickAnim.CrossFade("Punch", 0, 0);
                    PunchA = true;
                    break;
            }

        }
        else if (Stamina < MinStaminaForMelee)
        {
            PunchAudioP.pitch = 1;
            PunchAudioP.PlayOneShot(StaminaOut);
        }


        if (!DontMakeMoreIndexxGrr)
        {
            DontMakeMoreIndexxGrr = true;

            punchIndex += 1;

        }

        if (punchIndex > 2)
            punchIndex = 0;
        inPunchVoidAnim = false;
        return;
    }

    public void DecreaseStamina()
    {
        Stamina -= MinStaminaForMelee;
    }

    public bool HeavyPunchActive;
    private void PunchMiss_SFX()
    {
        AudioClip rnd = PunchMiss[UnityEngine.Random.Range(0, PunchMiss.Length)];
        float pitch = UnityEngine.Random.Range(1, 1.3f);
        PunchAudioP.pitch = pitch;
        StartCoroutine(PunchAnimWhoosh(rnd));


    }

    private void PunchWhoosh_NonMiss_SFX()
    {
        AudioClip rnd = PunchWhooshes[UnityEngine.Random.Range(0, PunchWhooshes.Length)];
        float pitch = UnityEngine.Random.Range(1, 1.3f);
        PunchAudioP.pitch = pitch;
        StartCoroutine(PunchAnimWhoosh(rnd));
        if (ForceSoundPunch_WHOOSH)
        {

            PunchAudioP.PlayOneShot(rnd);
            PunchAnimKeyFrame = false;
        }

    }

    public IEnumerator PunchAnimWhoosh(AudioClip rnd)
    {
        while (!PunchAnimKeyFrame)
        {
            yield return null;
        }

        PunchAudioP.PlayOneShot(rnd);
        PunchAnimKeyFrame = false;
        yield break;

    }
    private bool PunchAnimKeyFrame;

    public void Animationkey_PunchSound()
    {
        PunchAnimKeyFrame = true;
    }


    private bool EnemyClose()  // since im kinda buns at this coding thing --- NOTE TO FUTURE SELF:  When adding min dis in Unity editor make sure it matches the enmey min dis for Punches or anything
    {


        if (DisEnemy <= MinDisEnemy)
        {
            return true;
        }

        return false;
    }

    public void AttackBool_ANIMKey(int T)
    {
        bool temp = false;
        if (T > 0)
        {
            temp = true;
        }
        Attack = temp;
        if (!temp)
        {
            PunchA = false;
            KickA = false;
            HeavyPunchActive = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            StickAnim.SetBool("Ground", true);
            Grounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            StickAnim.SetBool("Ground", false);

            Grounded = false;
        }
    }

    public bool InBackflip;
    private bool HoldPunchFromShallBeHoldWhatIsthisNAMEEEE;
    public void NextShallBeHold()
    {
        // basically a hold punch animtion used for staggers
        HoldPunchFromShallBeHoldWhatIsthisNAMEEEE = true;
        

    }

    public void ClearHold()
    {
        HoldPunchFromShallBeHoldWhatIsthisNAMEEEE = false;
    }

    public IEnumerator Backflip()
    {


        Stamina -= 5;
        StickAnim.SetBool("Backflip", true);

        if (AnimForBackflipKey) yield break;
        float horizontalMomentum = BackFlipHorizontalForce;


        if (CameraSukugaCuts.instance != null)
        {
            StartCoroutine(CameraSukugaCuts.instance.Zoom(73.5f, true, 0.6f));

        }

        PunchAudioP.pitch = Random.Range(0.7f, 1.5f);


        PunchAudioP.PlayOneShot(BackFlipSFX);
        LastBackflipTime = Time.time;
        InBackflip = true;
        if (transform.localScale.x > 0)
        {
            horizontalMomentum = horizontalMomentum * -1;
        }
        rb.linearVelocity = new Vector2(transform.localScale.x * ((horizontalMomentum)), BackFlipForce);
        float flipTime = 0.5f;
        float elapsedTime = 0f;
        while (flipTime > elapsedTime)
        {

            if (transform.localScale.x > 0)
            {
                rb.linearVelocity = new Vector2(-Mathf.Abs(-horizontalMomentum), rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(Mathf.Abs(horizontalMomentum), rb.linearVelocity.y);
            }
            elapsedTime += Time.deltaTime;
            yield return null;

        }


        InBackflip = false;
        rb.rotation = 0;
        StickAnim.SetBool("Backflip", false);

        while (!Grounded)
        {
            yield return null;
        }

        GroundedSFX();

        yield break;

    }


    public IEnumerator BackflipAnim()
    {

        if (CameraSukugaCuts.instance != null)
        {
            StartCoroutine(CameraSukugaCuts.instance.Zoom(73.5f, true, 0.6f));

        }
        float horizontalMomentum = BackFlipHorizontalForce;
        StickAnim.SetBool("Backflip", true);



        PunchAudioP.pitch = Random.Range(0.7f, 1.5f);


        PunchAudioP.PlayOneShot(BackFlipSFX);
        LastBackflipTime = Time.time;
        InBackflip = true;
        if (transform.localScale.x > 0)
        {
            horizontalMomentum = horizontalMomentum * -1;
        }
        rb.linearVelocity = new Vector2(transform.localScale.x * ((horizontalMomentum)), BackFlipForce);
        float flipTime = 0.5f;
        float elapsedTime = 0f;
        while (flipTime > elapsedTime)
        {

            if (transform.localScale.x > 0)
            {
                rb.linearVelocity = new Vector2(-Mathf.Abs(-horizontalMomentum), rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(Mathf.Abs(horizontalMomentum), rb.linearVelocity.y);
            }
            elapsedTime += Time.deltaTime;
            yield return null;

        }


        InBackflip = false;
        rb.rotation = 0;
        StickAnim.SetBool("Backflip", false);

        while (!Grounded)
        {
            yield return null;
        }

        GroundedSFX();

        yield break;

    }


    public IEnumerator BackflipMofified(float Force, float y)
    {



        float horizontalMomentum = Force;

        PunchAudioP.pitch = Random.Range(0.7f, 1.5f);
        PunchAudioP.PlayOneShot(BackFlipSFX);
        LastBackflipTime = Time.time;
        InBackflip = true;
        if (transform.localScale.x > 0)
        {
            horizontalMomentum = horizontalMomentum * -1;
        }
        rb.linearVelocity = new Vector2(transform.localScale.x * ((horizontalMomentum)), y);
        float flipTime = 0.5f;
        float elapsedTime = 0f;
        while (flipTime > elapsedTime)
        {

            if (transform.localScale.x > 0)
            {
                rb.linearVelocity = new Vector2(-Mathf.Abs(-horizontalMomentum), rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(Mathf.Abs(horizontalMomentum), rb.linearVelocity.y);
            }
            elapsedTime += Time.deltaTime;
            yield return null;

        }


        InBackflip = false;
        rb.rotation = 0;

        while (!Grounded)
        {
            yield return null;
        }

        GroundedSFX();

        yield break;

    }

    public void FreezeRB()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        rb.simulated = false;
    }

    public void LookDirec(int i)
    {
        if (i > 0)
        {
            transform.localScale = Vector3.one;

        }
        else
        {
            transform.localScale = -Vector3.one;
        }
    }

    public void DisableScript()
    {
        this.enabled = false;
    }


    public void EnableJumpingBool()
    {
        Jumping = true;
    }

    public void disableJumpingBool()
    {
        Jumping = false;
    }

    public CameraSukugaCuts Cam;
    public bool Flip;
    public void DiretionCamShake(float HoriShake)
    {
        CameraSukugaCuts CS = Cam;
        StartCoroutine(CS.ShakeCamDirection(HoriShake, 0.2f, transform, Flip));
    }
    public void HurtDelaysPunch()
    {
        LastMelee = Time.time;
    }

    public void IFRAME()
    {
        IFrame = true;
    }

    public void IFRAME_FALSE()
    {
        IFrame = false;
    }

    public void DisableHoldAnima()
    {
        StickAnim.SetBool("Hold", false);
    }

    public Transform MoveSum;
    public float SpeedMoveSum;
    public bool isMovingSum;
    [SerializeField] private float minDIsMoveSum = 1.5f;
    public void MoveTowardsSum()
    {
        isMovingSum = true;
        StartCoroutine(MovingSumCor());
        return;
    }

    private IEnumerator MovingSumCor()
    {
        isMovingSum = true;

        while (DistanceFromSum(MoveSum) > minDIsMoveSum)
        {
            transform.position = Vector3.MoveTowards(transform.position, MoveSum.position, SpeedMoveSum * Time.unscaledDeltaTime);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.01f);
        MiniCutscene.gameObject.SetActive(true);
        CloseShotGameplay.gameObject.SetActive(false);

        yield break;
    }


    public GameObject MiniCutscene;
    public GameObject CloseShotGameplay;

    private float DistanceFromSum(Transform p)
    {
        return Vector3.Distance(transform.position, p.position);
    }
    private float noPunchUntil;
    public void CallNoCanPunch(float tim)
    {
        noPunchUntil = Mathf.Max(noPunchUntil, Time.time + tim);
    }
    public IEnumerator NoCanPunch(float time)
    {
        float tempCD = MeleeCD;
        float currTime = 0;
        while (currTime < time)
        {
            MeleeCD = int.MaxValue;
            currTime += Time.deltaTime;
            yield return null;
        }
        MeleeCD = tempCD;
        yield break;
    }

}

