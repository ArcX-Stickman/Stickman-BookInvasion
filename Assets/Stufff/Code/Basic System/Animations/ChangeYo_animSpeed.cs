using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeYo_animSpeed : MonoBehaviour
{
    public float Speed;
    public Animator Animator;

    private void Start()
    {
        Animator = GetComponent<Animator>();
    }
    void Update()
    {
        Animator.speed = Speed;
    }
}
