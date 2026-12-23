using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Bể tái sử dụng cho hiệu ứng một lần như tia lửa khi trúng đòn.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Pools/Effect", fileName = "EffectPool")]
    public sealed class EffectPool : ComponentPool<OneShotEffect>
    {
    }
}
