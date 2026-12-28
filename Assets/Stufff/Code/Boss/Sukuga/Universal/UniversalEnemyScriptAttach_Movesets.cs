using System.Collections;
using System.Diagnostics.Contracts;
using System.Threading;
using Unity.GraphToolkit.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using WebSocketSharp;
using static Unity.Cinemachine.CinemachineTriggerAction.ActionSettings;

public class UniversalEnemyScriptAttach_Movesets : MonoBehaviour
{
    public string AttackName;
    public string AnimName;
    public float CD;
    public float LastAttack;
    public UniversalEnemyScript MainScript;
    public float DMG;

    // Settings
    public bool NeedGrounded;
    public float Knockback;
    public string SpecificStickAnim;
    public string AnimBoolFromMainAnim;
    public bool ViewCanAttack;
    public bool JumpAttack;
    public bool NeedToBeClose;

    
    void Update()
    {
        if (CanAttack())
        {
            LastAttack = Time.time;
            Attack();
        }
        ViewCanAttack = CanAttack();
    }

    public void Attack()
    {
        MainScript.anim.CrossFade(AttackName, 0, 0);
    }


    public void AdditionalAttack()
    {
        if(Knockback >= 0)
        {
            MainScript.PushBackPlayer(Knockback);
        }
        if (SpecificStickAnim.IsNullOrEmpty())
        {
            AnimationClip anim = MainScript.Stick.HurtAnims[UnityEngine.Random.Range(0, MainScript.Stick.HurtAnims.Length)];
            MainScript.Stick.StickAnim.CrossFade(anim.name, 0, 0);

        }
        else
        {
            MainScript.Stick.StickAnim.CrossFade(SpecificStickAnim, 0, 0);

        }
    }

    public bool CanAttack()
    {
        if(MainScript.Health <= 0)
        {
            return false;
        }
        if(NeedToBeClose && !MainScript.PlayerDetector.CollisionCheck("Player"))
        {
            return false;
        }
        if (MainScript.inAttack || Time.time < LastAttack + CD - 2)
        {
            return false;
        }
        if (JumpAttack)
        {
            return !MainScript.Grounded;
        }
        if (NeedGrounded && !MainScript.Grounded)
        {
            return false;
        }
        if (!string.IsNullOrEmpty(AnimBoolFromMainAnim) && !MainScript.anim.GetBool(AnimBoolFromMainAnim))
        {
            return false;

        }
        return true;
    }

    public void DamagePlayerYoho()
    {
       // if (MainScript.HoldAnim) return;
        AdditionalAttack();
        if (MainScript.PlayerDetector.CollisionCheck("Player") && !MainScript.Stick.inBackflip && MainScript.Stick.Grounded && !MainScript.Parried)
        {
            AdditionalAttack();
            MainScript.Stick.Health -= DMG;

            float pitch = UnityEngine.Random.Range(0.9f, 1);

            MainScript.AudioMixer.PlayAudio(MainScript.AudioP_Alt, MainScript.Punch_Hit, pitch);
            if (MainScript.TimeMod == null) return;
            StartCoroutine(MainScript.CallHitStop());
            return;
        }
        if (MainScript.FlinchDisPlayer >= MainScript.Distance)
        {
            MainScript.Stick.StickAnim.SetTrigger("Flinch");
            if (MainScript.TimeMod == null) return;
            StartCoroutine(MainScript.CallHitStop());
        }
    }

    public float AirTime;
    public float gravMod;
    public void StallInAir()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        float ogGrav = rb.gravityScale;
        StartCoroutine(AirStall(ogGrav, rb));

    }

    private bool RunningStall;
    private IEnumerator AirStall(float og, Rigidbody2D rb)
    {
        if(RunningStall)
        {
            yield break;
        }
        float mass = rb.mass;
        RunningStall = true;
        float timer = 0;
        //rb.mass /= 2;
        rb.gravityScale = gravMod;
        while(timer <= AirTime)
        {
            if(MainScript.WantRealisticGravity && rb.linearVelocityY <= 0)
            {
                RunningStall = false;

                yield break;
            }
            timer += Time.deltaTime;
            rb.gravityScale = gravMod;
           
            yield return null;
        }
        // rb.mass = mass;
        if (MainScript.WantRealisticGravity && rb.linearVelocityY <= 0)
        {
            RunningStall = false;

            yield break;
        }
        rb.gravityScale = og;
        RunningStall = false;   
        yield break;

    }


   

}
