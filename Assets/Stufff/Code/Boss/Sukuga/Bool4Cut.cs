using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using System;

public class Bool4Cut : MonoBehaviour
{
    public VideoPlayer player;
    [SerializeField] private double timerThing;
    [SerializeField] private double VidDur;
    public bool CUT;
    public GameObject CUTS;

    void OnEnable()
    {
        player.loopPointReached += OnVideoEnd;
    }

    void OnDisable()
    {
        player.loopPointReached -= OnVideoEnd;
    }

    void Update()
    {
        if (!player.isPrepared || player.length <= 0)
            return;

        VidDur = player.length;       
        timerThing = player.time;

        if (player.time + 0.1 >= VidDur)
            EndCutscene();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        EndCutscene();
    }

    void EndCutscene()
    {
        if (CUT) return;
        CUTS.gameObject.SetActive(false);
        CUT = true;
        this.enabled = false;
    }
}