using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Managers
{
    /// <summary>Camera bám theo nhân vật, không lộ ra ngoài biên bản đồ.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private TransformAnchor target;
        [SerializeField] private Rect mapBounds = new Rect(0f, 0f, 40f, 25f);
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;

        private Camera cachedCamera;
        private Vector3 velocity;
        private bool hasSnapped;

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (!target.IsSet)
            {
                return;
            }

            Vector3 desired = Clamp(target.Target.position);
            if (!hasSnapped)
            {
                hasSnapped = true;
                transform.position = desired;
                return;
            }

            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }

        private Vector3 Clamp(Vector3 position)
        {
            float halfHeight = cachedCamera.orthographicSize;
            float halfWidth = halfHeight * cachedCamera.aspect;
            return new Vector3(
                ClampAxis(position.x, mapBounds.xMin + halfWidth, mapBounds.xMax - halfWidth, mapBounds.center.x),
                ClampAxis(position.y, mapBounds.yMin + halfHeight, mapBounds.yMax - halfHeight, mapBounds.center.y),
                transform.position.z);
        }

        private static float ClampAxis(float value, float min, float max, float center)
        {
            return min > max ? center : Mathf.Clamp(value, min, max);
        }
    }
}
