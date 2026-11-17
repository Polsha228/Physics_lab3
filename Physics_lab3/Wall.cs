using System.Numerics;

namespace Physics_lab3;

public struct Wall
{
    public Vector2 position;
    public int height;
    public int width;
    
    public Wall(Vector2 position, int height, int width)
    {
        this.position = position;
        this.height = height;
        this.width = width;
    }
}
