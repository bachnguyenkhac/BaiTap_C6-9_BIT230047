using System.Collections.Generic;
using DungeonAdventure.Core;
using TMPro;
using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>Hiện thông báo ngắn lần lượt, ví dụ "Nhặt Health Potion".</summary>
    public sealed class ToastView : MonoBehaviour
    {
        private const int MaxQueued = 4;

        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text label;
        [SerializeField, Min(0.2f)] private float visibleSeconds = 1.6f;

        private readonly Queue<string> queue = new Queue<string>();
        private float hideAt;

        private void OnEnable()
        {
            toastRequested.Raised += Enqueue;
            group.alpha = 0f;
        }

        private void OnDisable()
        {
            toastRequested.Raised -= Enqueue;
        }

        private void Enqueue(string message)
        {
            if (queue.Count < MaxQueued && (group.alpha <= 0f || label.text != message))
            {
                queue.Enqueue(message);
            }
        }

        private void Update()
        {
            if (Time.unscaledTime < hideAt)
            {
                group.alpha = 1f;
                return;
            }

            if (queue.Count > 0)
            {
                label.text = queue.Dequeue();
                hideAt = Time.unscaledTime + (queue.Count > 0 ? visibleSeconds * 0.6f : visibleSeconds);
                return;
            }

            group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.unscaledDeltaTime * 3f);
        }
    }
}
