using TMPro;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Số sát thương bay lên rồi mờ dần.</summary>
    public sealed class DamagePopup : MonoBehaviour
    {
        private const float Duration = 0.7f;

        [SerializeField] private DamagePopupPool pool;
        [SerializeField] private TextMeshPro label;

        private float startedAt;

        public void Show(string text, Color color)
        {
            label.text = text;
            label.color = color;
            startedAt = Time.time;
        }

        private void Update()
        {
            float progress = (Time.time - startedAt) / Duration;
            if (progress >= 1f)
            {
                pool.Release(this);
                return;
            }

            transform.position += Vector3.up * (1.4f * (1f - progress) * Time.deltaTime);
            label.alpha = 1f - progress * progress;
        }
    }
}
