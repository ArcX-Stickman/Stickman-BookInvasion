using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class UniversalEnemyScript : MonoBehaviour
{
    [Header("Normal stuff ")]
    public float Health;
    public float MaxSpeed;
    public StickCinematicUniversal Stick;
    public Rigidbody2D rb;
    public bool Grounded;

    [Header("Distance")]
    public float Distance;
    public float MinDis;
    public Transform PlayerPos;
    public float FlinchDisPlayer;

    [Header("Animations")]
    public Animator anim;
    public string DeadAnim;
    public string JumpDodge;
    public string[] PunchAnims;

    [Header("Melee  stuff ")]
    public float MeleeCD;
    public float LastMelee;
    public float DMG;
    public float RecoveryTime;
    public bool inAttack;
    [SerializeField] private int AttackCount;
    private int MeleeIndex;

    [Header("Parry stuff")]
    public bool ParryType;
    public float ParryWindow;
    public float ParryDecay;
    public bool Parried;
    public int TimesParried;
    public int GuardModeMaxParry;
    public GameObject ParryFX;
    [SerializeField] private float ParryTime;
    [SerializeField] private float ParryTimeFreeze;
    private float LastParryWindow;
    private UniversalEnemyScript FrozePlayerWho;

    [Header("Dodge stuff")]
    public bool inDodge;
    public bool JumpType;
    public float JumpHeight;
    public float JumpSpeed;
    public LayerMask GroundWhat;
    public Transform groundCheck;
    public float groundCheckRadius;
    [SerializeField] private float LastJump;
    [SerializeField] private float JumpCD;
    private int groundContacts;
    private float lastJumpTime;

    [Header("HitBox")]
    public CollisionChecker PlayerDetector;

    [Header("Gravity and idk")]

    public float ogMass;
    public float ogGravity;
    

    [Header("Timings")]
    public float LastGrounded;
    public float Buffer;
    public int RNG;
    private float IFram = 0.67f;
    private float LastIFrame;

    [Header("Push Back")]
    public bool PushBack;
    public float PushBackForce;
    public float PushBackForceEnem;

    [Header("Guard AI")]
    public bool GuardBased;
    public bool HoldAnim;
    public bool Opening;
    public int CheckAfterTimes_GuardAI;
    [SerializeField] private List<float> PlayerPunchTimesList;
    private float Tick = 0.5f;
    private float LastBuffer;

    [Header("Settings")]
    public int RNG_Decrease;
    public StickMath Math;
    public bool RbVelocityMinusFix;
    public float HitStop;
    public TimeScale_MOD TimeMod;
    public bool NeedKnockBackInParry;
    public bool NeedExactFollow;
    [SerializeField] private bool WantFXFollowPos;

    [Header("Movement Settings")]
    public float Speed;
    public float OG_SPEED;
    public bool WantSupaFastAfterJumpKick;
    private bool WantSupaFast;
    public float SupaFastMultiplier;

    [Header("Audio")]
    public AudioSource AudioP_Alt;
    public AudioSource AudioP;
    public AudioClip[] PunchWhoosh_Miss;
    public AudioClip[] PunchWhoosh_Hit;
    public AudioClip[] Punch_Hit;
    public AudioClip LandSFX;
    public AudioMixing AudioMixer;
    public AudioClip ParrySFX;
    public AudioSource Footsteps;
    public AudioSource FootStepsSupaFast;

    // Start is called before the first frame update
    void Start()
    {
        ogGravity= rb.gravityScale;
        ogMass = rb.mass;
        OG_SPEED = Speed;
        AttackCount = PunchAnims.Length;
    }

    // Update is called once per frame
    void Update()
    {
        HealthManager();
        if (Health <= 0) return;
        DodgeManager();
        SupaFast();

        AnimationManager();
        AttackManager();
        Movement();
        ParryManager();
        UpdateBooleans();
        if (GuardBased)
        {

            GuardBasedAI();
        }


    }

    public void UpdateBooleans()
    {
        HoldAnim = anim.GetBool("Hold") || Stick.StickAnim.GetBool("Hold");
        if (!Grounded)
        {
            Opening = false;
        }
    }

    public void AttackManager()
    {
        if (HoldAnim) return;
        if (Time.time >= MeleeCD + LastMelee && PlayerDetector.CollisionCheck("Player") && Stick.StickAnim.speed > 0)
        {
            LastMelee = Time.time;
            MeleeAttack();
        }
    }
    public void MeleeAttack()
    {
        if (Grounded && !inAttack)
        {
            anim.CrossFade(PunchAnims[MeleeIndex], 0, 0);
            MeleeIndex += 1;
        }


        if (MeleeIndex >= AttackCount)
        {
            MeleeIndex = 0;

        }
        return;
    }

    public void InAttack()
    {
        inAttack = true;
    }

    public void NoAttack()
    {


        inAttack = false;
    }

    public void DamagePlayer(float DMG)
    {
        if (HoldAnim) return;

        if (PlayerDetector.CollisionCheck("Player") && !Stick.inBackflip && Stick.Grounded && !Parried)
        {
            float pitch = UnityEngine.Random.Range(0.9f, 1);

            AudioMixer.PlayAudio(AudioP_Alt, Punch_Hit, pitch);
            Stick.Health -= DMG;
            AnimationClip anim = Stick.HurtAnims[UnityEngine.Random.Range(0, Stick.HurtAnims.Length)];
            Stick.StickAnim.CrossFade(anim.name, 0, 0);

            if (PushBack)
            {
                PushBackPlayer();
            }
            if (TimeMod == null) return;
            StartCoroutine(CallHitStop());
            return;
        }
        if (FlinchDisPlayer >= Distance)
        {
            Stick.StickAnim.SetTrigger("Flinch");
        }
    }

    public IEnumerator CallHitStop()
    {
        float decide = 0;
        if (PushBack)
        {
            decide = 0.25f;
        }
        yield return new WaitForSecondsRealtime(decide);
        TimeMod.Stop(HitStop);
    }

    public void AnimationManager()
    {
        if (Grounded && Time.time - lastJumpTime > 0.1f)
        {
            inDodge = false;
            anim.SetBool(JumpDodge, false);
        }

    }

    public void AudioPlayPunchWhoosh()
    {
        float randPitch = UnityEngine.Random.Range(0.7f, 1.2f);

        if (PlayerDetector.CollisionCheck("Player"))
        {
            AudioMixer.PlayAudio(AudioP_Alt, PunchWhoosh_Hit, randPitch);

        }
        else
        {
            AudioMixer.PlayAudio(AudioP_Alt, PunchWhoosh_Miss, randPitch);

        }
    }

    public void HealthManager()
    {
        if (Health <= 0)
        {
            anim.CrossFade(DeadAnim, 0, 0);

        }


    }
    public void DodgeManager()
    {
        if (HoldAnim) return;
        if (Time.time >= LastJump + JumpCD && RNG_Generator() && !Parried && !inAttack && ParryWindow <= 0.001 && PlayerDetector.CollisionCheck("Player") && Stick.inAttack)
        {
            LastIFrame = Time.time;
            Jump();
            LastJump = Time.time;
            if (RNG_Decrease > 0)
            {
                RNG -= RNG_Decrease;

            }

        }
        if (Stick.inAttack && Stick.PunchNorHitBox.CollisionCheck("Book", gameObject))
        {
            if (Time.time >= LastJump + JumpCD && RNG_Generator() && !Parried && !inAttack && ParryWindow <= 0.001 && Stick.StickAnim.speed > 0)
            {
                LastIFrame = Time.time;
                Jump();
                LastJump = Time.time;
                if (RNG_Decrease > 0)
                {
                    RNG -= RNG_Decrease;

                }

            }
            else if (Time.time >= MeleeCD + LastMelee && PlayerDetector.CollisionCheck("Player"))
            {
                // Debug.Log("tried parry");
                LastIFrame = Time.time;
                MeleeAttack();
                LastMelee = Time.time;
            }
            else if (!inDodge && Grounded && IFram + LastIFrame <= Time.time)
            {
                if (Time.time >= MeleeCD + LastMelee && PlayerDetector.CollisionCheck("Player") && Stick.StickAnim.speed < 0)
                {
                    LastIFrame = Time.time;
                    MeleeAttack();
                    LastMelee = Time.time;
                }
                else if (!inAttack && !Parried && CanBeHit() && Stick.StickAnim.speed < 0 && PlayerHitCorrectly(Time.time) && !GuardBased)
                {
                    float pitch = UnityEngine.Random.Range(0.9f, 1);

                    AudioMixer.PlayAudio(AudioP_Alt, Punch_Hit, pitch);
                    LastIFrame = Time.time;
                    Health -= Stick.DMG;
                    Debug.Log("Damage here");
                }



            }


        }


    }

    public bool PlayerHitCorrectly(float Time)
    {
        float Fin = Mathf.Abs(Time - Stick.LastMeleeCD);
        Debug.Log("FIN : " + Fin);
        if (Fin <= 0.15f)
        {
            return true;
        }
        return false;
    }

    public void InDodge()
    {
        inDodge = true;
    }
    public void InDodgeNo()
    {
        inDodge = false;
    }
    public void ParryWindowAnim()
    {
        LastParryWindow = Time.time;
        ParryWindow = ParryTime;
    }


    public bool CanBeHit()
    {
        if (inDodge || Time.time < LastIFrame + IFram || Parried)
        {
            return false;
        }
        return true;
    }

    public void UnFreezePlayer()
    {
        if (FrozePlayerWho == this)
        {
            FrozePlayerWho = null; // this just prevents any other enemy from unfreezing
        }
        else
        {
            return;
        }
        Stick.Speed = Stick.MaxSpeed;

    }


    public void ParryManager()
    {
        if (Stick.PunchNorHitBox.CollisionCheck("Book", gameObject) && TimesParried >= GuardModeMaxParry && Stick.PressedPunch > Time.time - 0.2f && Stick.Grounded && GuardBased && Stick.DisableKick) // why the actual hell is this so damn long
        {
            Stick.PunchIndex = 3;
            //Stick.DisableKick = false;
            MeleeCD = 9999999;
            anim.CrossFade("PreDeath", 0, 0);
            Stick.StickAnim.CrossFade("Kick", 0, 0);

            return; // nah nah nah we cant be doin all this
        }
        if (Stick.StickAnim.speed <= 0)
        {
            LastIFrame = Time.time; // prevents a spam boolean
        }
        if (ParryWindow > 0)
        {
            ParryWindow -= Time.deltaTime;
            if (Stick.inAttack && Stick.PunchNorHitBox.CollisionCheck(Stick.PunchNorHitBox.Tag) && Time.time >= LastIFrame + IFram && !Parried)
            {
                if (GuardBased && TimesParried >= GuardModeMaxParry)
                {
                    return;
                }
                if (!WantFXFollowPos)
                {
                    GameObject FX = Instantiate(ParryFX, Stick.Handpoint4FX.position, Quaternion.identity);

                }
                else
                {
                    GameObject FX = Instantiate(ParryFX, Stick.Handpoint4FX.position, Quaternion.identity);
                    StartCoroutine(FX_FollowFX_POS(FX));


                }
                LastIFrame = Time.time;
                Debug.Log("Parried");
                float pitch = UnityEngine.Random.Range(0.9f, 1);

                AudioMixer.PlayAudio(AudioP_Alt, Punch_Hit, pitch);
                AudioMixer.PlayAudio(AudioP, ParrySFX);
                // Stick.StickAnim.speed = 0;
                StartCoroutine(ParryFunc());
                ParryWindow = 0;
                Stick.inAttack = false;
                Parried = true;
                TimesParried++;
                
                FrozePlayerWho = this;
                if (NeedKnockBackInParry)
                {
                    PushBackPlayer(true);
                }
                //LastJump = Time.time;
            }
        }
        else if (ParryWindow <= 0)
        {
            ParryWindow = 0;
            Parried = false;


        }
    }

    public void LeapForwardWhenAttack(float leapStrength)
    {
        if(Distance >= MinDis - (0.10 * MinDis))
        {
            leapStrength *= 2;
        }
        float scaleBoi = Mathf.Sign(transform.localScale.x);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.right * -scaleBoi * leapStrength, ForceMode2D.Impulse);
    }


    public IEnumerator FX_FollowFX_POS(GameObject FX)
    {
        while(FX != null)
        {
            FX.transform.position = Stick.Handpoint4FX.position;
            yield return null;
        }
        FX = null; // make sure the john is null fr
        yield break;
    }
    public IEnumerator ParryFunc()
    {
        Stick.StickAnim.SetBool("Hold", true);
        anim.SetBool("Hold", true);
        yield return new WaitForSecondsRealtime(ParryTimeFreeze);
        Stick.StickAnim.SetBool("Hold", false);
        anim.SetBool("Hold", false);
        yield break;
    }

    public void ResetPlayerAnim()
    {
        Stick.StickAnim.speed = 1;

    }

    public void Jump()
    {
        if (!Grounded || inDodge || inAttack) return;
        rb.mass = ogMass / 2;
        lastJumpTime = Time.time;
        inDodge = true;
        Grounded = false;
        anim.SetBool(JumpDodge, true);
        //rb.linearVelocity = new Vector2(rb.linearVelocityX, JumpSpeed);
        rb.AddForce(Vector2.up * JumpHeight, ForceMode2D.Impulse);
        if (WantSupaFastAfterJumpKick)
        {
            WantSupaFast = true;    
        }
        if (WantRealisticGravity && !InFall_Real)
        {
            InFall_Real = true;
            StartCoroutine(RealisticFall());
        }
    }
    private bool InFall_Real;
    public bool WantRealisticGravity;
    public float FallSpeedMultiply;
    public IEnumerator RealisticFall()
    {
        while(rb.linearVelocityY > 0)
        {
            yield return null;
        }
        while (rb.linearVelocityY < 0 && !Grounded)
        {
            if(FallSpeedMultiply < 1)
            {
                Debug.LogError("Yo ArcX you bafoon if you multiply with a decimal gravity gonna get lower dumbahh");
                FallSpeedMultiply += 1;
                Debug.LogError("Gravity modified +1 :" + FallSpeedMultiply);
            }
            float timeBruhruhurhurhurhur = FallSpeedMultiply * Time.deltaTime; 
            rb.gravityScale += rb.gravityScale * timeBruhruhurhurhurhur;
            yield return null;
        }
        rb.gravityScale = ogGravity;
        InFall_Real = false;
        yield break;
    }


    public void Movement()
    {
        if (Grounded)
        {
            rb.mass = ogMass;
        }
        Grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, GroundWhat) && !inDodge;

        if (inDodge || inAttack || !Grounded || TimeSinceLastPunch() > Time.time + RecoveryTime) return;
        Distance = (Math.DistanceCalc(transform.position, PlayerPos.position));
        anim.SetBool("Move", (Distance > MinDis) && !inDodge && !inAttack);
        Footsteps.enabled = anim.GetBool("Move") && !WantSupaFast;
        FootStepsSupaFast.enabled = anim.GetBool("SupaFast");
        if (Distance > MinDis && !OneTimeFollow)
        {
            
            Vector3 Playertemp = Vector3.zero;

            if (NeedExactFollow)
            {
                Playertemp = PlayerPos.position;
            }
            else
            {
                Playertemp = new Vector3(PlayerPos.position.x, transform.position.y, transform.position.z);

            }
            Vector3 temp = Math.MovePositionToTarget(transform.position, Playertemp, Speed, rb);
            Vector2 finalV = new Vector2(temp.x, rb.linearVelocity.y);
            rb.linearVelocity = finalV;

            // grrrrrr
        }
        else
        {
            WantSupaFast = false;
            if (OnceOnceFollow)
            {
                OneTimeFollow = true;
            }
        }
    }

    public bool OneTimeFollow;
    public bool OnceOnceFollow;

    private float TimeSinceLastPunch()
    {
        return Time.time - LastMelee;
    }


    private void SupaFast()
    {
        anim.SetBool("SupaFast", WantSupaFast);
        if (WantSupaFast)
        {
            Speed = OG_SPEED * SupaFastMultiplier;

        }
        else
        {
            Speed = OG_SPEED;
        }
    }
    public void PushBackPlayer()
    {
        if (Health - 1 <= 0 || GuardBased && TimesParried >= GuardModeMaxParry)
        {
            return;
        }
        float scaleBoi = Mathf.Sign(Stick.transform.localScale.x);
        Stick.rb.linearVelocity = Vector2.zero;
        Stick.rb.AddForce(Vector2.right * -scaleBoi * PushBackForce, ForceMode2D.Impulse);
    }


    public void PushBackPlayer(bool WantEnemyAsWell)
    {
        if(Health - 1 <= 0 || GuardBased && TimesParried >= GuardModeMaxParry)
        {
            return;
        }
        float scaleBoi = Mathf.Sign(Stick.transform.localScale.x);
        Stick.rb.linearVelocity = Vector2.zero;
        Stick.rb.AddForce(Vector2.right * -scaleBoi * PushBackForce, ForceMode2D.Impulse);

        if (WantEnemyAsWell)
        {
            float scaleBoi3 = Mathf.Sign(transform.localScale.x);
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.right * -scaleBoi * PushBackForceEnem, ForceMode2D.Impulse);
        }
    }

    public void PushBackPlayer(float Force)
    {
        float scaleBoi = Mathf.Sign(Stick.transform.localScale.x);
        Stick.rb.linearVelocity = Vector2.zero;
        Stick.rb.AddForce(Vector2.right * -scaleBoi * Force, ForceMode2D.Impulse);
    }

    public bool RNG_Generator()
    {
        int RandomNum = UnityEngine.Random.Range(0, 100);
        // Debug.Log(RandomNum + "nummm");
        if (RandomNum <= RNG)
        {
            return true;
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        // Unity Crap
        if (groundCheck == null) return;
        Gizmos.color = Grounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    public void GuardBasedAI()
    {
        if (!PlayerDetector.CollisionCheck("Player")) return;
        if (Stick.PunchNorHitBox.CollisionCheck("Book", gameObject) && TimesParried >= GuardModeMaxParry && Stick.inAttack)
        {
            float pitch = UnityEngine.Random.Range(0.9f, 1);

            AudioMixer.PlayAudio(AudioP_Alt, Punch_Hit, pitch);
            Debug.Log("He cooked fr");
            Health = 0;
        }
        if (Stick.PunchNorHitBox.CollisionCheck("Book", gameObject) && Opening && Stick.inAttack)
        {
            float pitch = UnityEngine.Random.Range(0.9f, 1);

            AudioMixer.PlayAudio(AudioP_Alt, Punch_Hit, pitch);
            Health = 0; // if and only if the enemy is vunerable he can be damage
        }
        //else
        //{
        //    if (Health <= 0) return;
        //    Health = int.MaxValue;

        //}


        // Scraped system too overcomplicated and made my head go Rasen-BOOM


        //if (Stick.PressedPunch > Time.time - 1)
        //{
        //    Stick.PressedPunch = 0;
        //   // LastBuffer = Time.time;
        //    float timey = Mathf.Abs(Stick.PressedPunch - LastParryWindow);
        //    PlayerPunchTimesList.Add(timey);
        //}
        //if (PlayerPunchTimesList.Count > CheckAfterTimes_GuardAI && PlayerHitCorrectly(Time.time) && Stick.PunchNorHitBox.CollisionCheck("Book") && Stick.StickAnim.speed > 0 && !Parried && !inAttack && !inDodge)
        //{
        //    if (GuardBasedAIDefeated())
        //    {
        //        Health = 0;
        //    }
        //}

    }

    public bool GuardBasedAIDefeated()
    {
        float sum = 0;
        foreach (var item in PlayerPunchTimesList)
        {
            if (item <= ParryTime + 0.5f)
            {
                sum++;
            }

        }
        if (sum / PlayerPunchTimesList.Count > 0.80)
        {
            return true;
        }
        PlayerPunchTimesList.Clear();




        return false;

        Debug.Log("yo sum " + sum);
        if (sum <= ParryTime + 0.5f)
        {
            return true;
        }


        //private void OnCollisionEnter2D(Collision2D collision)
        //{
        //    if (collision.gameObject.CompareTag("Ground"))
        //    {
        //        groundContacts++;
        //        LastGrounded = Time.time;
        //        Grounded = true;
        //    }
        //}

        //private void OnCollisionExit2D(Collision2D collision)
        //{
        //    if (collision.gameObject.CompareTag("Ground"))
        //    {
        //        groundContacts = Mathf.Max(0, groundContacts - 1);
        //        Grounded = groundContacts > 0;
        //    }
        //}

    }


    public void GuardOpen()
    {
        Opening = true;
    }

    public void GuardClose()
    {
        Opening = false;
    }
}