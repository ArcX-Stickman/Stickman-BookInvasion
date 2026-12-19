using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WebSocketSharp;

public class CollisionChecker : MonoBehaviour
{
    public string Tag;
    private bool Collided;
    private string OgTag;

    private void OnEnable()
    {
        OgTag = Tag;
    }
    private void Start()
    {
        OgTag = Tag;

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (Tag.IsNullOrEmpty()) return;
        if (collision.gameObject.CompareTag(Tag))
        {
            Collided = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (Tag.IsNullOrEmpty()) return;
        if (collision.gameObject.CompareTag(Tag))
        {
            Collided = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (Tag.IsNullOrEmpty()) return;
        if (collision.gameObject.CompareTag(Tag))
        {
            Collided = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (Tag.IsNullOrEmpty()) return;
        if (collision.gameObject.CompareTag(Tag))
        {
            Collided = false;
        }
    }

    public bool CollisionCheck()
    {
        return Collided;
    }

    public bool CollisionCheck(string Check)
    {
        Tag = Check;
        var hits = new List<Collider2D>();
        GetComponent<Collider2D>().Overlap(ContactFilter2D.noFilter, hits);

        foreach (var h in hits)
        {


            if (h.CompareTag(Check))
            {
               // Debug.Log("Collision check" + gameObject.name + "checked" + Tag + "    TRU ");
                return true;

            }


           
        }
        //Debug.Log("Collision check" + gameObject.name + "checked" + Tag + "    : FALSE" );

        return false;
        //col.enabled = false;
        //col.enabled = true;

        //return col.CompareTag(Check);
        //return Collided;
    }

    public bool CollisionCheck(string Check , GameObject yoho)
    {
        Tag = Check;
        var hits = new List<Collider2D>();
        GetComponent<Collider2D>().Overlap(ContactFilter2D.noFilter, hits);

        foreach (var h in hits)
        {


            if (h.CompareTag(Check) && h.gameObject == yoho)
            {
                // Debug.Log("Collision check" + gameObject.name + "checked" + Tag + "    TRU ");
                return true;

            }



        }
        //Debug.Log("Collision check" + gameObject.name + "checked" + Tag + "    : FALSE" );

        return false;
        //col.enabled = false;
        //col.enabled = true;

        //return col.CompareTag(Check);
        //return Collided;
    }




}
