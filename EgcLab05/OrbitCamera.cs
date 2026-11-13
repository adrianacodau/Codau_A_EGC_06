
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public class OrbitCamera : Camera
{
    // Tinta, distanta si unghiurile camerei
    public Vector3 Target = Vector3.Zero;
    public float Distance = 8.0f;
    public float Azimuth = 45.0f;
    public float Elevation = 25.0f;

    public float MouseSensitivity = 0.2f;
    public float RotationSpeed = 60.0f;
    public float MoveSpeed = 3.0f;

    public override string Name => "Camera orbita";

    // Pozitia camerei pe sfera din jurul tintei
    public override Vector3 Position
    {
        get
        {
            float az = MathHelper.DegreesToRadians(Azimuth);
            float el = MathHelper.DegreesToRadians(Elevation);

            return Target + Distance * new Vector3(
                MathF.Cos(el) * MathF.Cos(az),
                MathF.Sin(el),
                MathF.Cos(el) * MathF.Sin(az)
            );
        }
    }

    // Camera priveste permanent spre tinta
    public override Vector3 Front =>
        Vector3.Normalize(Target - Position);

    public override Matrix4 ViewMatrix =>
        Matrix4.LookAt(Position, Target, Vector3.UnitY);

    public override void Update(
        KeyboardState keyboard,
        MouseState mouse,
        Vector2 mouseDelta,
        float dt)
    {
        // Rotire cu mouse-ul, tinand apasat clic stanga
        if (mouse.IsButtonDown(MouseButton.Left))
        {
            Azimuth += mouseDelta.X * MouseSensitivity;
            Elevation -= mouseDelta.Y * MouseSensitivity;
        }

        // Rotire cu sagetile
        if (keyboard.IsKeyDown(Keys.Left))
            Azimuth -= RotationSpeed * dt;

        if (keyboard.IsKeyDown(Keys.Right))
            Azimuth += RotationSpeed * dt;

        if (keyboard.IsKeyDown(Keys.Up))
            Elevation += RotationSpeed * dt;

        if (keyboard.IsKeyDown(Keys.Down))
            Elevation -= RotationSpeed * dt;

        // Limitarea elevatiei
        Elevation = Math.Clamp(Elevation, -89.0f, 89.0f);

        // Rotita modifica distanta, nu FOV-ul
        Distance -= mouse.ScrollDelta.Y * 0.5f;
        Distance = Math.Clamp(Distance, 2.0f, 30.0f);


        // Deplasarea tintei in plan orizontal cu W, A, S, D
        Vector3 forward = new Vector3(Front.X, 0, Front.Z);
        forward = Vector3.Normalize(forward);

        Vector3 right = Vector3.Normalize(
            Vector3.Cross(forward, Vector3.UnitY));

        Vector3 move = Vector3.Zero;

        if (keyboard.IsKeyDown(Keys.W))
            move += forward;

        if (keyboard.IsKeyDown(Keys.S))
            move -= forward;

        if (keyboard.IsKeyDown(Keys.A))
            move -= right;

        if (keyboard.IsKeyDown(Keys.D))
            move += right;

        // Deplasare cu viteza constanta
        if (move.LengthSquared > 0)
        {
            move = Vector3.Normalize(move);
            Target += move * MoveSpeed * dt;
        }

    }

    public override void Reset()
    {
        Target = Vector3.Zero;
        Distance = 8.0f;
        Azimuth = 45.0f;
        Elevation = 25.0f;
        FieldOfView = 60.0f;
    }
    public void SetFromFps(FpsCamera fps)
    {
        // Tinta este la 5 unitati in fata camerei FPS
        Distance = 5.0f;
        Target = fps.Position + fps.Front * Distance;

        // Directia de la tinta spre camera
        Vector3 direction = -fps.Front;

        // Calculam elevatia si azimutul
        Elevation = MathHelper.RadiansToDegrees(
            MathF.Asin(Math.Clamp(direction.Y, -1.0f, 1.0f)));

        Azimuth = MathHelper.RadiansToDegrees(
            MathF.Atan2(direction.Z, direction.X));

        // Limitam elevatia
        Elevation = Math.Clamp(Elevation, -89.0f, 89.0f);

        // Pastram acelasi FOV
        FieldOfView = fps.FieldOfView;
    }
    public override IEnumerable<string> Describe()
    {
        yield return $"Tinta       : {Target}";
        yield return $"Distanta    : {Distance:F2}";
        yield return $"Azimut      : {Azimuth:F1}°";
        yield return $"Elevatie    : {Elevation:F1}°";
        yield return $"Pozitie     : {Position}";
    }
}
