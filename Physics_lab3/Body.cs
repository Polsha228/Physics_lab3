using System.Numerics;

namespace Physics_lab3;

public class Body
{
    public Vector2 position;
    public Vector2 velocity;
    public int height;
    public int width;
    //float restitution = 0.5f; //упругость
    public Raylib_cs.Color color;

    public Body(Vector2 position, Vector2 velocity, int height, int width, Raylib_cs.Color color)
    {
        this.position = position;
        this.velocity = velocity;
        this.height = height;
        this.width = width;
        this.color = color;
    }
}