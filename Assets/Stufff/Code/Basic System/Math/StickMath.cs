using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickMath : MonoBehaviour
{
    public float DistanceCalc(Vector3 p1, Vector3 p2)
    {
        return Vector3.Distance(p1, p2);
    }

    public Vector3 MovePositionToTarget(Vector3 p1, Vector3 target, float speed)
    {
        return Vector3.MoveTowards(p1, target, speed * Time.deltaTime);
    }

    public Vector3 MovePositionToTarget(Vector3 p1, Vector3 target, float speed, Rigidbody2D rb)
    {
        Vector2 Targettt = target - p1;
        Vector2 direction = Targettt.normalized;
        
        return rb.linearVelocity = direction * speed;
       
    }
}
