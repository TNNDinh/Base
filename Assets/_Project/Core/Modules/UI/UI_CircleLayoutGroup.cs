using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Modules.UI
{
    public class UI_CircleLayoutGroup : MonoBehaviour
    {
        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Đường kính")]
        private float _diameter = 10f;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Tự cộng thêm nửa góc")]
        private bool _autoBonusAngle;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Góc cộng thêm")]
        private float _angleBonus;

        private List<Transform> items;

        private void Awake()
        {
            OnValidate();
        }

        //UI_CircleLayoutGroup()
        //{
        //    EditorApplication.hierarchyChanged -= OnChangeChild;
        //    EditorApplication.hierarchyChanged += OnChangeChild;
        //}

        //private void OnChangeChild()
        //{
        //    if (Selection.activeGameObject == null || (Selection.activeGameObject != this.gameObject && !Selection.activeGameObject.transform.IsChildOf(transform)))
        //    {
        //        return;
        //    }

        //    OnValidate();
        //}

        [Button("Refresh")]
        public void OnValidate()
        {
            items = new();
            foreach (Transform t in transform)
            {
                items.Add(t);
            }

            if (items.Count > 0)
            {
                ArrangeItems();
            }
        }

        public void InitData(GameObject item)
        {
            item.transform.SetParent(transform);
            items.Add(item.transform);
        }

        public void ArrangeItems()
        {
            // Tính góc giữa các phần thưởng
            var angleDelta = 360f / items.Count;

            // Vị trí ban đầu của phần thưởng đầu tiên
            var startAngle = 0f;

            // Tự căn chỉnh theo góc setting sẵn
            var autoBonusAngle = 0f;
            if (_autoBonusAngle)
            {
                autoBonusAngle = angleDelta / 2;
            }

            // Sắp xếp từng phần thưởng
            for (int i = 0; i < items.Count; i++)
            {
                // Góc của phần thưởng hiện tại
                var angle = startAngle - i * angleDelta + _angleBonus + (_autoBonusAngle ? autoBonusAngle : 0);

                // Tính toán vị trí dựa trên góc
                var x = _diameter * Mathf.Cos(angle * Mathf.Deg2Rad) / 2f;
                var y = _diameter * Mathf.Sin(angle * Mathf.Deg2Rad) / 2f;

                // Đặt phần thưởng vào vị trí tính được
                items[i].transform.localPosition = new Vector3(x, y, 0f);
            }
        }

        public void SetAngleBonus(float value)
        {
            _angleBonus = value;
            ArrangeItems();
        }

        public void SetDiameter(float value)
        {
            _diameter = value;
        }

        public float GetDiameter() => _diameter;

        public float GetAngleBonus() => _angleBonus;

        public void SetAutoBonusAngle(bool isBonus)
        {
            _autoBonusAngle = isBonus;
            ArrangeItems();
        }

        public int GetItemCount() => items.Count;
    }
}