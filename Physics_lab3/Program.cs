using System.Numerics;
using Physics_lab3;
using Raylib_cs;

namespace HelloWorld;

internal static class Program
{
    public static void Main()
    {
        int gravity = 980;
        int bodiesCount = 5;
        int wallsCount = 4;

        var bodies = Renderer.Bodies;
        var walls = Renderer.Walls;
        

        for (int i = 0; i < bodiesCount; i++)
        {
            
            Body body = new Body(new Vector2(0, 50), new Vector2(Random.Shared.Next(250, 1000), 0), 20, 0.2f, Raylib_cs.Color.White);
            bodies.Add(body);
        }

        for (int i = 0; i < bodiesCount / 2; i++)
        {
            Wall wall = new Wall(new Vector2(0, Renderer.height - 20) * i , 20, 800);
            Wall wall2 = new Wall(new Vector2(Renderer.width - 20, 0) * i, 800, 20);
            walls.Add(wall);
            walls.Add(wall2);
        }
        
        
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


                for (int b = 0; b < bodiesCount; b++)
                {
                    
                    //столкновение боди с боди
                    for (int d = b + 1; d < bodiesCount; d++)
                    {
                        var bodyA = bodies[b];
                        var bodyB =  bodies[d];
                        var normal = Renderer.Collision(bodyA, bodyB);
                        if (normal == Vector2.Zero) continue;
                        
                        float velocityDotNormal = Vector2.Dot(bodyA.velocity, normal);
                        var j = -(1.0f + 0.5f) * velocityDotNormal;
                        var impulse = normal * j;
                        bodyA.velocity += impulse;
                    }

                    //столкновение боди и стен
                    for (int w = 0; w < wallsCount; w++)
                    {
                        
                    }
                }
                
            }
            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            Raylib.DrawText("Hello, world!", 20, 20, 20, Color.White);

            foreach (var body in bodies)
            {
                Raylib.DrawRectangle((int)body.position.X, (int)body.position.Y, body.radius,body.radius , Color.White );
            }
            

            foreach (var wall in walls)
            {
                Raylib.DrawRectangle((int)wall.position.X, (int)wall.position.Y, wall.width, wall.height, Color.Red);
            }

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}