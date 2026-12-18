using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using WebSocketSharp;
using static Unity.Cinemachine.CinemachineTriggerAction.ActionSettings;

public class UniversalEnemyScriptAttach_Movesets : MonoBehaviour
{
    public string AttackName;
    public string AnimName;
    public float CD;
    public float LastAttack;
    public UniversalEnemyScript MainScript;


    // Settings
    public bool NeedGrounded;
    public float Knockback;
    public string SpecificStickAnim;
    
    void Update()
    {
        if (CanAttack())
        {
            LastAttack = Time.time;
            Attack();
        }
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
        if (NeedGrounded && !MainScript.Grounded) return false;
        return !MainScript.inAttack && LastAttack + CD <= Time.time;
    }

    public void DamagePlayer(float DMG)
    {
        if (MainScript.HoldAnim) return;

        if (MainScript.PlayerDetector.CollisionCheck("Player") && !MainScript.Stick.inBackflip && MainScript.Stick.Grounded && !MainScript.Parried)
        {
            AdditionalAttack();
            MainScript.Stick.Health -= DMG;
          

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
}
