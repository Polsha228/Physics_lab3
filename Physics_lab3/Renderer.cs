namespace Physics_lab3;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs; 

public class Renderer
{
    public static int height = 800;
    public static int width = 800;
    public static List<Body> slowBodies = new ();
    public static List<Body> fastBodies = new ();
    public static List<Body> walls = new ();

    public static (Vector2, float) Collision(Body a, Body b)
    {
        Vector2 normal;
        float penetration;
        
        //eсли overlap > 0, то они пересекаются
        float overlapX = Math.Min(a.position.X + a.width, b.position.X + b.width) - Math.Max(a.position.X, b.position.X);
        float overlapY = Math.Min(a.position.Y +  a.height, b.position.Y + b.height) - Math.Max(a.position.Y, b.position.Y);
        if (overlapX > 0 && overlapY > 0)
        {
            if (overlapX < overlapY)
            {
                penetration = overlapX;
                float centerA = a.position.X + a.width / 2f;
                float centerB = b.position.X + b.width / 2f;

                //eсли a левее b, нормаль смотрит влево (-1, 0)
                normal = centerA < centerB ? new Vector2(-1, 0) : new Vector2(1, 0);
            }
            else
            {
                penetration = overlapY;
                float centerA = a.position.Y + a.height / 2f;
                float centerB = b.position.Y + b.height / 2f;

                //eсли a выше b, нормаль смотрит вверх (0, -1)
                normal = centerA < centerB ? new Vector2(0, -1) : new Vector2(0, 1);
            }

            return (normal, penetration);
        }
        return (Vector2.Zero, 0);
        
    }

    public static void SlowCollision(List<Body> slowList, List<Body> staticList)
    {
        //slow-slow
        for (int b = 0; b < slowList.Count; b++)
        { 
            var bodyA = slowList[b];
            
            for (int d = b + 1; d < slowList.Count; d++)
            {
                var bodyB = slowList[d];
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
        }

        //slow-static
        for (int b = 0; b < slowList.Count; b++)
        {
            var bodyA = slowList[b];
            
            for (int w = 0; w < staticList.Count; w++)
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
    }

    public static void FastCollision(List<Body> fastList, List<Body> slowList, List<Body> staticList)
    {
        //fast-fast
        for (int b = 0; b < fastList.Count; b++)
        {
            var bodyA = fastList[b];

            for (int d = b + 1; d < fastList.Count; d++)
            {
                var bodyB = fastList[d];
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
        }

        //fast-slow
        for (int b = 0; b < fastList.Count; b++)
        {
            var bodyA = fastList[b];

            for (int d = 0; d < slowList.Count; d++)
            {
                var bodyB = slowList[d];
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
        }
        //тут сделать зависимость от шагов и времени


        //fast-static
        for (int b = 0; b < fastList.Count; b++)
        {
            var bodyA = fastList[b];
            
            for (int w = 0; w < staticList.Count; w++)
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
    }

}