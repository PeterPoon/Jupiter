using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jupiter
{
    public class SetPowerBar : ShipStatusBar
    {

        void Start()
        {
            maxValue = Ship.MaxPower;
            minValue = 0;
        }


        protected override void Update()
        {
            currentValue = Ship.SetPower;
            base.Update();
        }
    }
}

