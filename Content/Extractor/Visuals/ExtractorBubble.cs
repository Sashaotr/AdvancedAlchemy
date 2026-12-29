
using Microsoft.Xna.Framework;

namespace AdvancedAlchemy.Content.Extractor.Visuals
{
    public sealed class ExtractorBubble
    {
        public Vector2 Position { get; private set; }
        public float Speed { get; }
        public float Age { get; private set; }
        public float MaxOpacity { get; }

        public float Alpha
        {
            get
            {
                return MathHelper.Clamp(Age / 0.2f, 0f, 1f) * MaxOpacity;
            }
        }

        public ExtractorBubble(
            Vector2 position,
            float speed,
            float maxOpacity)
        {
            Position = position;
            Speed = speed;
            MaxOpacity = maxOpacity;
        }

        public void Update(float deltaSeconds)
        {
            Age += deltaSeconds;

            Position = new Vector2(
                Position.X,
                Position.Y - Speed * deltaSeconds
            );
        }
    }
}
