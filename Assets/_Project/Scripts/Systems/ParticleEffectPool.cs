using UnityEngine;
using UnityEngine.Pool;

namespace LightsPattern.Systems
{
    public sealed class ParticleEffectPool : MonoBehaviour
    {
        [SerializeField] private PooledParticleEffect _prefab;

        [SerializeField] private int _capacity = 8;

        private ObjectPool<PooledParticleEffect> _pool;
        private bool _isDisposing;

        private void Awake()
        {
            int capacity = Mathf.Max(1, _capacity);

            _pool = new ObjectPool<PooledParticleEffect>(createFunc: CreateEffect, actionOnGet: null, actionOnRelease: HideEffect, actionOnDestroy: DestroyEffect, collectionCheck: true, defaultCapacity: capacity, maxSize: capacity);

            PooledParticleEffect[] effects = new PooledParticleEffect[capacity];

            for (int i = 0; i < effects.Length; i++)
            {
                effects[i] = _pool.Get();
            }

            for (int i = 0; i < effects.Length; i++)
            {
                _pool.Release(effects[i]);
            }
        }

        private void OnDestroy()
        {
            _isDisposing = true;
            _pool?.Clear();
        }

        public void Play(Vector3 position)
        {
            if (!isActiveAndEnabled || _pool == null || _pool.CountInactive == 0)
            {
                return;
            }

            PooledParticleEffect effect = _pool.Get();
            effect.PlayAt(position);
        }

        internal void Return(PooledParticleEffect effect)
        {
            if (_isDisposing || _pool == null)
            {
                return;
            }

            _pool.Release(effect);
        }

        private PooledParticleEffect CreateEffect()
        {
            PooledParticleEffect effect = Instantiate(_prefab, transform);

            effect.Initialize(this);
            effect.gameObject.SetActive(false);

            return effect;
        }

        private void HideEffect(PooledParticleEffect effect)
        {
            effect.gameObject.SetActive(false);
        }

        private void DestroyEffect(PooledParticleEffect effect)
        {
            if (effect != null)
            {
                Destroy(effect.gameObject);
            }
        }
    }
}