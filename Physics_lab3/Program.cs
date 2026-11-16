using System.Numerics;
using Physics_lab3;
using Raylib_cs;

namespace HelloWorld;

internal static class Program
{
    public static void Main()
    {
        
        
        Vector2 positionWall = new Vector2(0, Renderer.width - 100);
        Vector2 positionWall2 = new Vector2(Renderer.height - 100, 0);
        Vector2 wallNorm = new Vector2(0, -1);
        Vector2 wallNorm2 = new Vector2(-1, 0);
        Vector2 velocity = new Vector2(200, 0);
        int gravity = 980;

        var bodies = Renderer.Bodies;
        Body body = new Body(new Vector2(0, 50), new Vector2(300, 0), 20f, 0.2f, Raylib_cs.Color.White);
        Body body2 = new Body(new Vector2(0, 50), new Vector2(400, 0), 15f, 0.4f, Raylib_cs.Color.White);
        bodies.Add(body);
        bodies.Add(body2);
        
        Raylib.InitWindow(Renderer.height, Renderer.width, "Simulation");

        while (!Raylib.WindowShouldClose())
        {
            Raylib.SetTargetFPS(60);
            float dt = Raylib.GetFrameTime();

            for (int i = 0; i < bodies.Count; i++)
            {
                bodies[i].velocity.Y += gravity * dt;
                bodies[i].position += bodies[i].velocity * dt;

                float stateY = bodies[i].position.Y + bodies[i].radius;
                float stateX = bodies[i].position.X + bodies[i].radius;

                if (stateY > positionWall.Y)
                {
                    bodies[i].position.Y = positionWall.Y - bodies[i].radius;

                    float velocityDotNormal = Vector2.Dot(bodies[i].velocity, wallNorm);
                    var j = -(1.0f + 0.5f) * velocityDotNormal;
                    var impulse = wallNorm * j;
                    bodies[i].velocity += impulse;
                }

                if (stateX > positionWall2.X)
                {
                    bodies[i].position.X = positionWall2.X - bodies[i].radius;

                    float velocityDotNormal = Vector2.Dot(bodies[i].velocity, wallNorm2);
                    if (velocityDotNormal < 0)
                    {
                        var j = -(1.0f + 0.5f) * velocityDotNormal;
                        var impulse = wallNorm2 * j;
                        bodies[i].velocity += impulse;
                    }
                }



                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);
                Raylib.DrawText("Hello, world!", 12, 12, 20, Color.White);
                for (int g = 0; g < bodies.Count; g++)
                {
                    Raylib.DrawCircleV(bodies[g].position, bodies[g].radius, bodies[g].color);
                }
            }

            Raylib.DrawRectangle((int)positionWall.X, (int)positionWall.Y, 800, 1, Color.Red);
                Raylib.DrawRectangle((int)positionWall2.X, (int)positionWall2.Y, 1, 800, Color.Green);
                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
    }
}