using System.ComponentModel;
using UnityEngine;

public class UniversalDiverScript : MonoBehaviour
{

    public float DiveSpeed;
    public float Damage;
    public float Speed;
    public AudioSource AudioP;
    public AudioClip AudioClip;
    public AnimationClip DeathClip;
    public Animator anim;
    public AnimationClip CloseAnim;
    public CollisionChecker PlayerDetec;
    public StickCinematicUniversal Stick;
    public float InitialForce;
    public Rigidbody2D rb;
    public StickMath Math;
    public AnimationClip StickHurt;
    void Start()
    {
        float scaleBoi = Mathf.Sign(transform.localScale.x);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.right * -scaleBoi * InitialForce, ForceMode2D.Impulse);
    }

    void Update()
    {
        Leap();
        AnimationManager();
    }

    public void AnimationManager()
    {
        if (PlayerDetec.CollisionCheck("Player"))
        {
            //  Debug.Log("Touch Player");
            if (CloseAnim != null && !CloseAnimPlayed)
            {
                CloseAnimPlayed = true;
                anim.CrossFade(CloseAnim.name, 0, 0);
            }
        }
    }

    private bool CloseAnimPlayed;
    public void Leap()
    {
        Vector3 temp = Math.MovePositionToTarget(transform.position, Stick.transform.position, Speed, rb);
        Vector2 finalV = new Vector2(temp.x, rb.linearVelocity.y);
        rb.linearVelocity = finalV;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Dead();
        }
    }

    public bool DeadDone;
    public void Dead()
    {
        if (DeadDone)
        {
            return;
        }
        DeadDone = true;
        Debug.Log("Death");
        anim.CrossFade(DeathClip.name, 0.1f, 0);
        Stick.StickAnim.CrossFade(StickHurt.name, 0, 0);
        Debug.Log("try played " + DeathClip.name + " animator: " + anim);
        Stick.Health -= Damage;

    }

}