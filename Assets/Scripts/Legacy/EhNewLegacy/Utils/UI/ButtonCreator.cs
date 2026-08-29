using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;
using System.Numerics;
using Gui.Theme.Wrappers;
using UnityEngine.Events;

namespace EHNEW.Utils.UI
{
    public static class ButtonCreator
    {
        private static bool enabled = true;
        private static GameObject baseButton;
        private static Dictionary<GameObject,int> buttons = new Dictionary<GameObject,int>();
        public static void Initialize(GameObject button)
        { 
            if (enabled == false) return;
            Debug.LogError("base button initilized");
            baseButton = button;
        }
        public static void DebugButton()
        {
            //Debug.LogError("it worksssss");
        }
        public static void CreateButton(int id,UnityEngine.Vector2 position, UnityEngine.Vector3 scale, string text, UnityAction onClickEvent)
        {
            if (enabled == false) return;
            var buttonInstance = UIContainer.Create(UITypes.baseButton, id);;
            var rectTransform = buttonInstance.GetComponent<RectTransform>();
            buttonInstance.transform.parent = FindCanvas().transform;
            rectTransform.localScale = scale;
            rectTransform.anchoredPosition = position;
            buttonInstance.GetComponentInChildren<ThemedText>().text = text;
            buttonInstance.GetComponent<Button>().onClick.AddListener(onClickEvent);
            //UIContainer.Add(buttonInstance, id);
        }
        public static void RemoveButton(int id) => UIContainer.Remove(id);
        public static GameObject FindCanvas()
        {
            if (enabled == false) return null;
            Scene targetScene = SceneManager.GetSceneByName("CommonGuiScene");

            if (targetScene.isLoaded)
            {
                GameObject[] rootObjects = targetScene.GetRootGameObjects();
                foreach (GameObject obj in rootObjects)
                {
                    // Search for your target object or component here
                    if (obj.name == "Canvas") 
                    {
                        return obj;
                    }
                }
            }
            else
            {
                targetScene = SceneManager.GetActiveScene();
                                GameObject[] rootObjects = targetScene.GetRootGameObjects();
                foreach (GameObject obj in rootObjects)
                {
                    // Search for your target object or component here
                    if (obj.name == "Canvas") 
                    {
                        return obj;
                    }
                }
            }
                
            return null;
        }
    }
}