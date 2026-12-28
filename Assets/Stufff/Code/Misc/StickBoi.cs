using UnityEngine;

public class StickBoi : MonoBehaviour
{

    public CharacterController Controller;

    float horizontalMove = 0;

    public float Speed = 0;

    public bool jump = false;

    public Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // this was jus for the dev log video my real script is way more stupid
    }

    // Update is called once per frame
    void Update()
    {


        horizontalMove = Input.GetAxisRaw("Horizontal") * Speed;

        if (Input.GetButtonDown("Jump"))
        {
            jump = true;
        }
    }
}

//    private void FixedUpdate()
//    {
////        Controller.Move(horizontalMove * Time.fixedDeltaTime,false, jump);
//        Vector3 bruh = new Vector3(horizontalMove * Time.fixedDeltaTime, false, jump);
//        jump = false;


//        if(horizontalMove != 0)
//        {
//            anim.SetBool("Move", true);
//        }
//        if (jump)
//        {
//            anim.SetBool("Jump", true);
//        }
//        else
//        {
//            anim.SetBool("Jump",false);
//        }
//    }
//}
