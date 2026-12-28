using Microsoft.Xna.Framework;

namespace AdvancedAlchemy.Content.Systems
{
    public sealed class ExtractorBubble
    {
        public Vector2 Position { get; private set; }
        public float Speed { get; }
        public float Age { get; private set; }

        public float Alpha
        {
            get
            {
                return MathHelper.Clamp(Age / 0.2f, 0f, 1f) * 0.5f;
            }
        }

        public ExtractorBubble(Vector2 position, float speed)
        {
            Position = position;
            Speed = speed;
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