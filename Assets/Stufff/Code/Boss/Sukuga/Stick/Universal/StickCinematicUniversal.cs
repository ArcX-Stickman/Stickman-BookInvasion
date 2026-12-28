using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;

public class StickCinematicUniversal : MonoBehaviour
{
    [SerializeField] private bool RunDebugCrap;

    [Header("Main")]
    
    public float Health;
    public float Speed;
    public float MaxSpeed;
    public float Stamina;

    [Header("Movement Conditions")]

    public bool Grounded;
    public bool inBackflip;
   
    [Header("Combat Values")]

    public float MeleeCD;
    [ReadOnly] public float LastMeleeCD;
    public int PunchIndex;
    public bool inAttack;
    [ReadOnly] public float PressedPunch;
    public float DMG;

    [Header("Combat Moveset")]

    public bool RequestUpPunch;
    public Animator[] MeleeAttacks;
    public bool DisableKick;

    [Header("HitBox")]

    public CollisionChecker PunchUpHitBox;
    public CollisionChecker PunchNorHitBox;

    public string HitBoxSearchTag;

    [Header("References")]

    public storeValue storeValue;
    public Rigidbody2D rb;

    [Header("Transforms")]
    public Transform Handpoint4FX;

    [Header("Audio Sources")]

    public AudioSource AudioP;
    public AudioSource AudioP_pitch;
    public AudioSource AudioP_Alt;
    public AudioSource Footsteps;
    public AudioMixing AudioMixer;

    [Header("SFX")]

    public AudioClip[] PunchWhoosh_Hit;
    public AudioClip[] PunchWhoosh_Miss;
    public AudioClip[] PunchHit;
    public AudioClip Jump;
    public AudioClip Backflip;
    public AudioClip[] Hurt;
    public AudioClip[] ClothSFX;
    
    [Header("Anim")]

    public Animator StickAnim;
    public AnimationClip[] HurtAnims;


    private void OnEnable()
    {
        StickCollider = gameObject.GetComponent<Collider2D>();
        if (storeValue == null) return;
        Health = storeValue.StoreFloatList[0];
    }
    void Start()
    {
        MaxSpeed = Speed;
        StickCollider = gameObject.GetComponent<Collider2D>();
        if (storeValue == null) return;
        Health = storeValue.StoreFloatList[0];
    }

    void Update()
    {
       ManageOtherFunctions();
       mainStuff();
    }

    
    public void mainStuff()
    {
        Movement();
        InputManager();
    }

    public void ManageOtherFunctions()
    {
        UpdateDaStoredValue();
        if (RunDebugCrap)
        {
            DebugStuff();
        }
    }
    private void UpdateDaStoredValue()
    {
        if(storeValue == null) return;
        storeValue.StoreFloatList[0] = Health;
    }

    public void InputManager()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {

        }
        if (Input.GetButtonDown("Fire2"))
        {
            PressedPunch = Time.time;
            MeleeAttack();
        }
    }

    public void MeleeAttack()
    {
        if(!CanAttack()) return;
        if (CheckHitBox_PunchUp())
        {
            LastMeleeCD = Time.time;    
            StickAnim.CrossFade("PunchUp", 0, 0);
        }
        else
        {
            LastMeleeCD = Time.time;
            MeleeAnimation();

        }

    }

    public void Movement()
    {
        if (inPunchAnimation) return;
        float horizontalInput = Input.GetAxis("Horizontal");

        if (Grounded)
        {
            StickAnim.SetBool("Move", horizontalInput != 0);
            
        }
        //if (Footsteps == null) return;
        Footsteps.enabled = StickAnim.GetBool("Move");
        if (horizontalInput == 0) return;
        rb.linearVelocity = new Vector2(horizontalInput * Speed, rb.linearVelocity.y);
      //  float targetspeed = horizontalInput * Speed;

        


    }

    private bool inPunchAnimation;

    public void PunchAnimationON()
    {
        inPunchAnimation = true;
    }

    public void PunchAnimationOFF()
    {
        inPunchAnimation = false;
    }

    public bool CanAttack()
    {
        if (Time.time >= LastMeleeCD + MeleeCD)
        {
            return true;
        }
        return false;

    }

    public void MeleeAnimation()
    {
        if (Grounded && !inAttack)
        {
            switch (PunchIndex)
            {
                case 0:
                    StickAnim.CrossFade("Punch", 0, 0);
                    break;

                case 1:
                    StickAnim.CrossFade("Punch2", 0, 0);
                    break; 

                case 2:
                    if (!DisableKick)
                    {
                        StickAnim.CrossFade("Kick", 0.2f, 0);

                    }
                    else
                    {
                        StickAnim.CrossFade("Punch", 0.2f, 0);

                    }
                    break;
                default:
                    StickAnim.CrossFade("Punch", 0, 0);
                    break;
            }
            PunchIndex += 1;
        }
       

        if (PunchIndex > 2)
        {
            PunchIndex = 0;

        }
        return;
    }

    public void MeleeAnimation(bool forced)
    {
        if (forced)
        {
            switch (PunchIndex)
            {
                case 0:
                    StickAnim.CrossFade("Punch", 0, 0);
                    break;

                case 1:
                    StickAnim.CrossFade("Punch2", 0, 0);
                    break;

                case 2:
                    if (!DisableKick)
                    {
                        StickAnim.CrossFade("Kick", 0.2f, 0);

                    }
                    else
                    {
                        StickAnim.CrossFade("Punch", 0.2f, 0);

                    }
                    break;
                default:
                    StickAnim.CrossFade("Punch", 0, 0);
                    break;
            }
            PunchIndex += 1;
        }


        if (PunchIndex > 2)
        {
            PunchIndex = 0;

        }
        return;
    }


    public bool CheckHitBox_PunchUp()
    {
        if (PunchUpHitBox.CompareTag(HitBoxSearchTag))
        {
            return true;
        }
        return false;
    }
    private Collider2D StickCollider;
    //public bool Grounded()
    //{
    //    if (StickCollider.CompareTag("Ground"))
    //    {
    //        return true;
    //    }
    //    return false;
    //}

    private float LastDebugGroundCheck;
    private float DebugCD_GROUNDCHECK = 1;
    private void DebugStuff()
    {
        if(Time.time >= LastDebugGroundCheck + DebugCD_GROUNDCHECK)
        {
            DebugGroundCheck();
        }
    }

    private void DebugGroundCheck()
    {
        LastDebugGroundCheck = Time.time;
        //Debug.Log("Ground Check" + LastDebugGroundCheck + Grounded);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Grounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Grounded = false;
        }
    }


    public void AudioPlayClothRustle()
    {
        AudioMixer.PlayAudio(AudioP_pitch,ClothSFX);
    }

    public void AudioPlayPunchWhoosh()
    {
        float randPitch = UnityEngine.Random.Range(0.7f, 1.2f);

        if (PunchNorHitBox.CollisionCheck(HitBoxSearchTag))
        {
            AudioMixer.PlayAudio(AudioP_Alt, PunchWhoosh_Hit, randPitch);

        }
        else
        {
            AudioMixer.PlayAudio(AudioP_Alt, PunchWhoosh_Miss, randPitch);

        }
    }

    public void ForceTimeStamp_MeleeCD()
    {
        LastMeleeCD = Time.time;
    }

    public void InAttack()
    {
        inAttack = true;
    }

    public void NotAttack()
    {
        inAttack = false;
    }





}
