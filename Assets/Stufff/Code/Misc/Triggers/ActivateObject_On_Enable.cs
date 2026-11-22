using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateObject_On_Enable : MonoBehaviour
{
    public GameObject ObjectToActivate;
    public bool WantExactPositionOnStart;
    public bool AlwaysWantFollowPosition;
    public bool Disable;

    private void OnEnable()
    {
        if (!Disable)
        {
            ObjectToActivate.gameObject.SetActive(true);

        }
        else
        {
            ObjectToActivate.gameObject.SetActive(false);

        }
        if (WantExactPositionOnStart)
        {
            ObjectToActivate.transform.position = transform.position;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (!AlwaysWantFollowPosition)
        {
            return;
        }
    }
}
