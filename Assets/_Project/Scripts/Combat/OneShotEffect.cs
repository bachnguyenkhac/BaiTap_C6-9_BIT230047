using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Hiệu ứng chạy hết các khung hình rồi tự trả về bể.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class OneShotEffect : MonoBehaviour
    {
        [SerializeField] private EffectPool pool;
        [SerializeField] private Sprite[] frames;
        [SerializeField, Min(1f)] private float framesPerSecond = 16f;

        private SpriteRenderer spriteRenderer;
        private float startedAt;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            startedAt = Time.time;
            spriteRenderer.sprite = frames[0];
        }

        private void Update()
        {
            int frame = (int)((Time.time - startedAt) * framesPerSecond);
            if (frame >= frames.Length)
            {
                pool.Release(this);
                return;
            }

            spriteRenderer.sprite = frames[frame];
        }
    }
}
