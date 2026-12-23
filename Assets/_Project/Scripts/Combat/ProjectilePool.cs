using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Bể tái sử dụng cho đạn của người chơi và quái vật.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Pools/Projectile", fileName = "ProjectilePool")]
    public sealed class ProjectilePool : ComponentPool<Projectile>
    {
    }
}
