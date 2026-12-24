using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DungeonAdventure.Player
{
    /// <summary>
    /// Nơi duy nhất đọc Input System. Bàn phím, gamepad và nút cảm ứng đều đi qua đây,
    /// nên script nhân vật không cần biết đang chạy trên Windows hay Android.
    /// GameManager gọi Initialize/Shutdown; các hệ thống khác chỉ đọc Move và nghe sự kiện.
    /// </summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Input Reader", fileName = "InputReader")]
    public sealed class InputReader : ScriptableObject
    {
        public const string GameplayMapName = "Gameplay";
        public const string SystemMapName = "System";

        [SerializeField] private InputActionAsset actions;

        private InputActionMap gameplayMap;
        private InputActionMap systemMap;
        private InputAction moveAction;
        private bool isInitialized;

        public event Action AttackPressed;
        public event Action SkillPressed;
        public event Action HealthPotionPressed;
        public event Action ManaPotionPressed;
        public event Action InteractPressed;
        public event Action MeleeSelected;
        public event Action BowSelected;
        public event Action InventoryPressed;
        public event Action PausePressed;

        /// <summary>Hướng di chuyển thô. Bằng 0 khi gameplay đang bị khóa.</summary>
        public Vector2 Move =>
            isInitialized && gameplayMap.enabled ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        /// <summary>Lần tấn công gần nhất đến từ chuột (cần kiểm tra có đang bấm lên UI không).</summary>
        public bool LastAttackFromPointer { get; private set; }

        public bool IsGameplayEnabled => isInitialized && gameplayMap.enabled;

        public void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            if (actions == null)
            {
                Debug.LogError("InputReader chưa được gắn file Input Actions.", this);
                return;
            }

            gameplayMap = actions.FindActionMap(GameplayMapName, throwIfNotFound: true);
            systemMap = actions.FindActionMap(SystemMapName, throwIfNotFound: true);
            moveAction = gameplayMap.FindAction("Move", throwIfNotFound: true);

            gameplayMap.FindAction("Attack", true).performed += OnAttack;
            gameplayMap.FindAction("Skill", true).performed += OnSkill;
            gameplayMap.FindAction("UseHealthPotion", true).performed += OnHealthPotion;
            gameplayMap.FindAction("UseManaPotion", true).performed += OnManaPotion;
            gameplayMap.FindAction("Interact", true).performed += OnInteract;
            gameplayMap.FindAction("SelectMelee", true).performed += OnSelectMelee;
            gameplayMap.FindAction("SelectBow", true).performed += OnSelectBow;
            systemMap.FindAction("Inventory", true).performed += OnInventory;
            systemMap.FindAction("Pause", true).performed += OnPause;

            isInitialized = true;
        }

        public void Shutdown()
        {
            if (!isInitialized)
            {
                return;
            }

            gameplayMap.Disable();
            systemMap.Disable();

            gameplayMap.FindAction("Attack", true).performed -= OnAttack;
            gameplayMap.FindAction("Skill", true).performed -= OnSkill;
            gameplayMap.FindAction("UseHealthPotion", true).performed -= OnHealthPotion;
            gameplayMap.FindAction("UseManaPotion", true).performed -= OnManaPotion;
            gameplayMap.FindAction("Interact", true).performed -= OnInteract;
            gameplayMap.FindAction("SelectMelee", true).performed -= OnSelectMelee;
            gameplayMap.FindAction("SelectBow", true).performed -= OnSelectBow;
            systemMap.FindAction("Inventory", true).performed -= OnInventory;
            systemMap.FindAction("Pause", true).performed -= OnPause;

            isInitialized = false;
        }

        /// <param name="gameplay">Cho phép di chuyển và chiến đấu.</param>
        /// <param name="system">Cho phép mở túi đồ và tạm dừng.</param>
        public void SetEnabled(bool gameplay, bool system)
        {
            if (!isInitialized)
            {
                return;
            }

            SetMapEnabled(gameplayMap, gameplay);
            SetMapEnabled(systemMap, system);
        }

        private static void SetMapEnabled(InputActionMap map, bool value)
        {
            if (value)
            {
                map.Enable();
            }
            else
            {
                map.Disable();
            }
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            LastAttackFromPointer = context.control.device is Pointer;
            AttackPressed?.Invoke();
        }

        private void OnSkill(InputAction.CallbackContext _) => SkillPressed?.Invoke();
        private void OnHealthPotion(InputAction.CallbackContext _) => HealthPotionPressed?.Invoke();
        private void OnManaPotion(InputAction.CallbackContext _) => ManaPotionPressed?.Invoke();
        private void OnInteract(InputAction.CallbackContext _) => InteractPressed?.Invoke();
        private void OnSelectMelee(InputAction.CallbackContext _) => MeleeSelected?.Invoke();
        private void OnSelectBow(InputAction.CallbackContext _) => BowSelected?.Invoke();
        private void OnInventory(InputAction.CallbackContext _) => InventoryPressed?.Invoke();
        private void OnPause(InputAction.CallbackContext _) => PausePressed?.Invoke();
    }
}
