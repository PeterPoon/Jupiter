using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jupiter
{
    public class ShipStatusBar : MonoBehaviour
    {
        public RectTransform Bar;
        public ShipController Ship;

        protected float currentValue;
        protected float minValue = 0;
        protected float maxValue = 1;
        protected float Rate => (currentValue - minValue) / (maxValue - minValue);

        public bool IsLogBarLocalPosition = false;

        protected virtual void Update()
        {
            Apply();
        }

        void Apply()
        {
            Vector3 newPosition = Bar.localPosition;
            newPosition.x = Mathf.Lerp(-Bar.rect.width, 0, Rate);
            Bar.SetLocalPositionAndRotation(newPosition, Bar.localRotation);

            if (IsLogBarLocalPosition)
                Debug.Log($"Bar Local Position: {newPosition}");
        }
    }
}
