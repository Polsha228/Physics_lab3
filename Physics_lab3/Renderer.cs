namespace Physics_lab3;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs; 

public class Renderer
{
    public static int height = 800;
    public static int width = 800;
    public static List<Body> Bodies = new ();
    public static List<Wall> Walls = new ();

    public static Vector2 Collision(Body a, Body b)
    {
        Vector2 normal;
        //float penetration;
        
        //eсли overlap > 0, то они пересекаются
        float overlapX = Math.Min(a.position.X + a.radius, b.position.X + b.radius) - Math.Max(a.position.X, b.position.X);
        float overlapY = Math.Min(a.position.Y +  a.radius, b.position.Y + b.radius) - Math.Max(a.position.Y, b.position.Y);
        if (overlapX > 0 && overlapY > 0)
        {
            if (overlapX < overlapY)
            {
                //penetration = overlapX;
                float centerA = a.position.X + a.radius / 2f;
                float centerB = b.position.X + b.radius / 2f;

                //eсли a левее b, нормаль смотрит влево (-1, 0)
                normal = centerA < centerB ? new Vector2(-1, 0) : new Vector2(1, 0);
            }
            else
            {
                //penetration = overlapY;
                float centerA = a.position.Y + a.radius / 2f;
                float centerB = b.position.Y + b.radius / 2f;

                //eсли a выше b, нормаль смотрит вверх (0, -1)
                normal = centerA < centerB ? new Vector2(0, -1) : new Vector2(0, 1);
            }

            return normal;
        }
        return Vector2.Zero;
        
    }
    
}