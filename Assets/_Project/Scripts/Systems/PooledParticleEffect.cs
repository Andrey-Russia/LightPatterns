using UnityEngine;

namespace LightsPattern.Systems
{
    public sealed class PooledParticleEffect : MonoBehaviour
    {
        private ParticleSystem _particles;
        private ParticleEffectPool _owner;
        private bool _isBorrowed;

        private void Awake()
        {
            _particles = GetComponent<ParticleSystem>();

            ParticleSystem.MainModule main = _particles.main;

            main.playOnAwake = false;
            main.loop = false;
            main.useUnscaledTime = false;
            main.stopAction = ParticleSystemStopAction.Callback;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        }

        internal void Initialize(ParticleEffectPool owner)
        {
            _owner = owner;
        }

        internal void PlayAt(Vector3 position)
        {
            transform.position = position;

            _isBorrowed = true;

            gameObject.SetActive(true);
            _particles.Play(true);
        }

        private void OnParticleSystemStopped()
        {
            if (!_isBorrowed)
            {
                return;
            }

            _isBorrowed = false;

            if (_owner != null)
            {
                _owner.Return(this);
            }
        }
    }
}