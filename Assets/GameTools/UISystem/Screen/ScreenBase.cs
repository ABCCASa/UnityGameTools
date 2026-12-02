using System;
using UnityEngine;
using UnityEngine.Assertions;

namespace GameTools.UISystem
{
    internal class StateVersion
    {
        public int version { get; private set; }
        public int nextVersion => ++ version;
    }

    public enum ScreenState { Init, Open, Close, Pause, Dispose }
  
    [DisallowMultipleComponent]
    public abstract class ScreenBase: MonoBehaviour, IContainerItem
    {
        internal ScreenBase() { }
        private ListContainer parentContainer;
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
            SafeCall(OnBeforeInit);
            SafeCall(OnInit);
        }

        private protected virtual void OnBeforeInit() {  }
        private protected virtual void OnBeforeDispose() { }

        internal void SetDispose()
        {
            if (state != ScreenState.Close) throw new InvalidOperationException("cannot dispose a screen when state is not close");
            if(isFade) throw new InvalidOperationException("cannot dispose a screen when state is not close");
            state = ScreenState.Dispose;
            SafeCall(OnBeforeDispose);
            SafeCall(OnDispose);
            Destroy(gameObject);
        }

        private protected void SetOpen(Action onOpen, float fadeTime, ListContainer container, string animKey = null)
        {
            if (state != ScreenState.Close) throw new InvalidOperationException("cannot open screen when state is not close");
            CancelAnimation();
            int version = stateVersion.nextVersion;
            state = ScreenState.Open;
            SetActive(true);
            parentContainer = container; 
            SafeCall(onOpen);
            if (stateVersion.version != version) return; 
            animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, true, 
                (progress) => OnAnimation(animKey, progress),
                () =>
                {
                    if (stateVersion.version != version) return;
                    selfInteractable = true;
                });
        }
        
        internal void SetClose(float fadeTime = -1, string animKey = null, Action callback = null)
        {
            if (state != ScreenState.Open && state != ScreenState.Pause) throw new InvalidOperationException("cannot close screen when state is close");
            CancelAnimation();
            int version = stateVersion.nextVersion;
            ScreenState previousState = state;
            state = ScreenState.Close;
            selfInteractable = false;
            SafeCall(OnClose);
            parentContainer = null;
            if (stateVersion.version != version) return;
            if (previousState == ScreenState.Open)
            {
                animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, false, 
                    (progress) => OnAnimation(animKey, progress),
                    () =>
                    {
                        if (stateVersion.version != version) return;
                       SetActive(false);
                        callback?.Invoke(); 
                    });
            } 
            else
            {
                SetActive(false);
                SafeCall(callback);
            }
        }

        internal void SetPause(float fadeTime = -1, string animKey = null, Action callback = null)
        {
            if (state != ScreenState.Open) throw new InvalidOperationException("cannot pause screen when state is not open");
            CancelAnimation();
            int version = stateVersion.nextVersion;
            state = ScreenState.Pause;
            selfInteractable = false;
            SafeCall(OnPause);
            if(stateVersion.version != version) return; 
            animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, false, 
                (progress) => OnAnimation(animKey, progress),
                () =>
                {
                    if (stateVersion.version != version) return;
                    SetActive(false);
                    callback?.Invoke(); 
                });
        }

        internal void SetResume(float fadeTime = -1, string animKey = null)
        {
            if (state != ScreenState.Pause) throw new InvalidOperationException("cannot resume screen when state is not pause");
            CancelAnimation();
            int version = stateVersion.nextVersion;
            state = ScreenState.Open;
            SetActive(true);
            SafeCall(OnResume);
            if(stateVersion.version != version) return; 
            animationHandler = UIAnimationManager.Instance.RegisterAnimation(fadeTime, true, 
                (progress) => OnAnimation(animKey, progress),
                () =>
                {
                    if (stateVersion.version != version) return;
                    selfInteractable = true;
                });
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
        
        void IContainerItem.UpdateInteractable(ref bool value)
        {
            if (state != ScreenState.Open && !isFade) return;
            globalInteractable = value;
            if (blockInput) value = false;
        }

        void IContainerItem.UpdateOrder(ref int order)
        {
            SetOrder(order);
            order++;
        }

        #region 访问Container
        public T OpenScreen<T>(float fadeTime, string animKey = null, bool addAbove = true, bool relative = false) where T : UIScreen
        {
            return parentContainer.Open<T>(fadeTime, animKey, addAbove, relative?this:null);
        }
        
        public TScreen OpenScreen<TScreen, TParam>(TParam param, float fadeTime, string animKey = null, bool addAbove = true, bool relative = false) where TScreen : UIScreen<TParam>
        {
            return parentContainer.Open<TScreen, TParam>(param, fadeTime, animKey, addAbove, relative?this:null);
        }
        
        public void ChangeOrder(bool addAbove = true, ScreenBase relative = null) =>  parentContainer.ChangeOrder(this, addAbove, relative);

        public void Pause(float fadeTime = -1, string animKey = null) => parentContainer.Pause(this, fadeTime, animKey);

        public void Resume(float fadeTime = -1, string animKey = null) => parentContainer.Resume(this, fadeTime, animKey);
        
        public void Close(float fadeTime = -1, string animKey = null) => parentContainer.Close(this, fadeTime, animKey);
        #endregion
    }
}
