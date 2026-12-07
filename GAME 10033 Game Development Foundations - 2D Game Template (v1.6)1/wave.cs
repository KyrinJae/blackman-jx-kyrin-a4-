using System.Numerics;

namespace MohawkGame2D
{
    public class Wave
    {
        public const int TotalWaves = 3;

        public int Number { get; private set; } = 1;
        public bool Won { get; private set; }

        public void SpawnBlobs(Blob[] blobs)
        {
            // Blobs get faster each wave.
            float speed = 80f + (Number - 1) * 25f;

            blobs[0] = new Blob(new Vector2(80, 100), speed);
            blobs[1] = new Blob(new Vector2(720, 100), speed);
            blobs[2] = new Blob(new Vector2(80, 500), speed);
            blobs[3] = new Blob(new Vector2(720, 500), speed);
        }

        public void CheckForClear(Blob[] blobs)
        {
            // Keep the current wave going while any blob is alive.
            for (int i = 0; i < blobs.Length; i++)
            {
                if (blobs[i].Alive)
                    return;
            }

            if (Number == TotalWaves)
            {
                Won = true;
                return;
            }

            Number++;
            SpawnBlobs(blobs);
        }
    }
}