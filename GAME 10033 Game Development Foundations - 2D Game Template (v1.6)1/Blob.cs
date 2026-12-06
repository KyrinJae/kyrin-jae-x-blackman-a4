using System.Numerics;

namespace MohawkGame2D
{
    public class Blob
    {
        public Vector2 Position { get; private set; }
        public bool Alive { get; private set; } = true;

        public Blob(Vector2 position)
        {
            Position = position;
        }

        public void Move(Vector2 player, float elapsed)
        {
            Vector2 direction = player - Position;
            float step = 80 * elapsed;

            // Stop at the player if the next step would go past them.
            if (direction.Length() <= step)
            {
                Position = player;
            }
            else
            {
                direction = Vector2.Normalize(direction);
                Position += direction * step;
            }
        }

        public void Remove()
        {
            Alive = false;
        }
    }
}