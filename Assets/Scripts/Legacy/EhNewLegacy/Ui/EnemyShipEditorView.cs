using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.Events;
using Constructor;
using Session.ContentObsolete;
using ShipEditor.Context;
using ShipEditor;
using GameDatabase;
using GameDatabase.Model;

namespace EHNEW.UI
{
    public class EnemyShipEditorView
    {
        private GameObject editor;
        private Button exitButton;
        private GameDatabase.IDatabase database;
        private ShipListPanel shipList;
        private GameDatabase.DataModel.Ship[] shipsDataModel;
        private IEnumerable<Constructor.Ships.IShip> ships;
        public EnemyShipEditorView(GameObject Editor,UnityAction onEditorClosed, IDatabase Database, IEnumerable<Constructor.Ships.IShip> Ships)
        {
            
            editor = Editor;
            exitButton = Editor.transform.Find("Canvas/ShipEditorWindow/Buttons/ExitButton").GetComponent<Button>();
            database = Database;
            ships = Ships;
            shipsDataModel = EHNEW.Utils.DataTransformer.TransformFromShipToDataModel(Ships);

            shipList = Editor.transform.GetComponentInChildren<ShipListPanel>();
            Debug.LogError("edasawdasddweferawaditor view initialized" + shipList);
            exitButton.onClick.AddListener(onEditorClosed);
            exitButton.onClick.AddListener(Close);
            AddShipsToShipPanel();
        }
        private void Close()
        {
            Debug.LogError("Closing editor");
            GameObject.Destroy(editor);
        }
        public void BuildShipGrid(Constructor.Ships.IShip ship)
        {
            //if (!_shipEditor.ShipDataProvider.TryGet(ship, out var data))
             //   data = _shipEditor.ShipDataProvider.Default;
            var data = ship.ToShipData();
            var rawData = data.Serialize();
            
            var shipWrapper = database.GetShip(new ItemId<GameDatabase.DataModel.Ship>(data.Id));
            Debug.Log(shipWrapper.Layout.Data);
            Debug.Log(shipWrapper.Layout.Size);
            Debug.Log(shipWrapper.Layout.CellCount);
            foreach (byte _byte in data.Modifications.Layout)
            Debug.Log(_byte);
        }
        private void AddShipToShipPanel(Constructor.Ships.IShip ship) => shipList.AddShip(ship, database);
        private void AddShipsToShipPanel()
        {
            foreach (var ship in ships)
                AddShipToShipPanel(ship);
        }
        IShipDataProvider ShipDataProvider { get; }
    }
}

