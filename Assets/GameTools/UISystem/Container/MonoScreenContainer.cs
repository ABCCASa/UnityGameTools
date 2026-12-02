using System;
using UnityEngine;

namespace GameTools.UISystem
{
    public class MonoScreenContainer: MonoBehaviour
    {
        [SerializeField] private bool initOnAwake = true;
        [field: SerializeField] public int layerOrder { get; private set; }
        private readonly RegistryScreenLoader loader = new();
        private ListContainer _screenContainer;
        public bool isInitialized { get; private set; }
        public ListContainer screenContainer 
        {
            get
            {
               Initialize();
                return _screenContainer;
            }
        }
        
        private void Initialize()
        {
            if(isInitialized) return;
            isInitialized = true;
            _screenContainer = LayerManager.AddContainer<ListContainer>(layerOrder, screenLoader: loader);
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                var screen = child.GetComponent<ScreenBase>();
                if (screen != null)
                {
                    try
                    {
                        loader.RegisterScreen(screen);
                    }
                    catch (Exception e)
                    {
                       Debug.LogException(e);
                    }
                    
                }
            }
        }

        private void Awake()
        {
            if(initOnAwake) Initialize();
        }

        private void OnDestroy()
        {
            if (_screenContainer == null) return;
            LayerManager.RemoveContainer(_screenContainer);
        }
    }
}