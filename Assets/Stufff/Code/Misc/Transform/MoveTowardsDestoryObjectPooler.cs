using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveTowardsDestoryObjectPooler : MonoBehaviour
{
    public float speed;
    public Transform FinalPos;
    public float MinDis;
    public bool FollowX;
    void Start()
    {
        
    }

    void Update()
    {
        if(Distance() >= MinDis)
        {
            if(FollowX)
            {
                Vector3 temp = new Vector3(FinalPos.position.x, transform.position.y, transform.position.z);
                transform.position =  Vector3.MoveTowards(transform.position, temp, speed * Time.deltaTime);
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, FinalPos.position, speed * Time.deltaTime);

            }
        }

        if(MinDis >= Distance())
        {
            ObjectPooler.ReturnObjectToPool(gameObject);
            Debug.Log("reach");
        }
    }

    public float Distance()
    {
        if(FollowX)
        {
            Vector2 temp = new Vector2(FinalPos.position.x, transform.position.y);
            return Vector2.Distance(transform.position, temp);
        }
        else
        {
            return Vector2.Distance(transform.position, FinalPos.position);

        }
    }
}
