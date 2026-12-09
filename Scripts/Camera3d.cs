using Godot;

public partial class Camera3d : Camera3D
{
    [Export] public float MouseSensitivity = 0.002f;
    [Export] public float MoveSpeed = 5.0f;

    private float _rotationX = 0.0f;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion &&
            Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            _rotationX -= mouseMotion.Relative.Y * MouseSensitivity;
            _rotationX = Mathf.Clamp(_rotationX, -Mathf.Pi / 2, Mathf.Pi / 2);

            Rotation = new Vector3(_rotationX, Rotation.Y, Rotation.Z);
        }

        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }

        if (@event is InputEventMouseButton mouseButton &&
            mouseButton.Pressed &&
            Input.MouseMode == Input.MouseModeEnum.Visible)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 direction = Vector3.Zero;

        if (Input.IsKeyPressed(Key.W))
            direction -= GlobalTransform.Basis.Z;

        if (Input.IsKeyPressed(Key.S))
            direction += GlobalTransform.Basis.Z;

        if (Input.IsKeyPressed(Key.A))
            direction -= GlobalTransform.Basis.X;

        if (Input.IsKeyPressed(Key.D))
            direction += GlobalTransform.Basis.X;

        if (Input.IsKeyPressed(Key.Space))
            direction += Vector3.Up;

        if (Input.IsKeyPressed(Key.Ctrl))
            direction += Vector3.Down;

        direction = direction.Normalized();

        GlobalPosition += direction * MoveSpeed * (float)delta;
    }
}