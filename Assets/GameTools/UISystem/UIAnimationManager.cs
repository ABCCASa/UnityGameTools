using System;
using System.Collections.Generic;
using GameTools.Singletons;
using UnityEngine;

namespace GameTools.UISystem
{

   

    internal interface IAnimationHandler
    {
        public bool isComplete { get; }
        public void SpeedUpAnimation(float fadeTime, bool immediate=true);
        public void CompleteAnimation(bool immediate=true);
        public void CancelAnimation();
        public void StartAnimation();
    }

    internal class UIAnimationManager : MonoLazySingleton<UIAnimationManager>
    {
        private enum AnimationState { Init, Playing, Complete }
        private class AnimationHandler : IAnimationHandler
        {
            public AnimationState state { get; private set; } =  AnimationState.Init;
            public bool isComplete => state == AnimationState.Complete;
            private const float MinTime = 1 / 120f;
            private readonly bool forward;
            private float fadeTime;
            private float progress;
            private int lastUpdateFrame;
            private readonly Action<float> animation;
            private Action onComplete;

            public AnimationHandler(float fadeTime, bool forward, Action<float> animation, Action onComplete)
            {
                this.onComplete = SafeCall(onComplete);
                this.animation = SafeCall(animation);
                this.forward = forward;
                this.fadeTime = fadeTime;
                progress = 0;
                
            }

            
            private void OnComplete()
            {
                state = AnimationState.Complete;
                animation?.Invoke(forward ? 1 : 0);
                onComplete?.Invoke();
            }
            
            public void StartAnimation()
            {
                if (state != AnimationState.Init) return;
                if (fadeTime <= MinTime) OnComplete();
                else
                {
                    state = AnimationState.Playing;
                    lastUpdateFrame = Time.frameCount; 
                    animation?.Invoke(forward ? 0 : 1);
                }
            }


            public void SpeedUpAnimation(float fadeTime, bool immediate=true)
            {
                if (state == AnimationState.Complete) return;
                if (fadeTime < this.fadeTime) this.fadeTime = fadeTime;
                if (state == AnimationState.Playing && fadeTime <= MinTime && immediate) OnComplete();
            }

            public void CompleteAnimation(bool immediate=true)
            {
                if (state == AnimationState.Init)fadeTime = -1;
                else if (state == AnimationState.Playing) OnComplete();
            }

            public void CancelAnimation()
            {
                state = AnimationState.Complete;
            }

            public void Update(float deltaTime)
            {
                if (state != AnimationState.Playing) return;
                if (lastUpdateFrame == Time.frameCount) return;
                progress += deltaTime / fadeTime;
                if (progress >= 1)
                {
                    OnComplete();
                }
                else
                {
                    lastUpdateFrame = Time.frameCount;
                    animation?.Invoke(forward ? progress : 1 - progress);
                }
            }

            private static Action SafeCall(Action action)
            {
                if (action == null) return null;
                return () =>
                {
                    try
                    {
                        action();
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                    }
                };
            }

            private static Action<float> SafeCall(Action<float> action)
            {
                if (action == null) return null;
                return (value) =>
                {
                    try
                    {
                        action(value);
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                    }
                };
            }
        }

        private readonly List<AnimationHandler> handlerList = new();
        public IAnimationHandler RegisterAnimation(float fadeTime, bool forward, Action<float> animation, Action onComplete = null)
        {
            var handler = new AnimationHandler(fadeTime, forward, animation, onComplete);
            handlerList.Add(handler);  
            return handler;
        }

        private void LateUpdate()
        {
            if (handlerList.Count == 0) return;
            using (LayerManager.GetDelayScope())
            {
                for (int i = handlerList.Count - 1; i >= 0; i--)
                {
                    var handler = handlerList[i];
                    if (handler.state == AnimationState.Playing) handler.Update(Time.unscaledDeltaTime);
                    if(handler.state == AnimationState.Complete) handlerList.RemoveAt(i);
                }
            }
        }
    }
}