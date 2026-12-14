namespace GameTools.UISystem
{
    public abstract class ListScreen : UIScreen<ListContainer> 
    {
        public TScreen OpenScreen<TScreen>(float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer>
        {
           return container.Open<TScreen>(fadeTime, animKey, addAbove);
        }
        
        public TScreen OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer,  TScreenParam>
        {
            return container.Open<TScreen,  TScreenParam>(param, fadeTime, animKey, addAbove);
        }

        public void Close(float fadeTime = -1f, string animKey = null)
        {
            container.Close(this,fadeTime, animKey);
        }

        public void Pause(float fadeTime = -1f, string animKey = null)
        {
            container.Pause(this,fadeTime, animKey);
        }

        public void Resume(float fadeTime = -1f, string animKey = null)
        {
            container.Resume(this,fadeTime, animKey);
        }
    }


    public abstract class ListScreen<TParam> : UIScreen<ListContainer, TParam>
    {
        public TScreen OpenScreen<TScreen>(float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer>
        {
            return container.Open<TScreen>(fadeTime, animKey, addAbove);
        }
        
        public TScreen OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer,  TScreenParam>
        {
            return container.Open<TScreen,  TScreenParam>(param, fadeTime, animKey, addAbove);
        }

        public void Close(float fadeTime = -1f, string animKey = null)
        {
            container.Close(this,fadeTime, animKey);
        }
        
        public void Pause(float fadeTime = -1f, string animKey = null)
        {
            container.Pause(this,fadeTime, animKey);
        }

        public void Resume(float fadeTime = -1f, string animKey = null)
        {
            container.Resume(this,fadeTime, animKey);
        }
    }
}