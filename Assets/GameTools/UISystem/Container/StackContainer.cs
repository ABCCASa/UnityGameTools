using System;
using System.Collections.Generic;
using UnityEngine.Assertions;

namespace GameTools.UISystem
{
    public class StackContainer : ContainerBase
    {
        private List<ScreenBase> screenStack = new();
        public override int count => screenStack.Count;
        private bool Contains(ScreenBase screen) => screenStack.Contains(screen);
        private int IndexOf(ScreenBase screen) => screenStack.IndexOf(screen);
        private ScreenBase Peek(ScreenState state) => screenStack.FindLast(x=> x.state == state);
        private TScreen OpenBase<TScreen>(Action<TScreen> openAction, float fadeTime) where TScreen : ScreenBase
        {
            using (reentrancyGuard.Enter(true))
            {
                if (state != ContainerState.Active) throw new InvalidOperationException($"{this} is not active");
                var openScreen = screenLoader.GetScreen<TScreen>();
                ScreenBase pauseScreen = Peek(ScreenState.Open);
                pauseScreen?.SetPause(fadeTime, "pause", LayerManager.UpdateInteractable);
                screenStack.Add(openScreen);
                openAction.Invoke(openScreen);
                LayerManager.UpdateInteractable();
                LayerManager.UpdateOrder();
                return openScreen;
            }
        }

        public TScreen Open<TScreen>(float fadeTime = -1, string animKey = null) where TScreen : UIScreen<StackContainer>
        {
            return OpenBase<TScreen>(screen => screen.SetOpen(fadeTime, this, animKey), fadeTime);
        }

        public TScreen Open<TScreen, TParam>(TParam param, float fadeTime = -1, string animKey = null) where TScreen : UIScreen<StackContainer, TParam>
        {
            return OpenBase<TScreen>(screen => screen.SetOpen(param, fadeTime, this, animKey), fadeTime);
        }

        public void Close(ScreenBase screen, float fadeTime = -1f)
        {
            using (reentrancyGuard.Enter(true))
            {
                if (!screenStack.Contains(screen)) throw new ArgumentException($"{screen} is not include in this Group");
                bool requireResume = screen.state == ScreenState.Open;
                screen.SetClose(fadeTime, "close", callback: () =>
                {
                    screenStack.Remove(screen);
                    screenLoader.ReleaseScreen(screen);
                    LayerManager.UpdateInteractable();
                });
                if (!requireResume) return;
                var resumeScreen = Peek(ScreenState.Pause);
                if (resumeScreen == null) return;
                resumeScreen.SetResume(fadeTime, "resume");
                LayerManager.UpdateInteractable();
                LayerManager.UpdateOrder();
            }
        }
      
        private protected override void OnInActive()
        {
            using (LayerManager.GetDelayScope())
            {
                if (screenStack.Count == 0) return;
                for (int i = screenStack.Count - 1; i >= 0; i--)
                {
                    ScreenBase screen = screenStack[i];
                    if (screen.state == ScreenState.Open)
                    {
                        screen.SetPause(animKey: "container_inactive", callback: LayerManager.UpdateInteractable);
                    }
                    else if (screen.isFade) screen.CompleteAnimation();
                }
            }
        }

        private protected override void OnActive()
        {
            if (screenStack.Count == 0) return;
            ScreenBase screen = Peek(ScreenState.Pause);
            screen.SetResume(animKey: "container_active");
            LayerManager.UpdateInteractable();
            LayerManager.UpdateOrder();
        }

        private void OnCloseAll(float fadeTime = -1f)
        {
            using (LayerManager.GetDelayScope())
            {
                for (int i = screenStack.Count - 1; i >= 0; i--)
                {
                    var screen =screenStack[i];
                    if (screen.state == ScreenState.Close) screen.SpeedUpAnimation(fadeTime); // speed up animation
                    else
                    {
                        screen.SetClose(fadeTime, "close", callback: () =>
                        {
                            screenStack.Remove(screen);
                            screenLoader.ReleaseScreen(screen);
                            LayerManager.UpdateInteractable();
                        });
                    }
                }
            }
        }

        public void CloseAll(float fadeTime = -1f)
        {
            using (reentrancyGuard.Enter(true))
            {
                OnCloseAll(fadeTime);
            }
        }

        private protected override void OnDispose()
        {
            OnCloseAll();
        }

        public void SpeedUpAnimations(float fadeTime)
        {
            using (reentrancyGuard.Enter(true))
            {
                for (int i = screenStack.Count - 1; i >= 0; i--)
                {
                    screenStack[i].SpeedUpAnimation(fadeTime);
                }
            }
        }

        public void CompleteAnimations()
        {
            using (reentrancyGuard.Enter(true))
            {
                for (int i = screenStack.Count - 1; i >= 0; i--)
                {
                    screenStack[i].CompleteAnimation();
                }
            }
        }

        internal override void UpdateInteractable(ref bool interactable)
        {
            for (int i = screenStack.Count - 1; i >= 0; i--)
            {
                ScreenBase item = screenStack[i];
                item.UpdateInteractable(ref interactable);
            }
        }

        internal override void UpdateOrder(ref int order)
        {
            for (int i = 0; i < screenStack.Count; i++)
            {
                ScreenBase screen = screenStack[i];
                screen.UpdateOrder(ref order);
            }
        }
    }
}