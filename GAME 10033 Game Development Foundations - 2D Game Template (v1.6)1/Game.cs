using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        const int Radius = 13;
        const int Speed = 220;
        Vector2 player;

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Blob Rush");
            Draw.SetLineSize(0);
            player = new Vector2(400, 330);
        }

        public void Update()
        {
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
                player += direction * Speed * Time.DeltaTime;
            }

            player.X = Math.Clamp(player.X, Radius, 800 - Radius);
            player.Y = Math.Clamp(player.Y, 60 + Radius, 600 - Radius);

            Window.ClearBackground(new Color("#182536"));
            Draw.SetFillColor("#72CFFF");
            Draw.Circle(player, Radius);

            Text.Color = Color.White;
            Text.Size = 22;
            Text.Draw("Blob Rush | WASD to move", 20, 20);
        }
    }
}