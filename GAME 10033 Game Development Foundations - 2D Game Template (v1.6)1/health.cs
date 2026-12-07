using System.Numerics;

namespace MohawkGame2D
{
    public class HealthPack
    {
        const float PickupRange = 28f;
        const int HealAmount = 25;

        public Vector2 Position { get; }
        public bool Collected { get; private set; }

        public HealthPack(Vector2 position)
        {
            Position = position;
        }

        public int TryCollect(Vector2 playerPosition, int health, int maxHealth)
        {
            if (Collected || health >= maxHealth ||
                Vector2.Distance(playerPosition, Position) > PickupRange)
            {
                return health;
            }

            Collected = true;
            return System.Math.Min(health + HealAmount, maxHealth);
        }

        public void Render()
        {
            if (Collected)
                return;

            float x = Position.X;
            float y = Position.Y;

            // Draw a red cross on a gray square.
            Draw.SetFillColor(Color.LightGray);
            Draw.Rectangle(x - 11, y - 11, 22, 22);

            Draw.SetFillColor(Color.Red);
            Draw.Rectangle(x - 7, y - 2, 14, 4);
            Draw.Rectangle(x - 2, y - 7, 4, 14);
        }
    }
}