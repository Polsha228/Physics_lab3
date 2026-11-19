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

        Renderer renderer = new Renderer();
        
        var slow = Renderer.slowBodies;
        var fast = Renderer.fastBodies;
        var walls = Renderer.walls;
        
        var addSlow = Random.Shared.Next(0, bodiesCount);
        var addFast = bodiesCount - addSlow;
        //убрать ужас кошмар псж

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

            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.SlowCollision(slow, walls);
            Renderer.FastCollision(fast, slow, walls);
            
            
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