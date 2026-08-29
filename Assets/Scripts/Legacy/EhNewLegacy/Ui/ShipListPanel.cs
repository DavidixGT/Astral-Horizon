using UnityEngine;
using GameDatabase;
using GameDatabase.Model;
using Gui.Theme.Wrappers;
using System.Linq;
using EHNEW.Utils;
using System.Collections.Generic;
using ShipEditor.UI;
using Services.Resources;
using Services.Localization;
using Constructor.Ships;
using ShipEditor;
using Constructor.Model;
using GameDatabase.Enums;

namespace EHNEW.UI
{
    public class ShipListPanel : MonoBehaviour
    {
        [SerializeField]
        private Transform shipIconsParent;
        [SerializeField]
        private ShipItem shipTemplate;
        [SerializeField] private Transform _shipContent;
        [SerializeField] private Transform shipContentParent;
        [SerializeField] private ShipLayoutElement _body;
        private float _cellSize = 1f;
        private Color _outerCellColor = new Color(0.5f, 1f, 1f, 1f);
		private Color _innerCellColor  = new Color(0.5f, 1f, 0.5f, 1f);
		private Color _engineCellColor  = new Color(1f, 1f, 0.5f, 1f);
		private Color _weaponCellColor = new Color(1f, 0.627f, 0.5f, 1f);

        private GameDatabase.IDatabase database;
        public void AddShip(Constructor.Ships.IShip ship,GameDatabase.IDatabase database)
        {
            var shipView = Instantiate(shipTemplate);
            shipView.gameObject.SetActive(true);
            shipView.transform.parent = shipIconsParent;
                        var icon = GameListener.GetResourceLocator().GetSprite(ship.Model.IconImage);
            if (icon != null)
            {
                shipView.SetIconSprite(icon);
                shipView.SetIconLocalScale(1.4f * ship.Model.IconScale * Vector3.one);
            }
            else
            {
                shipView.SetIconSprite(GameListener.GetResourceLocator().GetSprite(ship.Model.ModelImage));
                shipView.SetIconLocalScale(Vector3.one);
            }
            shipView.SetIconColor(ship.ColorScheme.HsvColor);
            shipView.SetName(ship.Name);
            shipView.SetClassText(ship.Model.SizeClass.ToString(GameListener.GetLocalization()));
            CreateShipMesh(ship);


            _shipContent.localPosition = new Vector3(-ship.Model.Layout.Rect.Width * _cellSize / 2, ship.Model.Layout.Rect.Height * _cellSize / 2, 0);
        }
        private void CreateShipMesh(Constructor.Ships.IShip ship)
        {
            var body = GameObject.Instantiate(_body);
            //body.gameObject.transform.position = new Vector3(-5, 5, 0);
            body.SetMesh(null);
            var builder = new ShipMeshBuilder(_cellSize);
			builder.OuterCellColor = _outerCellColor;
			builder.InnerCellColor = _innerCellColor;
			builder.EngineCellColor = _engineCellColor;
			builder.WeaponCellColor = _weaponCellColor;
            //Debug.Log(_weaponCellColor + " llllllol");
			builder.Build(new LayoutAdapter(ship.Model.Layout, ship.Model.Barrels));
            body.SetMesh(builder.CreateMesh());
        }
        private class LayoutAdapter : ShipMeshBuilder.ILayout
		{
            private readonly ShipEditor.Model.BarrelMapBuilder _barrelMap = new();
			private readonly Constructor.Model.IShipLayout _model;
            private ImmutableCollection<GameDatabase.DataModel.Barrel> _barrels;
			public LayoutAdapter(Constructor.Model.IShipLayout model, ImmutableCollection<GameDatabase.DataModel.Barrel> barrels) 
            { 
                _model = model;
                _barrels = barrels;
                _barrelMap.Build(model, barrels.Count);
            }
            public ref readonly LayoutRect Rect => ref _model.Rect;
            public CellType this[int x, int y] => _model[x,y];
			public string GetWeaponClasses(int x, int y) => Barrel(x,y)?.WeaponClass;
            public GameDatabase.DataModel.Barrel Barrel(int x, int y)
		    {
                var id = _barrelMap[x, y];
                return id >= 0 ? _barrels[id] : null;
            }
		}
    }
    
}

