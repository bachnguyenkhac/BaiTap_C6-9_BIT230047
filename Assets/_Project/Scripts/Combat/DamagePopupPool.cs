using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Bể tái sử dụng cho các đối tượng hiển thị số sát thương bay lên.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Pools/Damage Popup", fileName = "DamagePopupPool")]
    public sealed class DamagePopupPool : ComponentPool<DamagePopup>
    {
    }
}
