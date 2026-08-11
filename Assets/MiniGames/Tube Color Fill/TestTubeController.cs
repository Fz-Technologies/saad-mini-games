using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace TubeColorFill
{
    public class TestTubeController : MonoBehaviour, IPointerClickHandler
    {
        public List<Image> colorLayers = new List<Image>();
        public Image tubeBackground;
        public int capacity = 4;
        public int tubeIndex;
        public bool isLocked = false;
        public GameObject lockedIcon;
        
        [Header("Runtime State")]
        public List<ColorType> colors = new List<ColorType>();
        
        private bool isSelected = false;
        private Vector3 originalScale;
        private Vector3 originalPosition;
        
        void Start()
        {
            originalScale = transform.localScale;
            originalPosition = transform.localPosition;
            if (tubeBackground == null)
                tubeBackground = GetComponent<Image>();
        }
        
        public void Setup(int index)
        {
            tubeIndex = index;
            originalScale = transform.localScale;
            originalPosition = transform.localPosition;
            
            // Get all layer images from children
            colorLayers.Clear();
            for (int i = 1; i <= 4; i++)
            {
                Transform layer = transform.Find("layer " + i);
                if (layer != null)
                {
                    Image img = layer.GetComponent<Image>();
                    if (img != null)
                        colorLayers.Add(img);
                }
            }
            
            UpdateVisuals();
        }
        
        public void AddColor(ColorType color)
        {
            if (colors.Count < capacity)
            {
                colors.Add(color);
                UpdateVisuals();
            }
        }
        
        public ColorType RemoveTopColor()
        {
            if (colors.Count > 0)
            {
                ColorType color = colors[colors.Count - 1];
                colors.RemoveAt(colors.Count - 1);
                UpdateVisuals();
                return color;
            }
            return ColorType.None;
        }
        
        public ColorType GetTopColor()
        {
            if (colors.Count > 0)
                return colors[colors.Count - 1];
            return ColorType.None;
        }
        
        public int GetTopColorCount()
        {
            if (colors.Count == 0) return 0;
            
            ColorType topColor = GetTopColor();
            int count = 0;
            for (int i = colors.Count - 1; i >= 0; i--)
            {
                if (colors[i] == topColor)
                    count++;
                else
                    break;
            }
            return count;
        }
        
        public bool IsEmpty()
        {
            return colors.Count == 0;
        }
        
        public bool IsFull()
        {
            return colors.Count >= capacity;
        }
        
        public bool IsSorted()
        {
            // Empty tube is not considered sorted for win condition
            if (colors.Count == 0) return false;
            
            // Must have exactly 4 layers to be sorted
            if (colors.Count != capacity) return false;
            
            // All colors must be the same
            ColorType firstColor = colors[0];
            foreach (ColorType color in colors)
            {
                if (color != firstColor)
                    return false;
            }
            return true;
        }
        
        public void UpdateVisuals()
        {
            // Hide all layers first
            foreach (Image layer in colorLayers)
            {
                layer.enabled = false;
            }
            
            // Show layers based on colors list
            for (int i = 0; i < colors.Count && i < colorLayers.Count; i++)
            {
                colorLayers[i].enabled = true;
                colorLayers[i].sprite = GameManager.Instance.GetColorSprite(colors[i], i + 1);
            }
        }
        
        public void SetSelected(bool selected)
        {
            isSelected = selected;
            if (selected)
            {
                // Move up more when selected
                transform.localPosition = originalPosition + new Vector3(0, 50, 0);
                transform.localScale = originalScale * 1.05f;
            }
            else
            {
                transform.localPosition = originalPosition;
                transform.localScale = originalScale;
            }
        }
        
        public void OnPointerClick(PointerEventData eventData)
        {
            if (isLocked)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnLockedTubeClicked();
                }
                return;
            }
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnTubeClicked(this);
            }
        }
    }
}
