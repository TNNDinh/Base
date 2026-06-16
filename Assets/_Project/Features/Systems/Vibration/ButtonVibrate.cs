using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts._2.BUS.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace MergeTwo
{
    public class ButtonVibrate : MonoBehaviour
    {
        private Button buttonClick;

        // Start is called before the first frame update
        void Start()
        {
            // try
            // {
            buttonClick = GetComponent<Button>();

            if (buttonClick == null)
            {
                return;
            }
            buttonClick.onClick.AddListener(Vibrate);
            // }
            // catch (Exception e)
            // {
            //    Debug.Log("game object  " + this.gameObject.name);
            // }

        }

        private void Vibrate()
        {
            // VibrateManager.Vibrate((long)(DataManager.GameFeelConfig.vibrateButton * 1000f),
            //     DataManager.GameFeelConfig.vibrateButtonAmpli);
        }
    }
}