using DungeonAdventure.Combat;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Bẫy gai trồi lên theo chu kỳ, có khung hình báo trước khi gây sát thương.</summary>
    public sealed class SpikeTrap : MonoBehaviour
    {
        private const float WarningSeconds = 0.4f;

        [SerializeField] private SpriteRenderer spriteRenderer;
        [Tooltip("Thứ tự: thụt, nhú lên, trồi hết.")]
        [SerializeField] private Sprite[] frames = new Sprite[3];
        [SerializeField] private LayerMask targetLayers;
        [SerializeField, Min(1)] private int attack = 12;
        [SerializeField, Min(0.5f)] private float downSeconds = 1.6f;
        [SerializeField, Min(0.2f)] private float upSeconds = 0.9f;
        [SerializeField] private float startOffset;

        private int currentFrame = -1;

        public bool IsDangerous => currentFrame == 2;

        private void FixedUpdate()
        {
            float cycle = downSeconds + WarningSeconds + upSeconds;
            float time = Mathf.Repeat(Time.time + startOffset, cycle);
            int frame = time < downSeconds ? 0 : time < downSeconds + WarningSeconds ? 1 : 2;
            if (frame != currentFrame)
            {
                currentFrame = frame;
                spriteRenderer.sprite = frames[frame];
            }

            if (frame != 2)
            {
                return;
            }

            Collider2D target = Physics2D.OverlapBox(transform.position, Vector2.one * 0.6f, 0f, targetLayers);
            if (target != null)
            {
                // Máu của nhân vật có thời gian bất tử ngắn nên không bị trừ liên tục mỗi khung.
                target.GetComponentInParent<IDamageable>()?.TakeDamage(new DamageInfo(attack, transform.position, 2f));
            }
        }
    }
}
