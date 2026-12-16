using DungeonAdventure.Items;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Thả vàng và vật phẩm khi quái chết.</summary>
    public sealed class LootDropper : MonoBehaviour
    {
        [SerializeField] private ItemPickup pickupPrefab;
        [SerializeField] private LayerMask obstacleLayers;

        public void Drop(EnemyData data)
        {
            if (data.gold > 0)
            {
                Spawn(null, data.gold);
            }

            foreach (EnemyData.Drop drop in data.drops)
            {
                if (drop.item != null && Random.value <= drop.chance)
                {
                    Spawn(drop.item, 0);
                }
            }
        }

        private void Spawn(ItemData item, int gold)
        {
            Vector2 origin = (Vector2)transform.position + Vector2.up * 0.2f;
            Vector2 position = origin + Random.insideUnitCircle * 0.6f;

            // Không để đồ rơi vào trong tường.
            if (Physics2D.Linecast(origin, position, obstacleLayers))
            {
                position = origin;
            }

            Instantiate(pickupPrefab, position, Quaternion.identity).SetContent(item, 1, gold);
        }
    }
}
