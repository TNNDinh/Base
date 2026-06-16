using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MergeTwo
{
    public class UILayoutAdjuster : MonoBehaviour
    {
        [SerializeField] private LayoutElement layoutElement;
        [SerializeField] private float referenceMinHeight = 130f; // minHeight tại độ phân giải tham chiếu
        [SerializeField] private Vector2 referenceResolution = new Vector2(1080, 2400); // Độ phân giải tham chiếu

        private void Start()
        {
            AdjustMinHeight();
        }

#if UNITY_EDITOR
        private void Update()
        {
            AdjustMinHeight();
        }
#endif

        private void AdjustMinHeight()
        {
            if (layoutElement == null) return;
            
            float currentHeight = Screen.height;
            float referenceHeight = referenceResolution.y;

            float scaleFactor = currentHeight / referenceHeight;

            float adjustedMinHeight = referenceMinHeight * scaleFactor;
            layoutElement.preferredHeight = adjustedMinHeight;
        }
    }
}