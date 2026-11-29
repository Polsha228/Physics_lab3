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
    public static List<Body> allBodies = new ();
    
    public static int addSlow = 0;
    public static int addFast = 10;
    public static int wallsCount = 4;

    public static void CreateBodies(List<Body> allBodies, List<Body> slow, List<Body> fast, List<Body> walls)
    {
        var r = new Random(0);
        for (int i = 0; i < addSlow; i++)
        {
            Body body = new Body(new Vector2(50, r.Next(60, 740)), new Vector2(r.Next(250, 800), 0), 20, 20, Color.Green);
            slow.Add(body);
        }
        
        for (int i = 0; i < addFast; i++)
        {
            Body body = new Body(new Vector2(50, r.Next(60, 740)), new Vector2(r.Next(2500, 3500), 0), 20, 20, Color.White);
            fast.Add(body);
        }

        for (int i = 0; i < wallsCount / 2; i++)
        {
            Body wall = new Body(new Vector2(0, Renderer.height - 40) * i , Vector2.Zero, 10, 800, Color.Red);
            Body wall2 = new Body(new Vector2(Renderer.width - 40, 0) * i, Vector2.Zero, 800, 10, Color.White);
            walls.Add(wall);
            walls.Add(wall2);
        }
        allBodies.AddRange(slow);
        allBodies.AddRange(fast);
    }

    public static (Vector2, float) Collision(Body a, Body b)
    {
        Vector2 normal;
        float depth;
        
        //eсли overlap > 0, то они пересекаются
        float overlapX = Math.Min(a.position.X + a.width, b.position.X + b.width) - Math.Max(a.position.X, b.position.X);
        float overlapY = Math.Min(a.position.Y +  a.height, b.position.Y + b.height) - Math.Max(a.position.Y, b.position.Y);
        if (overlapX > 0 && overlapY > 0)
        {
            if (overlapX < overlapY)
            {
                depth = overlapX;
                float centerA = a.position.X + a.width / 2f;
                float centerB = b.position.X + b.width / 2f;

                //eсли a левее b, нормаль смотрит влево (-1, 0)
                normal = centerA < centerB ? new Vector2(-1, 0) : new Vector2(1, 0);
            }
            else
            {
                depth = overlapY;
                float centerA = a.position.Y + a.height / 2f;
                float centerB = b.position.Y + b.height / 2f;

                //eсли a выше b, нормаль смотрит вверх (0, -1)
                normal = centerA < centerB ? new Vector2(0, -1) : new Vector2(0, 1);
            }

            return (normal, depth);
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
                var (normal, dep) = Renderer.Collision(bodyA, bodyB);

                if (normal == Vector2.Zero) continue;

                bodyA.position += normal * (dep / 2f);
                bodyB.position -= normal * (dep / 2f);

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
                var wall = staticList[w];

                var (normal, dep) = Renderer.Collision(bodyA, wall);

                if (normal == Vector2.Zero) continue;

                bodyA.position += normal * dep;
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
                var (normal, dep) = Renderer.Collision(bodyA, bodyB);

                if (normal == Vector2.Zero) continue;

                bodyA.position += normal * (dep / 2f);
                bodyB.position -= normal * (dep / 2f);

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
                var (normal, dep) = Renderer.Collision(bodyA, bodyB);

                if (normal == Vector2.Zero) continue;

                bodyA.position += normal * (dep / 2f);
                bodyB.position -= normal * (dep / 2f);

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
                var wall = staticList[w];

                var (normal, dep) = Renderer.Collision(bodyA, wall);

                if (normal == Vector2.Zero)continue;

                bodyA.position += normal * dep;
                float velocityDotNormal = Vector2.Dot(bodyA.velocity, normal);

                if (velocityDotNormal < 0)
                {
                    float j = -(1f + 0.5f) * velocityDotNormal;
                    bodyA.velocity += normal * j;
                }
                
            }
            
        }
    }

    public static void RemoveEscapedBodies(List<Body> all, List<Body> slow, List<Body> fast, List<Body> staticList)
    {
        Body top = staticList[0];
        Body left = staticList[1];
        Body bottom = staticList[2];
        Body right = staticList[3];

        for (int i = all.Count - 1; i >= 0; i--)
        {
            Body body = all[i];

            bool escaped = body.position.X + body.width <= left.position.X || body.position.X >= right.position.X + right.width ||
                           body.position.Y + body.height <= top.position.Y || body.position.Y >= bottom.position.Y + bottom.height;

            if (escaped)
            {
                all.RemoveAt(i);
                slow.Remove(body);
                fast.Remove(body);
            }
        }
    }
    
    public static bool SweepAabb(Body body, Body wall, float maxTime, out float hitTime, out Vector2 hitNormal)
    {
        hitTime = 0f;
        hitNormal = Vector2.Zero;

        if (maxTime <= 0f) return false;

        // Расширяю стену на ширину и высоту тела
        Vector2 min = wall.position - new Vector2(body.width, body.height);
        Vector2 max = wall.position + new Vector2(wall.width, wall.height);

        Vector2 p = body.position;
        //предполагаемое смещение за проверяемое время
        Vector2 movement = body.velocity * maxTime;

        float xEntry = float.NegativeInfinity;
        float xExit = float.PositiveInfinity;

        if (movement.X == 0f)
        {
            if (p.X < min.X || p.X > max.X) return false;
        }
        else
        {
            //момент пересечения границ
            float t1 = (min.X - p.X) / movement.X;
            float t2 = (max.X - p.X) / movement.X;
            //раннее пересечеие - вход, позднее - выход
            xEntry = MathF.Min(t1, t2);
            xExit = MathF.Max(t1, t2);
        }

        float yEntry = float.NegativeInfinity;
        float yExit = float.PositiveInfinity;

        if (movement.Y == 0f)
        {
            if (p.Y < min.Y || p.Y > max.Y) return false;
        }
        else
        {
            float t1 = (min.Y - p.Y) / movement.Y;
            float t2 = (max.Y - p.Y) / movement.Y;
            yEntry = MathF.Min(t1, t2);
            yExit = MathF.Max(t1, t2);
        }

        float entry = MathF.Max(xEntry, yEntry);
        float exit = MathF.Min(xExit, yExit);

        if (entry < 0f || entry > 1f || entry > exit) return false;

        hitTime = entry * maxTime; // через сколько времени произойдет столкновение
        
        if (xEntry > yEntry)
        {
            // поиск нормали
            if (movement.X > 0f) hitNormal = new Vector2(-1f, 0f); // тело летело вправо
            else hitNormal = new Vector2(1f, 0f);  // тело летело влево
        }
        else
        {
            if (movement.Y > 0f)
                hitNormal = new Vector2(0f, -1f); // тело летело вниз
            else
                hitNormal = new Vector2(0f, 1f);  // тело летело вверх
        }

        return true;
    }
    
    public static void MoveFastCCD(Body body, List<Body> walls, float dt, int gravity)
    {
        body.velocity.Y += gravity * dt;
        float remaining = dt;

        for (int repeat = 0; repeat < 4 && remaining > 0.000001f; repeat++)
        {
            float firstTime = remaining;
            Vector2 normal = Vector2.Zero;
            bool found = false;

            foreach (Body wall in walls)
            {
                //если произойдет столкновение, запоминаю его
                if (SweepAabb(body, wall, remaining, out float time, out Vector2 hitNormal) && time <= firstTime)
                {
                    firstTime = time;
                    normal = hitNormal;
                    found = true;
                }
            }

            body.position += body.velocity * firstTime;
            remaining -= firstTime;

            if (!found) break; // прошли все оставшееся время без удара

            float speedTowardsWall = Vector2.Dot(body.velocity, normal);

            if (speedTowardsWall < 0f)
            {
                body.velocity -= 1.5f * speedTowardsWall * normal;
            }

            body.position += normal * 0.001f;
        }
    }
    
    
}
