namespace Physics_lab3;

public class Worlds
{
    public static void SimulateDiscrete(List<Body> all,
        List<Body> slow,
        List<Body> fast,
        List<Body> walls,
        float dt,
        int gravity)
    {
        for (int i = 0; i < all.Count; i++)
        {
            all[i].velocity.Y += gravity * dt;
            all[i].position += all[i].velocity * dt;
        }
                
        Renderer.SlowCollision(slow, walls);
        Renderer.FastCollision(fast, slow, walls);
    }

    public static void SimulateMulti(List<Body> slow,
        List<Body> fast,
        List<Body> walls,
        float dt,
        int gravity)
    {
        float fastDt = dt / 4f;
        for (int i = 0; i < slow.Count; i++)
        {
            slow[i].velocity.Y += gravity * dt;
            slow[i].position += slow[i].velocity * dt;
        }

        Renderer.SlowCollision(slow, walls);

        for (int s = 0; s < 4; s++)
        {
            for (int i = 0; i < fast.Count; i++)
            {
                fast[i].velocity.Y += gravity * fastDt;
                fast[i].position += fast[i].velocity * fastDt;
            }
            Renderer.FastCollision(fast, slow, walls);
            
        }
    }
    
    public static void SimulateCCD(List<Body> slow, List<Body> fast, List<Body> walls, float dt, int gravity)
    {
        foreach (Body body in slow)
        {
            body.velocity.Y += gravity * dt;
            body.position += body.velocity * dt;
        }
        Renderer.SlowCollision(slow, walls);

        foreach (Body body in fast)
        {
            Renderer.MoveFastCCD(body, walls, dt, gravity);
        }
       
        Renderer.FastCollision(fast, slow, walls);
        
    }
    
}