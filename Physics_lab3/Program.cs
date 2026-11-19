using System.Numerics;
using Physics_lab3;
using Raylib_cs;

namespace HelloWorld;

internal static class Program
{
    public static void Main()
    {
        int gravity = 980;
        int bodiesCount = 50;
        int wallsCount = 4;

        var slow = Renderer.slowBodies;
        var fast = Renderer.fastBodies;
        var walls = Renderer.walls;
        
        var addSlow = Random.Shared.Next(0, bodiesCount);
        var addFast = bodiesCount - addSlow;

        for (int i = 0; i < addSlow; i++)
        {
            Body body = new Body(new Vector2(50, Random.Shared.Next(60, 740)), new Vector2(Random.Shared.Next(250, 800), 0), 20, 20, Color.Green);
            slow.Add(body);
        }
        
        for (int i = 0; i < addFast; i++)
        {
            Body body = new Body(new Vector2(50, Random.Shared.Next(60, 740)), new Vector2(Random.Shared.Next(1500, 2500), 0), 20, 20, Color.White);
            fast.Add(body);
        }

        for (int i = 0; i < wallsCount / 2; i++)
        {
            Body wall = new Body(new Vector2(0, Renderer.height - 40) * i , Vector2.Zero, 20, 800, Color.Red);
            Body wall2 = new Body(new Vector2(Renderer.width - 40, 0) * i, Vector2.Zero, 800, 20, Color.White);
            walls.Add(wall);
            walls.Add(wall2);
        }
        
        List<Body> allBodies = new();
        allBodies.AddRange(slow);
        allBodies.AddRange(fast);
        
        Raylib.InitWindow(Renderer.height, Renderer.width, "Simulation");

        while (!Raylib.WindowShouldClose())
        {
            Raylib.SetTargetFPS(60);
            float dt = Raylib.GetFrameTime();

            for (int i = 0; i < allBodies.Count; i++)
            {
                allBodies[i].velocity.Y += gravity * dt;
                allBodies[i].position += allBodies[i].velocity * dt;
            }
            for (int b = 0; b < allBodies.Count; b++)
            {
                var bodyA = allBodies[b];
                    
                    //столкновение боди с боди
                    for (int d = b + 1; d < allBodies.Count; d++)
                    {
                        var bodyB =  allBodies[d];
                        var (normal, pen) = Renderer.Collision(bodyA, bodyB);
                        
                        if (normal == Vector2.Zero) continue;
                        
                        bodyA.position += normal * pen;
                        
                        Vector2 relativeVelocity = bodyA.velocity - bodyB.velocity;
                        float velocityAlongNormal = Vector2.Dot(relativeVelocity, normal);
                        
                        if (velocityAlongNormal > 0) continue;
                        
                            float restitution = 0.5f; //упругость
                            float j = -(1f + restitution) * velocityAlongNormal / 2f;
                            Vector2 impulse = normal * j;
                            bodyA.velocity += impulse;
                            bodyB.velocity -= impulse;
                        
                    }

                    //столкновение боди и стен
                    for (int w = 0; w < wallsCount; w++)
                    {
                        var wall = walls[w];

                        var (normal, pen) = Renderer.Collision(bodyA, wall);

                        if (normal == Vector2.Zero) continue;

                        bodyA.position += normal * pen;
                        float velocityDotNormal = Vector2.Dot(bodyA.velocity, normal);

                        if (velocityDotNormal < 0)
                        {
                            float j = -(1f + 0.5f) * velocityDotNormal;
                            bodyA.velocity += normal * j;
                        }
                    }
                }
            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            Raylib.DrawText("Hello, world!", 20, 20, 20, Color.White);

            foreach (var body in allBodies)
            {
                Raylib.DrawRectangle((int)body.position.X, (int)body.position.Y, body.width,body.height , body.color );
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