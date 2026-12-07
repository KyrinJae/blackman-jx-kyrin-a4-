using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        const int Width = 800;
        const int Height = 600;
        const float AttackRange = 55f;
        const float ContactRange = 33f;

        Vector2 playerPosition;
        Blob[] blobs = new Blob[4];
        HealthPack[] healthPacks = new HealthPack[4];
        Wave wave = new Wave();

        int health = 100;
        float damageCooldown;

        public void Setup()
        {
            Window.SetSize(Width, Height);
            Window.SetTitle("Blob Rush");
            Draw.SetLineSize(0);

            playerPosition = new Vector2(400, 330);

            blobs[0] = new Blob(new Vector2(80, 100), 80f);
            blobs[1] = new Blob(new Vector2(720, 100), 80f);
            blobs[2] = new Blob(new Vector2(80, 500), 80f);
            blobs[3] = new Blob(new Vector2(720, 500), 80f);

            healthPacks[0] = new HealthPack(new Vector2(200, 160));
            healthPacks[1] = new HealthPack(new Vector2(600, 160));
            healthPacks[2] = new HealthPack(new Vector2(200, 460));
            healthPacks[3] = new HealthPack(new Vector2(600, 460));
        }

        public void Update()
        {
            if (health <= 0 || wave.Won)
            {
                Window.ClearBackground(Color.White);
                Text.Color = Color.Black;
                Text.Size = 36;

                if (health <= 0)
                    Text.Draw("Game Over", 300, 270);
                else
                    Text.Draw("You Win!", 320, 270);

                return;
            }

            damageCooldown -= Time.DeltaTime;

            Vector2 direction = Vector2.Zero;

            if (Input.IsKeyboardKeyDown(KeyboardKey.W))
                direction.Y--;
            if (Input.IsKeyboardKeyDown(KeyboardKey.S))
                direction.Y++;
            if (Input.IsKeyboardKeyDown(KeyboardKey.A))
                direction.X--;
            if (Input.IsKeyboardKeyDown(KeyboardKey.D))
                direction.X++;

            // Keep diagonal movement at the same speed.
            if (direction != Vector2.Zero)
            {
                direction = Vector2.Normalize(direction);
                playerPosition += direction * 220f * Time.DeltaTime;
            }

            // Keep the whole character inside the window.
            playerPosition.X = System.Math.Clamp(playerPosition.X, 18f, Width - 18f);
            playerPosition.Y = System.Math.Clamp(playerPosition.Y, 31f, Height - 31f);

            // A Space press defeats any live blob within range.
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space))
            {
                for (int i = 0; i < blobs.Length; i++)
                {
                    if (blobs[i].Alive &&
                        Vector2.Distance(playerPosition, blobs[i].Position) <= AttackRange)
                    {
                        blobs[i].Remove();
                    }
                }
            }

            Window.ClearBackground(Color.White);

            for (int i = 0; i < blobs.Length; i++)
            {
                blobs[i].Move(playerPosition, Time.DeltaTime);

                // A live blob can damage the player once per second.
                if (blobs[i].Alive && damageCooldown <= 0f &&
                    Vector2.Distance(playerPosition, blobs[i].Position) <= ContactRange)
                {
                    health -= 10;
                    damageCooldown = 1f;
                }

                blobs[i].Render();
            }
            for (int i = 0; i < healthPacks.Length; i++)
            {
                health = healthPacks[i].TryCollect(playerPosition, health, 100);
                healthPacks[i].Render();
            }
            DrawPlayer();

            Text.Color = Color.Black;
            Text.Size = 22;
            Text.Draw($"Wave {wave.Number}/{Wave.TotalWaves}   Health: {health}", 20, 20);

            if (health > 0)
                wave.CheckForClear(blobs);
        }

        private void DrawPlayer()
        {
            float x = playerPosition.X;
            float y = playerPosition.Y;

            // Pants and shoes
            Draw.SetFillColor(Color.Gray);
            Draw.Rectangle(x - 10, y + 8, 8, 19);
            Draw.Rectangle(x + 2, y + 8, 8, 19);

            Draw.SetFillColor(Color.White);
            Draw.Rectangle(x - 13, y + 26, 11, 5);
            Draw.Rectangle(x + 2, y + 26, 11, 5);

            // Shirt and sleeves
            Draw.SetFillColor(Color.Cyan);
            Draw.Rectangle(x - 11, y - 9, 22, 20);
            Draw.Rectangle(x - 17, y - 7, 6, 12);
            Draw.Rectangle(x + 11, y - 7, 6, 12);

            // Head and hands
            Draw.SetFillColor(Color.Yellow);
            Draw.Circle(new Vector2(x, y - 20), 11);
            Draw.Circle(new Vector2(x - 14, y + 7), 4);
            Draw.Circle(new Vector2(x + 14, y + 7), 4);

            // Hair and eyes
            Draw.SetFillColor(Color.DarkGray);
            Draw.Rectangle(x - 8, y - 29, 16, 5);

            Draw.SetFillColor(Color.Black);
            Draw.Circle(new Vector2(x - 4, y - 20), 1.5f);
            Draw.Circle(new Vector2(x + 4, y - 20), 1.5f);
        }
    }
}