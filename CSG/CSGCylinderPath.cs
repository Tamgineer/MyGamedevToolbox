/* Note: Set up a normal CSGPolygon3D path and attach the script with it.
*/
using Godot;
using System;
using System.Diagnostics;

[Tool]
public partial class CSGCylinderPath : CsgPolygon3D
{

    [ExportToolButton("Click me!")]
    public Callable ClickMeButton => Callable.From(SetShape);
    [Export] int Points = 6;
    [Export] float Radius = 1.0f;

    public void SetShape()
    {
        if (Points <= 2 || Radius < 0.1)
        {
            Debug.Print("Points is less than 2 or radius is less than 0.1");
            return;
        }
        Vector2[] p = new Vector2[Points];
        float r = (Mathf.Pi * 2) / Points;
        for (int i = 0; i < Points; i++)
        {
            p[i] = Vector2.Up.Rotated(i * r) * Radius;
        }

        Polygon = p;
    }
}
