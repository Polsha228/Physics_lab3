using System.Numerics;

namespace Physics_lab3;

public class Body
{
    public Vector2 position;
    public Vector2 velocity;
    public float radius;
    public float mass;
    public Raylib_cs.Color color;

    public Body(Vector2 position, Vector2 velocity, float radius, float mass, Raylib_cs.Color color)
    {
        this.position = position;
        this.velocity = velocity;
        this.radius = radius;
        this.mass = mass;
        this.color = color;
    }
}