using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>
    /// Bể tái sử dụng đối tượng (đạn, hiệu ứng, số sát thương) để tránh Instantiate/Destroy liên tục.
    /// Đối tượng thuộc Scene đang chơi nên có thể bị hủy khi đổi màn; Get sẽ tự bỏ qua chúng.
    /// </summary>
    public abstract class ComponentPool<T> : ScriptableObject where T : Component
    {
        [SerializeField] private T prefab;

        [NonSerialized] private readonly Stack<T> available = new Stack<T>();

        public T Get(Vector3 position)
        {
            T instance = null;
            while (instance == null && available.Count > 0)
            {
                instance = available.Pop();
            }

            if (instance == null)
            {
                instance = Instantiate(prefab);
            }

            instance.transform.position = position;
            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Release(T instance)
        {
            if (instance == null || !instance.gameObject.activeSelf)
            {
                return;
            }

            instance.gameObject.SetActive(false);
            available.Push(instance);
        }
    }
}
