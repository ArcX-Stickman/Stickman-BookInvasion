using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public class UniversalEnemyScript : MonoBehaviour
{
    [Header("Normal stuff ")]

    public float Health;
    public float Speed;
    public float MaxSpeed;
    public float OG_SPEED;
    public StickCinematicUniversal Stick;
    public Rigidbody2D rb;
    public bool Grounded;

    [Header("Distance")]

    public float Distance;
    public float MinDis;
    public Transform PlayerPos;

    [Header("Animations")]
    public Animator anim;
    public string DeadAnim;
    public string JumpDodge;
    public string[] PunchAnims;


    [Header("Melee  stuff ")]
    public float MeleeCD;
    public float LastMelee;
    public float DMG;
    [SerializeField] private int AttackCount;

    [Header("Parry stuff")]

    public bool ParryType;
    public float ParryWindow;
    public float ParryDecay;
    [SerializeField] private float ParryTime;

    [Header("Dodge stuff")]
    private int groundContacts;
    private float lastJumpTime;
    public bool inDodge;
    public bool JumpType;
    public float JumpHeight;
    public float JumpSpeed;
    public LayerMask GroundWhat;
    public Transform groundCheck;
    public float groundCheckRadius;
    [Header("HitBox")]
    public CollisionChecker PlayerDetector;

    [Header("Timings")]
    public float LastGrounded;
    public float Buffer;
    public int RNG;
    private float IFram = 1;
    private float LastIFrame;

    [SerializeField] private float LastJump;
    [SerializeField] private float JumpCD;

    [Header("Settings")]
    public int RNG_Decrease;
    public StickMath Math;
    public bool RbVelocityMinusFix;

    [Header("Audiuo")]
    public AudioSource AudioP_Alt;
    public AudioSource AudioP;
    public AudioClip[] PunchWhoosh_Miss;
    public AudioClip[] PunchWhoosh_Hit;
    public AudioMixing AudioMixer;
    public AudioClip ParrySFX;

    // Start is called before the first frame update
    void Start()
    {
        OG_SPEED = Speed;
        AttackCount = PunchAnims.Length;
    }

    // Update is called once per frame
    void Update()
    {
        HealthManager();
        if (Health <= 0) return;
        DodgeManager();
        AnimationManager();
        AttackManager();
        Movement();
        ParryManager();


    }

    public void AttackManager()
    {
        if(Time.time >= MeleeCD + LastMelee && PlayerDetector.CollisionCheck("Player"))
        {
            LastMelee = Time.time;
            MeleeAttack();
        }
    }
    private int MeleeIndex;
    public bool inAttack;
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
        if (PlayerDetector.CollisionCheck("Player") && !Stick.inBackflip && Stick.Grounded)
        {
            Stick.Health -= DMG;
            AnimationClip anim = Stick.HurtAnims[UnityEngine.Random.Range(0, Stick.HurtAnims.Length)];
            Stick.StickAnim.CrossFade(anim.name, 0, 0);


        }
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
        if(Health <= 0)
        {
            anim.CrossFade(DeadAnim, 0, 0);

        }
        
        
    }
    public void DodgeManager()
    {
        
        if (Stick.inAttack && Stick.PunchNorHitBox.CollisionCheck("Book") )
        {
            if (Time.time >= LastJump + JumpCD && RNG_Generator())
            {
                Jump();
                LastJump = Time.time;
                if (RNG_Decrease > 0)
                {
                    RNG -= RNG_Decrease;
                   
                }

            }
            else if (!inDodge && Grounded && IFram + LastIFrame <= Time.time)
            {
                LastIFrame = Time.time;
                Health -= Stick.DMG;


            }


        }
        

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
        ParryWindow = ParryTime;
    }
    public void ParryManager()
    {
        if(ParryWindow > 0)
        {
            ParryWindow -= Time.deltaTime;
            if(Stick.inAttack && Stick.PunchNorHitBox.CollisionCheck(Stick.PunchNorHitBox.Tag) && Time.time >= LastIFrame + IFram)
            {
                LastIFrame = Time.time;
                Debug.Log("Parried");
                AudioMixer.PlayAudio(AudioP, ParrySFX);
            }
        }
        else if(ParryWindow < 0)
        {
            ParryWindow = 0;
        }
    }

    public void Jump()
    {
        if (!Grounded || inDodge) return;   
        lastJumpTime = Time.time;
        inDodge = true;
        Grounded = false;                  
        anim.SetBool(JumpDodge, true);
        rb.velocity = new Vector2(rb.velocity.x, JumpSpeed);
        rb.AddForce(Vector2.up * JumpHeight, ForceMode2D.Impulse);
    }

    public void Movement()
    {
        Grounded =  Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, GroundWhat) && !inDodge;

        if (inDodge || inAttack) return;
        Distance = (Math.DistanceCalc(transform.position, PlayerPos.position));
        anim.SetBool("Move", (Distance > MinDis));
        if (Distance > MinDis)
        {
           Vector3 temp =  Math.MovePositionToTarget(transform.position, PlayerPos.position, Speed, rb);
            Vector2 finalV = new Vector2(temp.x, rb.velocity.y);
           rb.velocity = finalV;
            // grrrrrr
        }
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
        if (groundCheck == null) return;
        Gizmos.color = Grounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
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

