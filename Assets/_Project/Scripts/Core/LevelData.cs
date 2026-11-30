using UnityEngine;

namespace LightsPattern.Core
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "Light Patterns/Levels/Level Data")]
    public sealed class LevelData : ScriptableObject
    {
        [SerializeField] private int _requiredSparkCount = 10;

        [SerializeField] private float _chargePerSpark = 20f;

        public int RequiredSparkCount => Mathf.Max(1, _requiredSparkCount);

        public float ChargePerSpark => Mathf.Max(0f, _chargePerSpark);
    }
}