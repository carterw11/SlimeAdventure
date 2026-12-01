using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public static float timeElapsed = 0.0f;

    void Start()
    {
        
    }

    void Update()
    {
        timeElapsed += Time.deltaTime;
    }

    public static void ResetTime() {
        timeElapsed = 0.0f;
    }
}
