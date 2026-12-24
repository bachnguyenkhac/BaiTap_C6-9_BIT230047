using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>
    /// Bắn cung: giương cung, thả tên rồi hạ cung. PlayerCombat quyết định lúc nào được bắn.
    /// Không dùng hoạt ảnh Attack vì hoạt ảnh đó vẽ sẵn thanh kiếm; hình cung là một Sprite riêng.
    /// </summary>
    public sealed class PlayerBow : MonoBehaviour
    {
        private static readonly Vector2 ChestOffset = new Vector2(0f, 0.45f);
        private const float HoldDistance = 0.45f;
        private const float MuzzleDistance = 0.6f;

        [SerializeField] private PlayerConfig config;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private ProjectilePool arrowPool;
        [SerializeField] private SpriteRenderer bowRenderer;
        [SerializeField] private LayerMask obstacleLayers;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip shootClip;

        /// <summary>Cung đang được giương trên tay.</summary>
        public bool IsDrawn => bowRenderer.enabled;

        private void OnDisable()
        {
            // Chết giữa lúc giương cung thì coroutine bị dừng, phải tự cất cung.
            if (bowRenderer != null)
            {
                bowRenderer.enabled = false;
            }
        }

        public IEnumerator Shoot(Vector2 facing)
        {
            Draw(facing);
            yield return new WaitForSeconds(config.bowWindup);

            Release(facing);
            yield return new WaitForSeconds(config.bowRecovery);

            bowRenderer.enabled = false;
        }

        private void Draw(Vector2 facing)
        {
            Transform bow = bowRenderer.transform;
            bow.localPosition = ChestOffset + facing * HoldDistance;
            bow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg);

            // Quay lưng về phía màn hình thì người che cung.
            bowRenderer.sortingOrder = facing.y > 0f ? -1 : 1;
            bowRenderer.enabled = true;
        }

        private void Release(Vector2 facing)
        {
            Vector2 chest = (Vector2)transform.position + ChestOffset;
            Vector2 muzzle = chest + facing * MuzzleDistance;

            // Đứng sát tường thì thả tên ngay trước ngực, nếu không tên sẽ xuất hiện bên kia tường.
            if (Physics2D.Linecast(chest, muzzle, obstacleLayers))
            {
                muzzle = chest;
            }

            arrowPool.Get(muzzle).Launch(facing, config.arrowSpeed, stats.Current.BowAttack);
            sfxRequested.RaiseIfSet(shootClip);
        }
    }
}
