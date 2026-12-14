namespace GameTools.UISystem
{
    public abstract class UIScreen<TContainer>: ScreenBase<TContainer> where TContainer : ContainerBase
    {
        internal void SetOpen(float fadeTime, TContainer container, string animKey=null) => SetOpen(OnOpen, fadeTime, container, animKey);
        protected virtual void OnOpen() { }
    }
    
    public abstract class UIScreen<TContainer, TParam>: ScreenBase<TContainer> where TContainer : ContainerBase
    {
        internal void SetOpen(TParam param, float fadeTime, TContainer container, string animKey=null) => SetOpen(() => OnOpen(param), fadeTime, container, animKey);
        protected abstract void OnOpen(TParam param);
    }
}