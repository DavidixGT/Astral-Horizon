using UnityEngine;
using UnityEngine.UI;
using EHNEW.Utils.UI;
using EHNEW.Utils;
using EHNEW.UI;
using Galaxy.StarContent;
using Zenject;
using GameDatabase;
using ShipEditor.Context;
using ShipEditor;
using System.Linq;

namespace EHNEW.Test
{
    public class TestEnemyEditor : MonoBehaviour
    {
        private EnemyShipEditorData data;
        private EnemyShipEditorView view;
        private GameObject editor;
        [Inject] 
        public void Construct(IDatabase Database)
        {
            _database = Database;
        } 
        //[Inject] private readonly ShipEditor.Model.IShipEditorModel _shipEditor;
        private IDatabase _database;
        
        private void Start()
        {
            
            EnemyShipViewer.Initialize(_database);

            LoadTestMod(true);
            GenerateTestData();

        }
        private void OpenWindow()
        {
            editor = UIContainer.Create(UITypes.enemyShipEditor, 2);
        }
        private void GenerateTestData()
        {
            
            //Debug.LogError(_database);
            //_database.LoadDefault();
            var occupants = new Occupants();
            var enemyFleet = Model.Factories.Fleet.Common(344, 15, _database);
            foreach(var s in enemyFleet.Ships)
                Debug.LogError(s.Model.OriginalName);

            EnemyShipViewer.SetEnemyStarShips(enemyFleet.Ships);
            EnemyShipViewer.InitEnemyShipsData();
        }
        private void LoadTestMod(bool doTheTest)
        {
            if (doTheTest == false) return;
            Debug.LogError("Test mode is active silence this method if you are in the real game         " + _database.Id);
            _database.TryAddModFromFile(Application.dataPath + "/../Mods/Defragmented space");
            bool diduAdd = _database.TryLoad(GameDatabase.Database.modID, out string error);
            UnityEngine.Debug.LogError((null == GameListener.GetContent()) + " images?????????3333333");
        }
    }
}
