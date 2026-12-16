using System.Collections;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Phản hồi khi trúng đòn: nháy màu, tia lửa, số sát thương và âm thanh.</summary>
    [RequireComponent(typeof(Health))]
    public sealed class HitFlash : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color flashColor = new Color(1f, 0.45f, 0.45f);
        [SerializeField] private Color popupColor = Color.white;
        [SerializeField] private EffectPool hitEffect;
        [SerializeField] private DamagePopupPool popupPool;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private float heightOffset = 0.5f;

        private Health health;
        private Coroutine routine;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
            spriteRenderer.color = Color.white;
            routine = null;
        }

        private void OnDamaged(DamageInfo info, int amount)
        {
            Vector3 position = transform.position + Vector3.up * heightOffset;
            hitEffect.Get(position);
            popupPool.Get(position + Vector3.up * 0.6f).Show(amount.ToString(), popupColor);
            sfxRequested.RaiseIfSet(hitClip);

            if (routine != null)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(0.12f);
            spriteRenderer.color = Color.white;
            routine = null;
        }
    }
}
