using System;
using UnityEngine;


namespace GameTools.UISystem
{

    internal interface IBind
    {
        internal Transform Find(string path = null, bool throwOnNotFound = true);
        internal T Find<T>(string path = null, bool throwOnNotFound = true) where T : Component;
    }


    public abstract class UGUIScreen:UIScreenBase, IBind
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup canvasGroup;

        public float alpha
        {
            get => canvasGroup.alpha;
            set => canvasGroup.alpha = value;
        }

        private protected override void SetInteractable(bool value)
        {
            canvasGroup.interactable = value;
        }

        private protected override void SetOrder(int order)
        {
            canvas.sortingOrder = order;
        }
        Transform IBind.Find(string path, bool throwOnNotFound) => Find(path,throwOnNotFound);
        T IBind.Find<T>(string path, bool throwOnNotFound)=> Find<T>(path,throwOnNotFound);
       
        protected T Find<T>(string path = null, bool throwOnNotFound = true) where T : Component => Find<T>(transform, path, throwOnNotFound);
        protected Transform Find(string path = null, bool throwOnNotFound = true) =>Find(transform, path, throwOnNotFound);

        protected override void OnAnimation(string animKey, float progress)
        {
            alpha = progress;
        }

        internal static Transform Find(Transform transform, string path = null, bool throwOnNotFound = true)
        {
            if (string.IsNullOrEmpty(path)) return transform;
            Transform target = transform.Find(path);
            if (target != null) return target;
            if (throwOnNotFound) throw new Exception($"cannot find the object in path({path})");
            return null;
        }
       internal static T Find<T>(Transform transform, string path = null, bool throwOnNotFound = true) where T : Component
        {
            Transform trans = Find(transform, path, throwOnNotFound);
            T target = trans?.GetComponent<T>();
            if (target != null) return target;
            if (throwOnNotFound) throw new Exception($"cannot find the component({typeof(T)}) in path({path})");
            return null;
        }

        protected virtual bool useAutoBind => true;
        private Action bindAction, unbindAction;
        private protected override void OnBeforeDispose()
        {
            unbindAction?.Invoke();
        }

        private protected override void OnBeforeInit()
        {
            if (useAutoBind)
            {
                UGUIBind.Bind(this, ref bindAction, ref unbindAction);
                bindAction?.Invoke();
            }
        }

        private protected override void SetActive(bool value)
        {
            gameObject.SetActive(value);
        }
    }
    
    
    public abstract class UGUIScreen<TParam>: UIScreenBase<TParam>, IBind
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup canvasGroup;

        public float alpha
        {
            get => canvasGroup.alpha;
            set => canvasGroup.alpha = value;
        }

        private protected override void SetInteractable(bool value)
        {
            canvasGroup.interactable = value;
        }

        private protected override void SetOrder(int order)
        {
            canvas.sortingOrder = order;
        }
        protected override void OnAnimation(string animKey, float progress)
        {
            alpha = progress;
        }

        protected internal T Find<T>(string path = null, bool throwOnNotFound = true) where T : Component => UGUIScreen.Find<T>(transform, path, throwOnNotFound);
        protected internal Transform Find(string path = null, bool throwOnNotFound = true) => UGUIScreen.Find(transform, path, throwOnNotFound);
        
        Transform IBind.Find(string path, bool throwOnNotFound) => Find(path,throwOnNotFound);
        T IBind.Find<T>(string path, bool throwOnNotFound)=> Find<T>(path,throwOnNotFound);
        
        protected virtual bool useAutoBind => true;
        private Action bindAction, unbindAction;
        private protected override void OnBeforeDispose()
        {
            unbindAction?.Invoke();
        }

        private protected override void OnBeforeInit()
        {
            if (useAutoBind)
            {
                UGUIBind.Bind(this, ref bindAction, ref unbindAction);
                bindAction?.Invoke();
            }
        }
        private protected override void SetActive(bool value)
        {
            gameObject.SetActive(value);
        }
    }
}