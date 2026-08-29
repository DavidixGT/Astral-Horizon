using UnityEditor.SearchService;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
//using GameDatabase.DataModel;
using Constructor;
using ShipEditor.UI;
using Combat.Component.Ship;
using EHNEW.Utils.UI;
using UnityEngine.SceneManagement;
using EHNEW.UI;
using GameDatabase;
using GameDatabase.Model;

namespace EHNEW
{
    public static class EnemyShipViewer
    {
        private static EnemyShipEditorView view;
        private static EnemyShipEditorData data;
        private static IEnumerable<Constructor.Ships.IShip> enemyStarShips;
        private static bool enabled = true;
        private static GameObject shipEditorWindow;
        private static GameDatabase.IDatabase database;
        
        public static void Initialize(GameDatabase.IDatabase Database)
        {
            database = Database;

        }
        public static GameDatabase.IDatabase GetDatabase() => database;
        public static void DebugLogShipInfo(string ship)
        {
            if (enabled == false) return;

        }
        public static void SetEnemyStarShips(IEnumerable<Constructor.Ships.IShip> ships)
        {
            if (enabled == false) return;
            enemyStarShips = ships;
            //foreach (var ship in ships)
                //UnityEngine.Debug.LogError("vibe coded ships:   " + ship.Model.IconImage.Id);
        }
        public static void InitEnemyShipsData()
        {
            if (enabled == false) return;
            var starShips = enemyStarShips.ToArray();
            if (starShips.Count() == 0) return;
            data = new EnemyShipEditorData(enemyStarShips.ToArray());

            ShowModShipsButton();
        }
        public static void RemoveData()
        {
            enemyStarShips = null;
        }
        public static void ShowModShipsButton()
        {
            if (enabled == false) return;
            if (enemyStarShips.Count() == 0) return;
            ButtonCreator.CreateButton(1, new Vector2(1340.1f, 859f), new Vector3(1, 1, 1), "Modify enemy ships", OpenEditor);
            Debug.Log("ModShipButtonAdded");
        }
        public static void HideModShipsButton()
        {
             if (enabled == false) return;
            ButtonCreator.RemoveButton(1);
            Debug.Log("ModShipButtonRemoved");
        }
        private static void OpenEditor()
        {
             if (enabled == false) return;
            HideModShipsButton();
            
           var enemyShipEditor = UIContainer.Create(UITypes.enemyShipEditor, 2);
           view = new EnemyShipEditorView(enemyShipEditor, ShowModShipsButton, database, enemyStarShips);
           Debug.LogError("opening shipEditor");
           Debug.LogError(view);
           view.BuildShipGrid(data.GetShip());
        }
        public static void CloseEditor()
        {
            if (enabled == false) return;
        }
    }
}
