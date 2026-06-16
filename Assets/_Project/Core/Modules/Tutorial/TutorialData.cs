// using System.Collections;
// using System.Collections.Generic;
// using DG.Tweening;
// using UnityEngine;
//
// public class TutorialData : MonoBehaviour
// {
//     public int Order;
//
//     public bool IsDone
//     {
//         set
//         {
//             isDone = value;
//             if (isDone) DataPlayer.GetModule<PlayerTutorial>().SetStep(Order + 1);
//         }
//         get => isDone;
//     }
//
//     private bool isDone;
//     private RectTransform hand;
//     private GameObject bg;
//
//     public GameObject BackGround
//     {
//         get => bg;
//     }
//
//     public RectTransform Hand
//     {
//         get => hand;
//     }
//
//     //public float time = 0;
//     public virtual void SetupTut(RectTransform handTut, GameObject bg)
//     {
//         this.bg = bg;
//         hand = handTut;
//         gameObject.SetActive(true);
//         Invoke("Setup", 0.3f);
//     }
//
//     public virtual void Setup()
//     {
//     }
//
//     public virtual void OnSuccess()
//     {
//         
//     }
//     
//     public virtual bool CanTut()
//     {
//         return true;
//     }
//
//     public virtual void CheckIfHappening()
//     {
//         if (IsDone)
//         {
//             TutorialContainer.CompletedTutorial();
//         }
//     }
// }