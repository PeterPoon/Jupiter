using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jupiter
{
    public class TargetFollower : MonoBehaviour
    {
        public Transform Target;
        public Camera Camera;

        private RectTransform _rectTransform;

        private void Start()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        void Update()
        {
            Follow();
        }

        void Follow()
        {
            if (Target == null) return;
            if (Camera == null) Camera = Camera.main;

            Vector3 screenPosition = Camera.WorldToScreenPoint(Target.position);
            if (screenPosition.z < 0)
            {
                screenPosition = GetScreenEdgePosition(screenPosition);
            }

            screenPosition.x = Mathf.Clamp(screenPosition.x, 0, Screen.width);
            screenPosition.y = Mathf.Clamp(screenPosition.y, 0, Screen.height);

            _rectTransform.anchoredPosition = screenPosition;
        }

        Vector3 GetScreenEdgePosition(Vector3 screenPos)
        {
            // 获取屏幕尺寸
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            // 屏幕中心点
            Vector2 screenCenter = new Vector2(screenWidth / 2f, screenHeight / 2f);

            // 计算从屏幕中心到目标的方向向量（注意：当物体在背后时，需要取反方向）
            // 因为screenPos.z < 0，我们反转方向，让UI指向正确的方向
            Vector2 direction = new Vector2(screenPos.x, screenPos.y) - screenCenter;
            direction = -direction.normalized; // 归一化方向向量

            // 如果物体正好在相机中心背后，direction可能为(0,0)，此时默认显示在屏幕顶部
            if (direction.magnitude < 0.001f)
            {
                direction = Vector2.up;
            }

            // 计算射线与屏幕边界的交点
            Vector2 edgePoint = GetIntersectionWithScreenBorder(
                screenCenter,
                direction,
                screenWidth,
                screenHeight
            );

            return edgePoint;
        }

        Vector2 GetIntersectionWithScreenBorder(Vector2 center, Vector2 direction, float width, float height)
        {
            // 计算到四条边的t值（参数方程：P = center + direction * t）
            float tLeft = -center.x / direction.x;      // 与左边界相交
            float tRight = (width - center.x) / direction.x; // 与右边界相交
            float tBottom = -center.y / direction.y;     // 与下边界相交
            float tTop = (height - center.y) / direction.y; // 与上边界相交

            // 找到最小的正t值（最先到达的边界）
            float tMin = float.MaxValue;

            // 检查每个边界，只考虑正方向
            if (direction.x < 0 && tLeft > 0) tMin = Mathf.Min(tMin, tLeft);
            if (direction.x > 0 && tRight > 0) tMin = Mathf.Min(tMin, tRight);
            if (direction.y < 0 && tBottom > 0) tMin = Mathf.Min(tMin, tBottom);
            if (direction.y > 0 && tTop > 0) tMin = Mathf.Min(tMin, tTop);

            // 如果因为浮点数精度问题没有找到，默认返回屏幕中心
            if (tMin == float.MaxValue)
            {
                return center;
            }

            // 计算交点
            return center + direction * tMin;
        }
    }
}

