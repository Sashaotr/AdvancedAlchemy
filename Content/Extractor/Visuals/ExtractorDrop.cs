
using Microsoft.Xna.Framework;

namespace AdvancedAlchemy.Content.Extractor.Visuals
{
    public sealed class ExtractorDrop
    {
        public Vector2 Position { get; private set; }
        public float Age { get; private set; }
        public float Speed { get; }
        public Color BaseColor { get; }
        public bool IsSecondary { get; }

        public const float FormationDuration = 0.15f;

        public float FormationProgress =>
            MathHelper.Clamp(Age / FormationDuration, 0f, 1f);

        public ExtractorDrop(
            Vector2 position,
            float speed,
            Color baseColor,
            bool isSecondary)
        {
            Position = position;
            Speed = speed;
            BaseColor = baseColor;
            IsSecondary = isSecondary;
        }

        public void Update(float deltaSeconds)
        {
            Age += deltaSeconds;

            Position = new Vector2(
                Position.X,
                Position.Y + Speed * deltaSeconds
            );
        }
    }
}
