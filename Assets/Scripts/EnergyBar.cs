using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jupiter
{
    public class EnergyBar : ShipStatusBar
    {
        void Start()
        {
            maxValue = 1.0f;
            minValue = 0.0f;
        }

        protected override void Update()
        {
            currentValue = Ship.Energy;
            base.Update();
        }
    }

}
