using System;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy.States;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Gốc của một con quái: nối máu, cảm biến, di chuyển, đòn đánh với máy trạng thái.</summary>
    [RequireComponent(typeof(Health))]
    public sealed class EnemyController : MonoBehaviour
    {
        private const float CorpseSeconds = 1.2f;

        [SerializeField] private EnemyData data;
        [SerializeField] private GameSession session;
        [SerializeField] private PersistentId persistentId;
        [SerializeField] private EnemyMovement movement;
        [SerializeField] private EnemySensor sensor;
        [SerializeField] private EnemyAnimator enemyAnimator;
        [SerializeField] private LootDropper lootDropper;
        [SerializeField] private Collider2D bodyCollider;
        [SerializeField] private IntEventChannel enemyKilled;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip deathClip;

        private EnemyStateMachine stateMachine;

        public event Action Died;

        public EnemyData Data => data;
        public EnemyMovement Movement => movement;
        public EnemySensor Sensor => sensor;
        public EnemyAnimator Animator => enemyAnimator;
        public IEnemyAttack Attack { get; private set; }
        public Health Health { get; private set; }
        public Vector2 HomePosition { get; private set; }
        public EnemyStateId State => stateMachine.Current;

        private void Awake()
        {
            Health = GetComponent<Health>();
            Attack = GetComponent<IEnemyAttack>();
            Attack.Initialize(data);
            sensor.Initialize(data.detectionRange);
            movement.Speed = data.moveSpeed;
            HomePosition = transform.position;
            Health.Initialize(data.health, data.health, data.defense);
            stateMachine = new EnemyStateMachine(this, new IdleState(), new PatrolState(), new ChaseState(),
                new AttackState(), new HurtState(), new DeathState());
        }

        private void OnEnable()
        {
            Health.Damaged += OnDamaged;
            Health.Died += OnDied;
        }

        private void OnDisable()
        {
            Health.Damaged -= OnDamaged;
            Health.Died -= OnDied;
        }

        private void Start()
        {
            if (persistentId != null && session.IsCompleted(persistentId.Value))
            {
                Destroy(gameObject);
                return;
            }

            stateMachine.Change(EnemyStateId.Idle);
        }

        private void Update()
        {
            stateMachine.Tick();
        }

        private void OnDamaged(DamageInfo info, int amount)
        {
            sensor.Alert();
            if (Health.IsDead || data.immuneToStagger)
            {
                return;
            }

            Vector2 away = (movement.Position - info.Origin).normalized;
            movement.ApplyKnockback(away * info.Knockback);
            stateMachine.Change(EnemyStateId.Hurt);
        }

        private void OnDied()
        {
            stateMachine.Change(EnemyStateId.Death);
            bodyCollider.enabled = false;
            lootDropper.Drop(data);
            if (persistentId != null)
            {
                session.MarkCompleted(persistentId.Value);
            }

            sfxRequested.RaiseIfSet(deathClip);
            enemyKilled.Raise(data.experience);
            Died?.Invoke();
            Destroy(gameObject, CorpseSeconds);
        }
    }
}
