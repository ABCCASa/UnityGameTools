namespace GameTools.UISystem
{
    public abstract class ListScreen : UIScreen<ListContainer> 
    {
        public void OpenScreen<TScreen>(float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer>
        {
            container.Open<TScreen>(fadeTime, animKey, addAbove);
        }
        
        public void OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer,  TScreenParam>
        {
            container.Open<TScreen,  TScreenParam>(param, fadeTime, animKey, addAbove);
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
        public void OpenScreen<TScreen>(float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer>
        {
            container.Open<TScreen>(fadeTime, animKey, addAbove);
        }
        
        public void OpenScreen<TScreen, TScreenParam>(TScreenParam param, float fadeTime = -1, string animKey = null, bool addAbove = true) where TScreen : UIScreen<ListContainer,  TScreenParam>
        {
            container.Open<TScreen,  TScreenParam>(param, fadeTime, animKey, addAbove);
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