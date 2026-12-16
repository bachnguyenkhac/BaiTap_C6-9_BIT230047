using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Mã cố định của một vật thể trong màn, dùng để lưu rương đã mở, quái đã hạ...</summary>
    public sealed class PersistentId : MonoBehaviour
    {
        [SerializeField] private string id;

        public string Value => id;
    }
}
