using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICtrl : MonoBehaviour
{
    [Header("Accel")]
    public Text AccelerationTxt;

    public void SetAcceleration(float Amt)
    {
        if (!AccelerationTxt)
            return;

        AccelerationTxt.text = Amt.ToString();
    }
}
