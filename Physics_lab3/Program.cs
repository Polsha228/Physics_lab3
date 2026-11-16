using System.Numerics;
using Physics_lab3;
using Raylib_cs;

namespace HelloWorld;

internal static class Program
{
    public static void Main()
    {
        Vector2 positionBody = new Vector2(0, 50);
        Vector2 positionWall = new Vector2(0, Renderer.width - 100);
        Vector2 positionWall2 = new Vector2(Renderer.height - 100, 0);
        Vector2 wallNorm = new Vector2(0, -1);
        Vector2 wallNorm2 = new Vector2(-1, 0);
        Vector2 velocity = new Vector2(200, 0);
        int gravity = 980;
        Body body = new Body(positionBody, velocity, 20f, 0.2f, Raylib_cs.Color.White);
        
        Raylib.InitWindow(Renderer.height, Renderer.width, "Simulation");

        while (!Raylib.WindowShouldClose())
        {
            Raylib.SetTargetFPS(60);
            float dt = Raylib.GetFrameTime();
            
            body.velocity.Y += gravity * dt;
            body.position += body.velocity * dt;
            
            float state_y = body.position.Y + body.radius;

            if (state_y > positionWall.Y)
            {
                body.position.Y = positionWall.Y - body.radius;
    
                float velocityDotNormal = Vector2.Dot(body.velocity, wallNorm);
                var j = -(1.0f + 0.5f) * velocityDotNormal;
                var impulse = wallNorm * j;
                body.velocity += impulse;
            }
            

            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            Raylib.DrawText("Hello, world!", 12, 12, 20, Color.White);
            
            Raylib.DrawCircleV(body.position, body.radius, body.color);
            Raylib.DrawRectangle((int)positionWall.X, (int)positionWall.Y, 800, 1, Color.Red);
            Raylib.DrawRectangle((int)positionWall2.X, (int)positionWall2.Y, 1, 800, Color.Green);
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}