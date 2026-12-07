using System.Numerics;

namespace MohawkGame2D
{
    public class Blob
    {
        public const int Radius = 15;

        private readonly float speed;

        public Vector2 Position { get; private set; }
        public bool Alive { get; private set; } = true;

        public Blob(Vector2 startPosition, float speed)
        {
            Position = startPosition;
            this.speed = speed;
        }

        public void Move(Vector2 playerPosition, float elapsed)
        {
            if (!Alive)
                return;

            Vector2 direction = playerPosition - Position;
            float step = speed * elapsed;

            // Stop at the player's position if the next step would overshoot.
            if (direction.Length() <= step)
            {
                Position = playerPosition;
                return;
            }

            Position += Vector2.Normalize(direction) * step;
        }

        public void Render()
        {
            if (!Alive)
                return;

            Draw.SetFillColor(Color.Green);
            Draw.Circle(Position, Radius);

            // Place the eyes relative to the blob's center.
            Draw.SetFillColor(Color.Black);
            Draw.Circle(Position + new Vector2(-5, -3), 2);
            Draw.Circle(Position + new Vector2(5, -3), 2);
        }

        public void Remove()
        {
            Alive = false;
        }
    }
}