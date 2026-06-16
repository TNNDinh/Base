using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    /// <summary>
    /// Mở rộng LayoutElement, thêm max height
    /// </summary>
    [RequireComponent(typeof(LayoutElement))]
    internal class UI_LayoutElementExtension : UIBehaviour, ILayoutElement
    {
        public float MaxHeight = 100;
        public float MaxWidth = 100;
        public RectTransform ContentToGrowWith;

        public int LayoutPriority = 10;

        LayoutElement m_LayoutElement;
        private float m_Preferredheight;
        private float m_Preferredwidth;

        public float minWidth => m_LayoutElement.minWidth;
        public float preferredWidth => m_Preferredwidth;
        public float flexibleWidth => m_LayoutElement.flexibleWidth;
        public float minHeight => m_LayoutElement.minHeight;
        public float preferredHeight => m_Preferredheight;
        public float flexibleHeight => m_LayoutElement.flexibleHeight;
        public int layoutPriority => LayoutPriority;

        public void CalculateLayoutInputHorizontal()
        {
            if (m_LayoutElement == null)
            {
                m_LayoutElement = GetComponent<LayoutElement>();
            }

            float contentWidth = ContentToGrowWith.sizeDelta.x;

            if (contentWidth < MaxWidth)
            {
                m_Preferredwidth = contentWidth;
            }
            else
            {
                m_Preferredwidth = MaxWidth;
            }
        }

        public void CalculateLayoutInputVertical()
        {
            if (m_LayoutElement == null)
            {
                m_LayoutElement = GetComponent<LayoutElement>();
            }

            float contentHeight = ContentToGrowWith.sizeDelta.y;

            if (contentHeight < MaxHeight)
            {
                m_Preferredheight = contentHeight;
            }
            else
            {
                m_Preferredheight = MaxHeight;
            }
        }
    }
}