using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    [CreateAssetMenu(menuName = "Dungeon Adventure/Pools/Effect", fileName = "EffectPool")]
    public sealed class EffectPool : ComponentPool<OneShotEffect>
    {
    }
}
