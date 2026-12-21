/* NOTE: For the node setup make sure to do the following
 *
 *  CharacterController
 *  |- CollisionShape3D
 *  |- MeshInstance3D (optional)
 *  |- Node3D <- set this as CamRig
 *      |- Camera3D
 */


using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [Export] float sensitivity = 60;

    public const float Speed = 5.0f;
    public const float JumpVelocity = 4.5f;
    [Export] public bool mouseLock = true;

    [Export] Node3D CamRig;

    public override void _Ready()
    {
        
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;

        // Add the gravity.
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }

        // Handle Jump.
        if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
        }

        // Get the input direction and handle the movement/deceleration.
        // As good practice, you should replace UI actions with custom gameplay actions.
        Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
        Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
        if (direction != Vector3.Zero)
        {
            velocity.X = direction.X * Speed;
            velocity.Z = direction.Z * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
            velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion eventMouseMotion && !mouseLock)
        {
            CamRig.RotateX(-eventMouseMotion.Relative.Y * (MathF.PI / 180) * (float)GetProcessDeltaTime() * sensitivity);
            RotateY(-eventMouseMotion.Relative.X * (MathF.PI / 180) * (float)GetProcessDeltaTime() * sensitivity);

            CamRig.RotationDegrees = new Vector3(Mathf.Clamp(CamRig.RotationDegrees.X, -90, 90), CamRig.RotationDegrees.Y, CamRig.RotationDegrees.Z);
        }

        if (@event is InputEventKey eventKey)
        {
            if (eventKey.Pressed && eventKey.Keycode == Key.Escape)
            {
                mouseLock = true;
                Input.MouseMode = Input.MouseModeEnum.Visible;
            }
        }

        if (@event is InputEventMouseButton eventMouseButton)
        {
            if (eventMouseButton.Pressed && eventMouseButton.ButtonIndex == MouseButton.Left)
            {
                mouseLock = false;
                Input.MouseMode = Input.MouseModeEnum.Captured;
            }
        }
    }
}
