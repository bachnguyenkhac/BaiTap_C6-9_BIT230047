using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Lặp vài khung hình cho vật trang trí như đuốc, không cần Animator.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteLoop : MonoBehaviour
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField, Min(0.1f)] private float framesPerSecond = 8f;

        private SpriteRenderer spriteRenderer;
        private float offset;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            offset = Random.value * 10f;
        }

        private void Update()
        {
            if (frames.Length > 0)
            {
                spriteRenderer.sprite = frames[(int)((Time.time + offset) * framesPerSecond) % frames.Length];
            }
        }
    }
}
