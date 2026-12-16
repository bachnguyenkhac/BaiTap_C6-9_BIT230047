using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    [CreateAssetMenu(menuName = "Dungeon Adventure/Pools/Projectile", fileName = "ProjectilePool")]
    public sealed class ProjectilePool : ComponentPool<Projectile>
    {
    }
}
