namespace GameTools.UISystem
{
    public abstract class StackScreen : UIScreen<StackContainer> 
    {
        public void OpenScreen<TScreen>(float fadeTime = -1, bool addAbove = true) where TScreen : UIScreen<StackContainer>
        {
            container.Open<TScreen>(fadeTime);
        }
        
        public void OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<StackContainer, TScreenParam>
        {
            container.Open<TScreen, TScreenParam>(param, fadeTime);
        }

        public void Close(float fadeTime = -1f)
        {
            container.Close(this,fadeTime);
        }
    }

    public abstract class StackScreen<TParam> : UIScreen<StackContainer, TParam>
    {
        public void OpenScreen<TScreen>(float fadeTime = -1, bool addAbove = true) where TScreen : UIScreen<StackContainer>
        {
            container.Open<TScreen>(fadeTime);
        }
        
        public void OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<StackContainer, TScreenParam>
        {
            container.Open<TScreen, TScreenParam>(param, fadeTime);
        }

        public void Close(float fadeTime = -1f)
        {
            container.Close(this,fadeTime);
        }
    }
}