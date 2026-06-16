using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._Project.Core.Extensions.UI
{
    public class UI_TransformRandom : MonoBehaviour
    {
        [SerializeField]
        [TabGroup("Cấu hình")]
        private bool IsRandomX;

        [SerializeField]
        [TabGroup("Cấu hình")]
        private bool IsRandomY;

        [SerializeField]
        [TabGroup("Cấu hình")]
        private bool IsRandomZ;

        [ShowIf("@IsRandomX == false")]
        [SerializeField]
        [TabGroup("Cấu hình")]
        private float XValue;

        [ShowIf("@IsRandomY == false")]
        [SerializeField]
        [TabGroup("Cấu hình")]
        private float YValue;

        [ShowIf("@IsRandomZ == false")]
        [SerializeField]
        [TabGroup("Cấu hình")]
        private float ZValue;

        private void Start()
        {
            XValue = IsRandomX ? Random.Range(0f, 360f) : XValue;
            YValue = IsRandomY ? Random.Range(0f, 360f) : YValue;
            ZValue = IsRandomZ ? Random.Range(0f, 360f) : ZValue;

            transform.localRotation = Quaternion.Euler(XValue, YValue, ZValue);
        }
    }
}