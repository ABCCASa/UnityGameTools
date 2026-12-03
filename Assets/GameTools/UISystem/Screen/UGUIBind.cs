using System;
using System.Reflection;
using GameTools.DataBindSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GameTools.UISystem
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public sealed class BindFieldAttribute : Attribute
    {
        public readonly string path;
        public readonly string tag;
        public BindFieldAttribute(string path, string tag=null)
        {
            this.path = path;
            this.tag = tag;
        }
    }
    
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class BindMethodAttribute : Attribute
    {
        public readonly string path;
        public BindMethodAttribute(string path)
        {
            this.path = path;
        }
    }

    internal static class UGUIBind
    {

        public static void Bind(IBind screen, ref Action bindAction, ref Action unbindAction)
        {
            BindFields(screen, ref bindAction, ref unbindAction);
            BindMethods(screen, ref bindAction, ref unbindAction);
        }

        private static void BindFields(IBind screen, ref Action bindAction, ref Action unbindAction)
        {
            var fields = screen.GetType().GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var field in fields)
            {
                if (!field.IsDefined(typeof(BindFieldAttribute), true)) continue;

                if (field.GetValue(screen) is IBindWithGameObject bind)
                {
                    foreach (var attr in field.GetCustomAttributes<BindFieldAttribute>(true))
                    {
                        string path = attr.path;
                        GameObject trans = screen.Find(path).gameObject;
                            
                         var result = bind.GetBindAction(trans.gameObject, attr.tag);
                         if (result.bind == null || result.unbind == null)
                         {
                             Debug.LogError($"fail to bind with path: {path}, tag: {attr.tag}");
                         }
                         else
                         {
                             bindAction += result.bind;
                             unbindAction+=() => result.unbind();    
                         }
                    }
                }
                else
                {
                    Debug.LogError($"field: {field.Name}未继承IBindToGameObject接口无法实现自动绑定");
                }
            }
        }

        private static void BindMethods(IBind screen, ref Action bindAction, ref Action unbindAction)
        {
            var methods = screen.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var method in methods)
            {
                var attributes = method.GetCustomAttributes<BindMethodAttribute>(true);
                foreach (var attr in attributes)
                {
                    var parameters = method.GetParameters();
                    if (parameters.Length == 0)
                    {
                        Button button =  screen.Find<Button>(attr.path);
                        UnityAction action = (UnityAction)Delegate.CreateDelegate(typeof(UnityAction), screen, method);
                        bindAction += () => button.onClick.AddListener(action);
                        unbindAction += () =>  button.onClick.RemoveListener(action);
                    }
                    else if (parameters.Length == 1)
                    {
                        var parameter = parameters[0].ParameterType;
                        if (parameter.IsByRef)
                        {
                           Debug.LogError("参数带 ref/in/out，无法绑定");
                           continue;
                        }

                        if (parameter == typeof(float))
                        {
                            Slider slider = screen.Find<Slider>(attr.path);
                            UnityAction<float> action = (UnityAction<float>)Delegate.CreateDelegate(typeof(UnityAction<float>), screen, method);
                            bindAction += () =>slider.onValueChanged.AddListener(action);
                            unbindAction += () =>   slider.onValueChanged.RemoveListener(action);
                        }
                        else if (parameter == typeof(bool))
                        {
                            Toggle toggle = screen.Find<Toggle>(attr.path);
                            UnityAction<bool> action = (UnityAction<bool>)Delegate.CreateDelegate(typeof(UnityAction<bool>), screen, method);
                            bindAction += () => toggle.onValueChanged.AddListener(action);
                            unbindAction += () => toggle.onValueChanged.RemoveListener(action);
                        }
                        else if (parameter == typeof(string))
                        {
                            TMP_InputField inputField = screen.Find<TMP_InputField>(attr.path);
                            UnityAction<string> action = (UnityAction<string>)Delegate.CreateDelegate(typeof(UnityAction<string>), screen, method);
                            bindAction += () => inputField.onValueChanged.AddListener(action);
                            unbindAction += () => inputField.onValueChanged.RemoveListener(action);
                          
                        }
                        else if (parameter == typeof(int))
                        {
                            TMP_Dropdown dropdown = screen.Find<TMP_Dropdown>(attr.path);
                            UnityAction<int> action = (UnityAction<int>)Delegate.CreateDelegate(typeof(UnityAction<int>), screen, method);
                            bindAction += () => dropdown.onValueChanged.AddListener(action);
                            unbindAction += () => dropdown.onValueChanged.RemoveListener(action);
                        }
                        else
                        {
                           Debug.LogError($"Method: {method} 不支持自动绑定");
                        }
                    }
                    else // > 1
                    {
                        Debug.LogError($"Method: {method} 不支持自动绑定");
                    }
                }
            }
        }
    }
}