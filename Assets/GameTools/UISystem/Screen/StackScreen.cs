namespace GameTools.UISystem
{
    public abstract class StackScreen : UIScreen<StackContainer> 
    {
        public TScreen OpenScreen<TScreen>(float fadeTime = -1) where TScreen : UIScreen<StackContainer>
        {
           return container.Open<TScreen>(fadeTime);
        }
        
        public TScreen OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1) where TScreen : UIScreen<StackContainer, TScreenParam>
        {
            return container.Open<TScreen, TScreenParam>(param, fadeTime);
        }

        public void Close(float fadeTime = -1f)
        {
            container.Close(this,fadeTime);
        }
    }

    public abstract class StackScreen<TParam> : UIScreen<StackContainer, TParam>
    {
        public TScreen OpenScreen<TScreen>(float fadeTime = -1) where TScreen : UIScreen<StackContainer>
        {
            return container.Open<TScreen>(fadeTime);
        }
        
        public TScreen OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1) where TScreen : UIScreen<StackContainer, TScreenParam>
        {
            return container.Open<TScreen, TScreenParam>(param, fadeTime);
        }

        public void Close(float fadeTime = -1f)
        {
            container.Close(this,fadeTime);
        }
    }
}