using System.Numerics;
using Physics_lab3;
using Raylib_cs;

enum SimulationMode
{
    Discrete,
    Multi,
    CCD
}

internal static class Program
{
    public static void Main()
    {
        int gravity = 980;
        string nameModel = "Discret";
        
        var slow = Renderer.slowBodies;
        var fast = Renderer.fastBodies;
        var walls = Renderer.walls;
        var all = Renderer.allBodies;

        

        Raylib.InitWindow(Renderer.width, Renderer.height, "Simulation");
        
        Raylib.SetTargetFPS(60);
        
        const double physicsStep = 1f / 60f;
        const float dt = (float)physicsStep;
        double accumulator = 0.0;
        
        SimulationMode mode = SimulationMode.Discrete;
        
        Renderer.CreateBodies(all, slow, fast, walls);
        
        while (!Raylib.WindowShouldClose())
        {
            accumulator += Raylib.GetFrameTime();

            if (Raylib.IsKeyPressed(KeyboardKey.Q))
            {
                nameModel = "Discret";
                
                mode = SimulationMode.Discrete;
                
                all.Clear();
                fast.Clear();
                slow.Clear();
                walls.Clear();
                
                Renderer.CreateBodies(all, slow, fast, walls);
                
                accumulator = 0.0;
            }
            
            else if (Raylib.IsKeyPressed(KeyboardKey.W))
            {
                nameModel = "Multi-rate";
                
                mode = SimulationMode.Multi;
                
                all.Clear();
                fast.Clear();
                slow.Clear();
                walls.Clear();
                
                Renderer.CreateBodies(all, slow, fast, walls);
                
                accumulator = 0.0;
            }
            
            else if (Raylib.IsKeyPressed(KeyboardKey.E))
            {
                nameModel = "CCD";
                
                mode = SimulationMode.CCD;
                
                all.Clear();
                fast.Clear();
                slow.Clear();
                walls.Clear();
                
                Renderer.CreateBodies(all, slow, fast, walls);
                
                accumulator = 0.0;
            }
            
            while (accumulator >= physicsStep)
            {
                if (mode == SimulationMode.Discrete)
                {
                    Worlds.SimulateDiscrete(all, slow, fast, walls, dt, gravity);
                }
                else if (mode == SimulationMode.Multi)
                {
                    Worlds.SimulateMulti(slow, fast, walls, dt, gravity);
                }
                else if (mode == SimulationMode.CCD)
                {
                    Worlds.SimulateCCD(slow, fast, walls, dt, gravity);
                }
                Renderer.RemoveEscapedBodies(all, slow, fast, walls);
                accumulator -= physicsStep;
            }
            
            
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            
            
            Raylib.DrawText(nameModel, 20, 20, 20, Color.White);
            Raylib.DrawText( $"{fast.Count} / {Renderer.addFast}" , 20, 50, 20, Color.White);
            Raylib.DrawText( $"{slow.Count} / {Renderer.addSlow}", 20, 80, 20, Color.White);

            foreach (var body in all)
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