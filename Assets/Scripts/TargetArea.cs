using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jupiter
{
    public class TargetArea : MonoBehaviour
    {
        public Text text;
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<ShipController>() != null)
            {
                text.text = "任务完成";
            }
        }
    }
}

