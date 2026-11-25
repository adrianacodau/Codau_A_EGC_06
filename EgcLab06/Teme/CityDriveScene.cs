// Scena suplimentara - City Drive

using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class CityDriveScene : Scene
{
    // Comenzile masinii
    private const string Forward = "masina - inainte";
    private const string Backward = "masina - inapoi";
    private const string Left = "masina - stanga";
    private const string Right = "masina - dreapta";

    // Comenzile camerei
    private const string View1 = "vedere initiala";
    private const string View2 = "vedere de sus";
    private const string View3 = "vedere de jos";
    private const string View4 = "vedere din spate";
    private const string Orbit = "rotire camera";

    // Forme geometrice
    private Mesh _cube = null!;
    private Mesh _cylinder = null!;
    private Mesh _sphere = null!;

    // Masina
    private SceneObject _car = null!;
    private readonly List<SceneObject> _wheels = new();

    private float _carAngle = 0.0f;
    private const float CarSpeed = 8.0f;
    private const float TurnSpeed = 85.0f;

    // Camera
    private int _cameraMode = 1;
    private float _cameraYaw = 35.0f;
    private float _cameraPitch = 55.0f;
    private float _cameraDistance = 100.0f;

    // Culori
    private readonly Color4 _emerald =
        new Color4(0.0f, 0.80f, 0.48f, 1.0f);

    private readonly Color4 _asphalt =
        new Color4(0.30f, 0.32f, 0.35f, 1.0f);

    private readonly Color4 _grass =
        new Color4(0.38f, 0.65f, 0.28f, 1.0f);

    private readonly Color4 _white =
        new Color4(1.0f, 1.0f, 1.0f, 1.0f);

    private readonly Color4 _black =
        new Color4(0.06f, 0.06f, 0.07f, 1.0f);

    private readonly Color4 _glass =
        new Color4(0.35f, 0.65f, 0.80f, 1.0f);

    public override string Name => "City Drive";

    public override string Status =>
        $"Camera: {_cameraMode} | T G Y U - Conducere";

    public override IEnumerable<string> ActionNames => new[]
    {
        Forward, Backward, Left, Right,
        View1, View2, View3, View4, Orbit
    };

    public override void Load(Input input)
    {
        // Legarea comenzilor
        input.Bind(Forward, Keys.T);
        input.Bind(Backward, Keys.Y);
        input.Bind(Left, Keys.G);
        input.Bind(Right, Keys.U);

        input.Bind(View1, Keys.D1);
        input.Bind(View2, Keys.D2);
        input.Bind(View3, Keys.D3);
        input.Bind(View4, Keys.D4);

        input.Bind(Orbit, MouseButton.Right);

        // Crearea formelor
        _cube = AddMesh(Shapes.ShadedCube());

        _cylinder = AddMesh(
            Shapes.ShadedCylinder(0.5f, 1.0f, 32));

        _sphere = AddMesh(
            Shapes.ShadedSphere(0.5f, 20, 12));

        // Construirea scenei
        BuildGround();
        BuildRoads();
        BuildCity();
        BuildCar();

        UpdateCamera();
    }

    // Functie ajutatoare pentru crearea cuburilor
    private SceneObject Box(
        string name,
        Vector3 position,
        Vector3 scale,
        Color4 color,
        SceneObject? parent = null)
    {
        SceneObject obj = AddObject(name, _cube, parent);

        obj.Transform.Position = position;
        obj.Transform.Scale = scale;
        obj.Tint = color;

        return obj;
    }

    // Suprafata orasului
    private void BuildGround()
    {
        Box(
            "teren",
            new Vector3(0, -0.3f, 0),
            new Vector3(76, 0.5f, 76),
            _grass
        );
    }

    // Reteaua de drumuri
    private void BuildRoads()
    {
        // Traseul exterior
        HorizontalRoad(-28);
        HorizontalRoad(28);

        VerticalRoad(-28);
        VerticalRoad(28);

        // Strazile interioare
        HorizontalRoad(0);
        VerticalRoad(0);

        // Treceri de pietoni
        foreach (float x in new[] { -28f, 0f, 28f })
        {
            foreach (float z in new[] { -28f, 0f, 28f })
            {
                BuildCrosswalk(x, z + 5, false);
                BuildCrosswalk(x + 5, z, true);
            }
        }
    }

    // Drum orizontal
    private void HorizontalRoad(float z)
    {
        Box(
            "drum orizontal",
            new Vector3(0, -0.05f, z),
            new Vector3(64, 0.1f, 8),
            _asphalt
        );

        // Marcaje discontinue
        for (float x = -24; x <= 24; x += 4)
        {
            if (MathF.Abs(x) < 6 ||
                MathF.Abs(MathF.Abs(x) - 28) < 6)
                continue;

            Box(
                "marcaj",
                new Vector3(x, 0.015f, z),
                new Vector3(2, 0.03f, 0.12f),
                _white
            );
        }
    }

    // Drum vertical
    private void VerticalRoad(float x)
    {
        Box(
            "drum vertical",
            new Vector3(x, -0.04f, 0),
            new Vector3(8, 0.1f, 64),
            _asphalt
        );

        for (float z = -24; z <= 24; z += 4)
        {
            if (MathF.Abs(z) < 6 ||
                MathF.Abs(MathF.Abs(z) - 28) < 6)
                continue;

            Box(
                "marcaj",
                new Vector3(x, 0.025f, z),
                new Vector3(0.12f, 0.03f, 2),
                _white
            );
        }
    }

    // Trecere de pietoni
    private void BuildCrosswalk(
        float x, float z, bool horizontal)
    {
        for (int i = -3; i <= 3; i++)
        {
            Vector3 position;
            Vector3 scale;

            if (horizontal)
            {
                position = new Vector3(
                    x, 0.04f, z + i * 0.85f);

                scale = new Vector3(1.8f, 0.025f, 0.45f);
            }
            else
            {
                position = new Vector3(
                    x + i * 0.85f, 0.04f, z);

                scale = new Vector3(0.45f, 0.025f, 1.8f);
            }

            Box("trecere pietoni", position, scale, _white);
        }
    }

    // Construirea orasului
    private void BuildCity()
    {
        Color4[] colors =
        {
            new Color4(0.85f, 0.76f, 0.62f, 1),
            new Color4(0.70f, 0.78f, 0.85f, 1),
            new Color4(0.85f, 0.65f, 0.55f, 1),
            new Color4(0.80f, 0.80f, 0.78f, 1)
        };

        int index = 0;

        foreach (float x in new[] { -14f, 14f })
        {
            foreach (float z in new[] { -14f, 14f })
            {
                // Trotuar
                Box(
                    "trotuar",
                    new Vector3(x, 0.05f, z),
                    new Vector3(19, 0.2f, 19),
                    new Color4(0.72f, 0.73f, 0.74f, 1)
                );

                // Blocuri de inaltimi diferite
                BuildBuilding(
                    x - 4, z - 3,
                    7 + index,
                    colors[index % colors.Length]
                );

                BuildBuilding(
                    x + 4, z + 3,
                    5 + index,
                    colors[(index + 1) % colors.Length]
                );

                // Copaci
                BuildTree(x - 6, z + 6);
                BuildTree(x + 6, z - 6);
                BuildTree(x, z + 7);

                index++;
            }
        }

        // Copaci in exteriorul traseului
        for (int i = -30; i <= 30; i += 10)
        {
            BuildTree(-35, i);
            BuildTree(35, i);
            BuildTree(i, -35);
            BuildTree(i, 35);
        }
    }

    // Construirea unui bloc
    private void BuildBuilding(
        float x, float z, float height, Color4 color)
    {
        float width = 6.0f;
        float depth = 6.0f;

        Box(
            "bloc",
            new Vector3(x, height / 2 + 0.15f, z),
            new Vector3(width, height, depth),
            color
        );

        // Acoperis
        Box(
            "acoperis",
            new Vector3(x, height + 0.3f, z),
            new Vector3(6.3f, 0.3f, 6.3f),
            new Color4(0.35f, 0.37f, 0.40f, 1)
        );

        // Ferestre pe toate cele patru laturi
        for (float y = 1.3f; y < height - 0.3f; y += 1.6f)
        {
            for (float offset = -2; offset <= 2; offset += 2)
            {
                // Fata
                Box(
                    "fereastra",
                    new Vector3(x + offset, y, z + 3.02f),
                    new Vector3(0.95f, 1.0f, 0.05f),
                    _glass
                );

                // Spate
                Box(
                    "fereastra",
                    new Vector3(x + offset, y, z - 3.02f),
                    new Vector3(0.95f, 1.0f, 0.05f),
                    _glass
                );

                // Stanga
                Box(
                    "fereastra",
                    new Vector3(x - 3.02f, y, z + offset),
                    new Vector3(0.05f, 1.0f, 0.95f),
                    _glass
                );

                // Dreapta
                Box(
                    "fereastra",
                    new Vector3(x + 3.02f, y, z + offset),
                    new Vector3(0.05f, 1.0f, 0.95f),
                    _glass
                );
            }
        }

        // Usa de intrare
        Box(
            "usa bloc",
            new Vector3(x, 0.95f, z + 3.04f),
            new Vector3(1.2f, 1.6f, 0.08f),
            new Color4(0.20f, 0.25f, 0.30f, 1)
        );
    }

    // Construirea unui copac
    private void BuildTree(float x, float z)
    {
        SceneObject trunk = AddObject("trunchi", _cylinder);

        trunk.Transform.Position =
            new Vector3(x, 1.1f, z);

        trunk.Transform.Scale =
            new Vector3(0.45f, 2.2f, 0.45f);

        trunk.Tint =
            new Color4(0.45f, 0.28f, 0.14f, 1);

        SceneObject crown = AddObject("coroana", _sphere);

        crown.Transform.Position =
            new Vector3(x, 2.8f, z);

        crown.Transform.Scale =
            new Vector3(2.6f, 3.2f, 2.6f);

        crown.Tint =
            new Color4(0.18f, 0.60f, 0.22f, 1);
    }

    // Construirea masinii
    private void BuildCar()
    {
        // Pivotul masinii - toate componentele il urmeaza
        _car = AddObject("masina", null);

        _car.Transform.Position =
            new Vector3(-14, 0, 26);

        _carAngle = -90.0f;

        _car.Transform.Rotation =
            new Vector3(0, _carAngle, 0);

        // Caroseria verde smarald
        Box(
            "caroserie",
            new Vector3(0, 0.65f, 0),
            new Vector3(1.8f, 0.65f, 3.6f),
            _emerald,
            _car
        );

        // Capota
        Box(
            "capota",
            new Vector3(0, 0.95f, -1.15f),
            new Vector3(1.75f, 0.25f, 1.15f),
            _emerald,
            _car
        );

        // Cabina
        Box(
            "cabina",
            new Vector3(0, 1.25f, 0.2f),
            new Vector3(1.55f, 0.75f, 1.8f),
            _emerald,
            _car
        );

        // Parbriz
        Box(
            "parbriz",
            new Vector3(0, 1.30f, -0.72f),
            new Vector3(1.35f, 0.50f, 0.06f),
            _glass,
            _car
        );

        // Luneta
        Box(
            "luneta",
            new Vector3(0, 1.30f, 1.12f),
            new Vector3(1.35f, 0.50f, 0.06f),
            _glass,
            _car
        );

        foreach (float side in new[] { -1f, 1f })
        {
            // Geamuri laterale
            foreach (float z in new[] { -0.22f, 0.62f })
            {
                Box(
                    "geam lateral",
                    new Vector3(side * 0.79f, 1.30f, z),
                    new Vector3(0.05f, 0.48f, 0.72f),
                    _glass,
                    _car
                );
            }

            // Faruri
            Box(
                "far",
                new Vector3(side * 0.60f, 0.78f, -1.82f),
                new Vector3(0.48f, 0.22f, 0.07f),
                new Color4(1, 0.98f, 0.75f, 1),
                _car
            );

            // Stopuri
            Box(
                "stop",
                new Vector3(side * 0.60f, 0.78f, 1.82f),
                new Vector3(0.48f, 0.22f, 0.07f),
                new Color4(1, 0.08f, 0.08f, 1),
                _car
            );

            // Oglinzi
            Box(
                "oglinda",
                new Vector3(side * 0.99f, 1.15f, -0.65f),
                new Vector3(0.28f, 0.18f, 0.32f),
                _emerald,
                _car
            );

            // Rotile
            foreach (float z in new[] { -1.15f, 1.15f })
            {
                SceneObject wheelPivot =
                    AddObject("pivot roata", null, _car);

                wheelPivot.Transform.Position =
                    new Vector3(side * 0.95f, 0.40f, z);

                SceneObject wheel =
                    AddObject("roata", _cylinder, wheelPivot);

                wheel.Transform.Scale =
                    new Vector3(0.8f, 0.35f, 0.8f);

                wheel.Transform.Rotation =
                    new Vector3(0, 0, 90);

                wheel.Tint = _black;

                _wheels.Add(wheelPivot);

                // Jante
                SceneObject rim =
                    AddObject("janta", _cylinder, wheelPivot);

                rim.Transform.Position =
                    new Vector3(side * 0.18f, 0, 0);

                rim.Transform.Scale =
                    new Vector3(0.45f, 0.04f, 0.45f);

                rim.Transform.Rotation =
                    new Vector3(0, 0, 90);

                rim.Tint =
                    new Color4(0.75f, 0.77f, 0.80f, 1);
            }
        }
    }

    // Directia in care este orientata masina
    private Vector3 CarDirection()
    {
        float angle =
            MathHelper.DegreesToRadians(_carAngle);

        return new Vector3(
            -MathF.Sin(angle),
            0,
            -MathF.Cos(angle)
        );
    }

    // Conducerea masinii
    private void UpdateCar(float dt, Input input)
    {
        float movement = input.Axis(Backward, Forward);
        float steering = input.Axis(Left, Right);

        // Masina nu se misca si nu vireaza pe loc
        if (movement == 0)
            return;

        // Virajul depinde de sensul deplasarii
        _carAngle -= steering * TurnSpeed * movement * dt;

        _car.Transform.Rotation =
            new Vector3(0, _carAngle, 0);

        Vector3 direction = CarDirection();

        Vector3 position = _car.Transform.Position;

        position += direction * movement * CarSpeed * dt;

        // Limitarea deplasarii la suprafata orasului
        position.X = Math.Clamp(position.X, -36f, 36f);
        position.Z = Math.Clamp(position.Z, -36f, 36f);

        _car.Transform.Position = position;

        // Rotirea rotilor numai in timpul deplasarii
        foreach (SceneObject wheel in _wheels)
        {
            wheel.Transform.Rotation.X -=
                movement * CarSpeed * dt / 0.4f
                * 180.0f / MathF.PI;
        }
    }

    // Selectarea perspectivei
    private void SelectCamera(int mode)
    {
        _cameraMode = mode;

        switch (mode)
        {
            case 1:
                _cameraYaw = 35;
                _cameraPitch = 55;
                _cameraDistance = 100;
                break;

            case 2:
                _cameraYaw = 0;
                _cameraPitch = 90;
                _cameraDistance = 100;
                break;

            case 3:
                _cameraYaw = 35;
                _cameraPitch = 5;
                _cameraDistance = 85;
                break;

            case 4:
                _cameraDistance = 9;
                break;
        }
    }

    // Controlul camerei cu mouse-ul
    private void UpdateCameraInput(Input input)
    {
        if (input.WasPressed(View1))
            SelectCamera(1);

        if (input.WasPressed(View2))
            SelectCamera(2);

        if (input.WasPressed(View3))
            SelectCamera(3);

        if (input.WasPressed(View4))
            SelectCamera(4);

        // Rotirea camerei in jurul orasului
        if (input.IsDown(Orbit))
        {
            if (_cameraMode == 4)
                SelectCamera(1);

            _cameraYaw -= input.MouseDelta.X * 0.25f;

            _cameraPitch += input.MouseDelta.Y * 0.25f;

            _cameraPitch = Math.Clamp(
                _cameraPitch, 2.0f, 89.0f);
        }

        // Zoom
        _cameraDistance -= input.Wheel * 3.0f;

        _cameraDistance = _cameraMode == 4
            ? Math.Clamp(_cameraDistance, 5f, 20f)
            : Math.Clamp(_cameraDistance, 20f, 140f);
    }

    // Calcularea pozitiei camerei
    private void UpdateCamera()
    {
        if (_cameraMode == 4)
        {
            // Camera urmareste masina din spate
            Vector3 direction = CarDirection();
            Vector3 position = _car.Transform.Position;

            CameraPosition =
                position - direction * _cameraDistance
                + new Vector3(0, 4.5f, 0);

            CameraTarget =
                position + direction * 4.0f
                + new Vector3(0, 1.0f, 0);

            return;
        }

        // Vedere perfect verticala
        if (_cameraPitch >= 90.0f)
        {
            CameraPosition =
                new Vector3(0, _cameraDistance, 0);

            CameraTarget = Vector3.Zero;

            return;
        }

        // Camera orbitala 3D
        float yaw =
            MathHelper.DegreesToRadians(_cameraYaw);

        float pitch =
            MathHelper.DegreesToRadians(_cameraPitch);

        CameraTarget = Vector3.Zero;

        CameraPosition = new Vector3(
            _cameraDistance * MathF.Cos(pitch) * MathF.Sin(yaw),
            _cameraDistance * MathF.Sin(pitch),
            _cameraDistance * MathF.Cos(pitch) * MathF.Cos(yaw)
        );
    }

    // Actualizarea scenei
    public override void Update(float dt, Input input)
    {
        // Camera poate fi controlata si in pauza
        UpdateCameraInput(input);

        if (dt > 0)
        {
            base.Update(dt, input);
            UpdateCar(dt, input);
        }

        UpdateCamera();
    }

    // Informatii afisate la apasarea tastei I
    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe())
            yield return line;

        yield return $"Pozitie masina: {_car.Transform.Position}";
        yield return $"Orientare: {_carAngle:F1} grade";
        yield return $"Camera: {_cameraMode}";
        yield return $"Viteza deplasare: {CarSpeed}";
    }
}
