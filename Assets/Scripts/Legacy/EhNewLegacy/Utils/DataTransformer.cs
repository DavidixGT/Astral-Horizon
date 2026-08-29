using UnityEngine;
using GameDatabase;
using GameDatabase.Model;
using System.Collections.Generic;
using System.Linq;
using Session.ContentObsolete;
using EHNEW.Utils;

namespace EHNEW.Utils
{
public class DataTransformer
{
        public static GameDatabase.DataModel.Ship[] TransformFromShipToDataModel(IEnumerable<Constructor.Ships.IShip> ships)
        {
            var i = 0;
            GameDatabase.DataModel.Ship[] shipDataModel = new GameDatabase.DataModel.Ship[ships.Count()];
            foreach (Constructor.Ships.IShip x in ships)
            {
                shipDataModel[i] = GameListener.GetDataBase().GetShip(new ItemId<GameDatabase.DataModel.Ship>(x.ToShipData().Id));
                //Debug.LogError(x.Model.IconImage.Id + "    heye eheyeyeheyhyeh lalallala");
                i++;
            }
            return shipDataModel;
        }
}
}


