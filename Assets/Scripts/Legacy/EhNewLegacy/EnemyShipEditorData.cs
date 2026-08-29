using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Constructor;
using Combat.Component.Ship;

namespace EHNEW
{
    public class EnemyShipEditorData
    {
        private static Constructor.Ships.IShip[] enemyStarShips;
        public EnemyShipEditorData(Constructor.Ships.IShip[] EnemyStarShips)
        {
            enemyStarShips = EnemyStarShips;
            foreach(Constructor.Ships.IShip ship in enemyStarShips)
            {
                Debug.Log(ship.Name);
                foreach (IntegratedComponent component in ship.Components)
                    Debug.Log(component.Info.Data.Name);
            }
        }
        public Constructor.Ships.IShip GetShip()
        {
            return enemyStarShips[0];
        }
    }

}