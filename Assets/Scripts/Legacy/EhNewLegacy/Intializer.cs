using UnityEngine;
using EHNEW.Utils.UI;
using EHNEW;
using EHNEW.Utils;
using Services.Resources;
using Zenject;
using GameDatabase;
using System.Linq;
using Services.Localization;

namespace EHNEW
{
    public class Intializer : MonoBehaviour
    {
        [SerializeField]
        private bool _enabled = true;
        [SerializeField]
        private GameObject baseButtonPrefab;
        [SerializeField]
        private GameObject enemyShipEditor;
        [Inject] 
        private IResourceLocator resourceLocator;
        [Inject] private readonly ILocalization _localization;
        private IDatabase database;
        private GameDatabase.Storage.IContentLoader content;
        [Inject] 
        public void Construct(IDatabase Database)
        {

            database = Database;
            GameListener.InitializeDatabase(database);
            UnityEngine.Debug.LogError("Injection completed " + (database == null));
            database.onContentInitialized.AddListener(GameListener.InitializeContent);
            //content = Content;
            
        } 
        private void Awake()
        {
            if (_enabled == false) return;
            //GameListener.InitializeGameListener();
            UIContainer.InitializeBaseButton(baseButtonPrefab);
            UIContainer.InitializeEnemyShipEditor(enemyShipEditor);
            UnityEngine.Debug.LogError("is it null resource Locator" + resourceLocator);
            GameListener.InitializeResourceLocator(resourceLocator);
            GameListener.InitializeLocalization(_localization);
            //GameListener.
            //ButtonCreator.Initialize(baseButtonPrefab);
        }
    }
}
