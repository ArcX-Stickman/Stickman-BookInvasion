using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    public GameObject Obj;
    public float CD;
    private float LastCD;
    public AudioSource AudioP;
    public AudioClip AudioClip;
    public bool Objecpooling;
    public GameObject[] RandomGameObjectList;
    void Update()
    {
        if(Time.time >= CD + LastCD )
        {
            LastCD = Time.time;
            if(AudioP != null )
            {
                if(AudioP != null)
                {
                    AudioP.PlayOneShot(AudioP.clip);
                    AudioP.pitch = UnityEngine.Random.Range(0.5f, 1.4f);
                }
               
            }
            if(RandomGameObjectList.Length  > 0)
            {
                SpawnIT(RandomGameObjectList[UnityEngine.Random.Range(0, RandomGameObjectList.Length)]);
                return;
            }
            SpawnIT();
        }
    }

    public void SpawnIT()
    {
        if (Objecpooling)
        {
           GameObject Ob = ObjectPooler.SpawnObj(Obj, transform.position, Quaternion.identity);
           return;

        }
        GameObject MinionC = Instantiate(Obj, transform.position, Quaternion.identity);
    }

    public void SpawnIT(GameObject Obj)
    {
        if (Objecpooling)
        {
            GameObject Ob = ObjectPooler.SpawnObj(Obj, transform.position, Quaternion.identity);
            return;

        }
        GameObject MinionC = Instantiate(Obj, transform.position, Quaternion.identity);
    }
}
