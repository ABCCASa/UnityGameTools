using System;
using UnityEngine;
using UnityEngine.Assertions;

namespace GameTools.UISystem
{
    internal interface IBind
    {
        internal Transform Find(string path = null, bool throwOnNotFound = true);
        internal T Find<T>(string path = null, bool throwOnNotFound = true) where T : Component;
    }
    
    public abstract class ScreenBase<TContainer>:ScreenBase, IBind where TContainer : ContainerBase
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup canvasGroup;
        protected TContainer container { get; private set;}
        private protected void SetOpen(Action onOpen, float fadeTime, TContainer container, string animKey = null)
        {
            Action action = () => {  this.container = container; };
            action += onOpen;
            SetOpen(action, fadeTime, animKey);
        }

        private protected override void RemoveContainer()
        {
            container = null;
        }

        public float alpha
        {
            get => canvasGroup.alpha;
            set => canvasGroup.alpha = value;
        }
        
        private protected override void SetInteractable(bool value) => canvasGroup.interactable = value;
        private protected override void SetOrder(int order) => canvas.sortingOrder = order;

        protected T Find<T>(string path = null, bool throwOnNotFound = true) where T : Component => Find<T>(transform, path, throwOnNotFound);
        protected Transform Find(string path = null, bool throwOnNotFound = true) => Find(transform, path, throwOnNotFound);
        protected override void OnAnimation(string animKey, float progress) => alpha = progress;
        private protected override void SetActive(bool value) => gameObject.SetActive(value);
        
        # region bind
        Transform IBind.Find(string path, bool throwOnNotFound) => Find(path, throwOnNotFound);
        T IBind.Find<T>(string path, bool throwOnNotFound) => Find<T>(path, throwOnNotFound);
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
        #endregion

        #region Bind

        protected virtual bool useAutoBind => true;
        private Action bindAction, unbindAction;
        private protected override void OnUnbind() => unbindAction?.Invoke();
        private protected override void OnBind()
        {
            if (useAutoBind)
            {
                UGUIBind.Bind(this, ref bindAction, ref unbindAction);
                bindAction?.Invoke();
            }
        }
        #endregion
        
    }
    
    internal class StateVersion
    {
        public int version { get; private set; }
        public int nextVersion => ++ version;
    }

    public enum ScreenState { Init, Open, Close, Pause, Dispose }
    [DisallowMultipleComponent]
    public abstract partial class ScreenBase: MonoBehaviour
    {
        internal ScreenBase() { }
        private bool _globalInteractable, _selfInteractable;
        private bool globalInteractable
        {
            set
            {
                _globalInteractable = value;
                SetInteractable(_globalInteractable && _selfInteractable);
            }
        }
        
        private bool selfInteractable
        {
            set
            {
                _selfInteractable = value;
                SetInteractable(_globalInteractable && _selfInteractable);
            }
        }
        
        public ScreenState state { get; private set; } = ScreenState.Init;
        private IAnimationHandler _animationHandler;
        private IAnimationHandler animationHandler
        {
            get
            {
                if (_animationHandler != null && _animationHandler.isComplete) _animationHandler = null;
                return _animationHandler;
            }
            set
            {
                Assert.IsTrue(_animationHandler?.isComplete ?? true); // 动画被替换时已经完成
                _animationHandler = null;
                if (value != null && !value.isComplete) _animationHandler = value;
            }
        }
        
        private readonly StateVersion stateVersion = new();
        public bool isFade => animationHandler != null;
        protected abstract bool blockInput { get; }

        protected virtual void OnInit() { }
        protected virtual void OnClose() { }
        protected virtual void OnPause() { }
        protected virtual void OnResume() { }
        protected virtual void OnDispose() { }
        
        public void CompleteAnimation()
        {
            animationHandler?.CompleteAnimation();
        }

        public void SpeedUpAnimation(float fadeTime)
        {
            animationHandler?.SpeedUpAnimation(fadeTime);
        }

        private void CancelAnimation()
        {
            animationHandler?.CancelAnimation();
        }

        internal void SetInit()
        {  
            if (state != ScreenState.Init) throw new InvalidOperationException("cannot dispose a screen when state is not close");
            state = ScreenState.Close;
            selfInteractable = false;
            globalInteractable = false;
            SetActive(false);
            SafeCall(OnInit);
            SafeCall(OnBind);
        }

        private protected virtual void OnBind() {  }
        private protected virtual void OnUnbind() { }

        internal void SetDispose()
        {
            if (state != ScreenState.Close) throw new InvalidOperationException("cannot dispose a screen when state is not close");
            if(isFade) throw new InvalidOperationException("cannot dispose a screen when state is fade");
            state = ScreenState.Dispose;
            SafeCall(OnUnbind);
            SafeCall(OnDispose);
            Destroy(gameObject);
        }

        private protected void SetOpen(Action onOpen, float fadeTime, string animKey = null)
        {
            if (state != ScreenState.Close) throw new InvalidOperationException("cannot open screen when state is not close");
            int version = stateVersion.nextVersion;
            state = ScreenState.Open;
            SetActive(true);
            animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, true, 
                (progress) => OnAnimation(animKey, progress),
                () =>
                {
                    if (stateVersion.version != version) return;
                    selfInteractable = true;
                }); 
            SafeCall(onOpen);
            animationHandler?.StartAnimation(); 
        }
        
        internal void SetClose(float fadeTime = -1, string animKey = null, Action callback = null)
        {
            if (state != ScreenState.Open && state != ScreenState.Pause) throw new InvalidOperationException("cannot close screen when state is close");
            CancelAnimation();
            int version = stateVersion.nextVersion;
            if (state != ScreenState.Open) fadeTime = -1;
            state = ScreenState.Close;
            selfInteractable = false;
            animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, false, 
                (progress) => OnAnimation(animKey, progress),
                () =>
                {
                    if (stateVersion.version != version) return;
                    SetActive(false);
                    callback?.Invoke(); 
                });

            RemoveContainer();
            SafeCall(OnClose);
            animationHandler.StartAnimation();
        }


        private protected abstract void RemoveContainer();

        internal void SetPause(float fadeTime = -1, string animKey = null, Action callback = null)
        {
            if (state != ScreenState.Open) throw new InvalidOperationException("cannot pause screen when state is not open");
            CancelAnimation();
            int version = stateVersion.nextVersion;
            state = ScreenState.Pause;
            selfInteractable = false;
            animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, false, 
                (progress) => OnAnimation(animKey, progress),
                () =>
                {
                    if (stateVersion.version != version) return;
                    SetActive(false);
                    callback?.Invoke(); 
                });
            SafeCall(OnPause);
            animationHandler?.StartAnimation();
        }

        internal void SetResume(float fadeTime = -1, string animKey = null)
        {
            if (state != ScreenState.Pause) throw new InvalidOperationException("cannot resume screen when state is not pause");
            CancelAnimation();
            int version = stateVersion.nextVersion;
            state = ScreenState.Open;
            SetActive(true);
            animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, true, 
                (progress) => OnAnimation(animKey, progress),
                () =>
                {
                    if (stateVersion.version != version) return;
                    selfInteractable = true;
                });
            SafeCall(OnResume);
            animationHandler?.StartAnimation();
        }
     
        private void SafeCall(Action action)
        {
            try { action?.Invoke(); }
            catch (Exception e) { Debug.LogException(e, this); }
        }

        protected abstract void OnAnimation(string animKey, float progress);
        private protected abstract void SetInteractable(bool value);
        private protected abstract void SetOrder(int order);
        private protected abstract void SetActive(bool value);
        
        internal void UpdateInteractable(ref bool value)
        {
            if (state != ScreenState.Open && !isFade) return;
            globalInteractable = value;
            if (blockInput) value = false;
        }

        internal void UpdateOrder(ref int order)
        {
            SetOrder(order);
            order++;
        }
    }
}
