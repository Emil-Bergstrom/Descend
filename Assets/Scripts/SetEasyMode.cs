using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetEasyMode : MonoBehaviour
{
    // Start is called before the first frame update
    public static float setEasyMode(bool isEasyMode, float allMax)
    {
        return isEasyMode ? allMax * (3.0f / 5.0f) : allMax;
    }
}
