using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace EHNEW.Utils.UI
{
    public static class UIContainer
    {
        private static GameObject baseButton;
        private static GameObject enemyShipEditor;
        private static bool enabled = true;
        private static Dictionary<GameObject,int> uiElements = new Dictionary<GameObject,int>();
        public static void InitializeBaseButton(GameObject BaseButton) => baseButton = BaseButton;
        public static void InitializeEnemyShipEditor(GameObject EnemyShipEditor) => enemyShipEditor = EnemyShipEditor;

        public static GameObject Create(UITypes uiElement,int id)
        {
            GameObject uiElementInstance = null; 
            switch (uiElement)
            {
                case UITypes.baseButton:
                Debug.LogError(baseButton);
                uiElementInstance = GameObject.Instantiate(baseButton);
                    
                break;
                case UITypes.enemyShipEditor:
                uiElementInstance = GameObject.Instantiate(enemyShipEditor);
                    
                break;
                default:
                    Debug.LogError("Unknown Ui element");
                break;
            }
            uiElements.Add(uiElementInstance, id);
            //Remove(id);
         return uiElementInstance;
        }
        public static void Remove(int id)
        {
            if (enabled == false) return;
            //KeyValuePair<GameObject, int> xtt;
            var foundPair = uiElements.FirstOrDefault(x => x.Value == id);
            if (foundPair.Key == null) return;

            Debug.LogError("foundPair.Key");
            GameObject.Destroy(foundPair.Key);
            if (foundPair.Key != null)
                uiElements.Remove(foundPair.Key);

                Debug.LogError("dictionary length" + uiElements.Count);
        }
        /*##list of ui elements and their ids#
        1 - enemy ship editor

        */

    }
            public enum UITypes
        {
            baseButton,
            enemyShipEditor
        }
}
