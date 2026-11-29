using System;
using UnityEngine;

using UnityEngine.UIElements;

namespace GameTools.UISystem
{
     
    [RequireComponent(typeof(UIDocument))]
    public abstract class UIToolkitScreen:UIScreen
    {
        [SerializeField] private UIDocument document;
        public VisualElement root => document.rootVisualElement;
        
        public float alpha
        {
            get =>root.style.opacity.value;
            set => root.style.opacity=value;
        }
        
        private protected override void SetInteractable(bool value)
        {
            root.SetEnabled(value);
        }

        private protected override void SetOrder(int order)
        {
            document.sortingOrder = order;
        }
        
        private protected override void SetActive(bool value)
        {
            root.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
        }

        protected override void OnAnimation(string animKey, float progress)
        {
            alpha = progress;
        }
    }
    
    
    [RequireComponent(typeof(UIDocument))]
    public abstract class UIToolkitScreen<TParam>: UIScreen<TParam>
    {
        [SerializeField] private UIDocument document;
        public VisualElement root => document.rootVisualElement;
        
        public float alpha
        {
            get =>root.style.opacity.value;
            set => root.style.opacity=value;
        }
        
        private protected override void SetInteractable(bool value)
        {
            root.SetEnabled(value);
        }

        private protected override void SetOrder(int order)
        {
            document.sortingOrder = order;
        }
        
        private protected override void SetActive(bool value)
        {
            root.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
        } 
        protected override void OnAnimation(string animKey, float progress)
        {
            alpha = progress;
        }
    }
}