using UnityEngine;

namespace Assets.App101.Scripts.Shared
{
    public class Spring
    {
        public float Target { set; get; }

        public float Value { get; private set; }
        public bool Moving
        {
            get
            {
                return Velocity > 0.0001f || Mathf.Abs(Target - Value) > 0.0001f;
            }
        }

        private float Velocity;

        private const float StopThreshold = 0.0001f;
        private const float Frequency = 1f;      // Higher = faster snap/movement
        private const float DampingRatio = 0.5f; // Lower = more overshoot and bounces (0.1 to 0.5 is ideal)

        private const float AngularFrequency = Frequency * 2f * Mathf.PI;
        private const float AngularFrequencySquared = AngularFrequency * AngularFrequency;
        private const float DampingCoeff = 2f * DampingRatio * AngularFrequency;

        public Spring(float startValue)
        {
            Target = startValue;
            Value = startValue;
        }

        public void Tick(float deltaTime)
        {
            var displacement = Value - Target;
            var acceleration = (-AngularFrequencySquared * displacement) - (DampingCoeff * Velocity);

            Velocity += acceleration * deltaTime;
            Value += Velocity * deltaTime;
        }

    }
}
