using System.Collections.Generic;
using DungeonAdventure.Core;
using DungeonAdventure.Items;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Tìm vật thể gần nhất có thể tương tác (rương, cửa, bàn thờ) và kích hoạt khi bấm nút.</summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        private const float ScanInterval = 0.1f;

        [SerializeField] private InputReader input;
        [SerializeField] private LayerMask interactableLayers;
        [SerializeField, Min(0.1f)] private float radius = 1.1f;
        [SerializeField] private StringEventChannel promptChanged;

        private readonly List<Collider2D> results = new List<Collider2D>(8);
        private IInteractable current;
        private string currentPrompt = string.Empty;
        private float nextScan;

        private void OnEnable()
        {
            input.InteractPressed += Interact;
        }

        private void OnDisable()
        {
            input.InteractPressed -= Interact;
            SetCurrent(null);
        }

        private void Update()
        {
            if (Time.time >= nextScan)
            {
                nextScan = Time.time + ScanInterval;
                SetCurrent(FindNearest());
            }
        }

        private IInteractable FindNearest()
        {
            Vector2 origin = (Vector2)transform.position + Vector2.up * 0.3f;
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(interactableLayers);
            Physics2D.OverlapCircle(origin, radius, filter, results);

            IInteractable nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (Collider2D candidate in results)
            {
                var interactable = candidate.GetComponentInParent<IInteractable>();
                if (interactable == null || !interactable.CanInteract)
                {
                    continue;
                }

                float distance = Vector2.Distance(origin, candidate.ClosestPoint(origin));
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = interactable;
                }
            }

            return nearest;
        }

        private void SetCurrent(IInteractable interactable)
        {
            current = interactable;
            string prompt = interactable != null ? interactable.Prompt : string.Empty;
            if (prompt != currentPrompt)
            {
                currentPrompt = prompt;
                promptChanged.Raise(prompt);
            }
        }

        private void Interact()
        {
            if (current != null && current.CanInteract)
            {
                current.Interact();
                nextScan = 0f;
            }
        }
    }
}
