// Varianta A: o scena de noapte

using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class NightScene : Scene
{
    private Material _night = null!;
    private Material _windows = null!;

    private const string ToggleLamps =
        "aprindere / stingere felinare";

    private bool _lampsOn = true;
    private float _flickerTime;

    private readonly SceneObject[] _bulbs = new SceneObject[4];
    private readonly Tween[] _lampTweens = new Tween[4];

    private readonly float[] _lampDelays = new float[4];
    private readonly bool[] _lampPending = new bool[4];

    private readonly Vector3[] _lampPositions =
    {
        new(-3.5f, 2.5f, 2.5f),
        new(3.5f, 2.5f, 2.5f),
        new(-3.5f, 2.5f, -2.5f),
        new(3.5f, 2.5f, -2.5f)
    };

    public override string Name => "Piateta de noapte";

    public override string Status =>
        $"Felinare: {(_lampsOn ? "aprinse" : "stinse")}";

    public override IEnumerable<string> ActionNames =>
        new[] { ToggleLamps };

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0, 7, 13);
        CameraTarget = new Vector3(0, 1, 0);

        input.Bind(ToggleLamps, Keys.J);

        // Materialul principal al scenei
        _night = AddMaterial("noapte", "night.vert", "night.frag")
            .Param("uMoonStrength", 0.0f, 1.0f, 0.25f)
            .Param("uSpotPower", 0.0f, 3.0f, 1.0f)
            .Param("uSpotAngle", 10.0f, 45.0f, 22.0f)
            .Param("uKs", 0.0f, 1.0f, 0.4f)
            .Param("uShininess", 1.0f, 128.0f, 32.0f);

        _night.Uniforms.Set("uAmbient",
            new Vector3(0.10f, 0.10f, 0.15f));

        _night.Uniforms.Set("uMoonDir",
            new Vector3(-1, -2, -1));

        _night.Uniforms.Set("uMoonColor",
            new Vector3(0.45f, 0.60f, 1.0f));

        _night.Uniforms.Set("uLampColor",
            new Vector3(1.0f, 0.78f, 0.35f));

        // Obiectele obisnuite nu emit lumina
        _night.Uniforms.Set("uEmission", Vector3.Zero);

        // BONUS: materialul ferestrelor iluminate
        _windows = AddMaterial(
            "ferestre", "night.vert", "night.frag");

        _windows.Uniforms.Set("uEmission",
            new Vector3(0.85f, 0.55f, 0.15f));

        // Formele geometrice
        Mesh cube = AddMesh(Shapes.Cube());
        Mesh sphere = AddMesh(Shapes.Sphere(0.5f, 32, 16));
        Mesh floor = AddMesh(Shapes.Quad(18.0f, 16.0f));
        Mesh torus = AddMesh(Shapes.Torus(0.55f, 0.15f, 48, 24));

        // Podeaua
        SceneObject ground = AddObject("Podea", floor, _night);

        ground.Transform.Rotation = new Vector3(-90, 0, 0);
        ground.Tint = new Color4(0.45f, 0.45f, 0.48f, 1);
        ground.ShowNormals = false;

        // Cladirile si ferestrele lor
        CreateHouse("Casa 1", cube,
            new Vector3(-5, 1.5f, -4.5f),
            new Vector3(2, 3, 2),
            new Color4(0.65f, 0.45f, 0.30f, 1), 2);

        CreateHouse("Casa 2", cube,
            new Vector3(-1.7f, 2, -4.5f),
            new Vector3(2.5f, 4, 2),
            new Color4(0.75f, 0.55f, 0.40f, 1), 3);

        CreateHouse("Casa 3", cube,
            new Vector3(1.7f, 1.4f, -4.5f),
            new Vector3(2.5f, 2.8f, 2),
            new Color4(0.65f, 0.65f, 0.70f, 1), 2);

        CreateHouse("Casa 4", cube,
            new Vector3(5, 1.7f, -4.5f),
            new Vector3(2, 3.4f, 2),
            new Color4(0.55f, 0.45f, 0.35f, 1), 2);

        // Felinarele
        for (int i = 0; i < _lampPositions.Length; i++)
        {
            Vector3 p = _lampPositions[i];

            CreateObject($"Stalp {i + 1}", cube,
                new Vector3(p.X, 1.2f, p.Z),
                new Vector3(0.09f, 2.4f, 0.09f),
                new Color4(0.15f, 0.15f, 0.18f, 1));

            // Bec desenat fara iluminare
            SceneObject bulb = AddObject($"Bec {i + 1}", sphere);

            bulb.Transform.Position = p;
            bulb.Transform.Scale = new Vector3(0.35f);
            bulb.Tint = new Color4(1, 0.85f, 0.4f, 1);
            bulb.ShowNormals = false;

            _bulbs[i] = bulb;

            // Tween pentru intensitatea fiecarui felinar
            _lampTweens[i] = Tween.Float(
                1.0f, 1.0f, 0.8f,
                t => t * t * (3.0f - 2.0f * t));

            _night.Uniforms.Set($"uLampPos[{i}]", p);
            _night.Uniforms.Set($"uLampPower[{i}]", 1.0f);
        }

        // Copacii
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -5.5f : 5.5f;

            CreateObject($"Trunchi {i}", cube,
                new Vector3(x, 0.6f, 1),
                new Vector3(0.25f, 1.2f, 0.25f),
                new Color4(0.35f, 0.20f, 0.10f, 1));

            // Scalare neuniforma
            CreateObject($"Coroana {i}", sphere,
                new Vector3(x, 1.7f, 1),
                new Vector3(1.5f, 2.0f, 1.3f),
                new Color4(0.12f, 0.45f, 0.20f, 1));
        }

        // Piedestalul sculpturii
        CreateObject("Piedestal", cube,
            new Vector3(0, 0.4f, 0),
            new Vector3(1.3f, 0.8f, 1.3f),
            new Color4(0.65f, 0.65f, 0.68f, 1));

        // Sculptura aurie
        SceneObject sculpture = CreateObject("Sculptura", torus,
            new Vector3(0, 1.6f, 0),
            new Vector3(1.2f),
            new Color4(1, 0.65f, 0.15f, 1));

        sculpture.Spin = new Vector3(0, 20, 0);

        UpdateSpot();
        CopyWindowUniforms();
    }

    // Functie ajutatoare pentru construirea obiectelor
    private SceneObject CreateObject(
        string name, Mesh mesh, Vector3 position,
        Vector3 scale, Color4 color)
    {
        SceneObject obj = AddObject(name, mesh, _night);

        obj.Transform.Position = position;
        obj.Transform.Scale = scale;
        obj.Tint = color;

        return obj;
    }

    // BONUS: construirea unei case cu ferestre
    private void CreateHouse(
        string name, Mesh cube, Vector3 position,
        Vector3 scale, Color4 color, int floors)
    {
        CreateObject(name, cube, position, scale, color);

        float bottom = position.Y - scale.Y / 2.0f;
        float front = position.Z + scale.Z / 2.0f;
        float floorHeight = scale.Y / floors;

        for (int row = 0; row < floors; row++)
        {
            for (int col = 0; col < 2; col++)
            {
                float x = position.X +
                    (col == 0 ? -0.25f : 0.25f) * scale.X;

                float y = bottom +
                    (row + 0.5f) * floorHeight;

                // Rama ferestrei
                CreateObject($"{name} Rama {row}-{col}", cube,
                    new Vector3(x, y, front + 0.035f),
                    new Vector3(0.65f, 0.78f, 0.08f),
                    new Color4(0.12f, 0.10f, 0.08f, 1));

                // Geamul foloseste materialul cu emisie
                SceneObject window = AddObject(
                    $"{name} Fereastra {row}-{col}",
                    cube, _windows);

                window.Transform.Position =
                    new Vector3(x, y, front + 0.085f);

                window.Transform.Scale =
                    new Vector3(0.50f, 0.63f, 0.04f);

                window.Tint =
                    new Color4(1.0f, 0.78f, 0.35f, 1);

                // Separator vertical al ferestrei
                CreateObject($"{name} Separator {row}-{col}", cube,
                    new Vector3(x, y, front + 0.115f),
                    new Vector3(0.045f, 0.63f, 0.025f),
                    new Color4(0.12f, 0.10f, 0.08f, 1));
            }
        }
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        // Tasta J porneste sau opreste felinarele
        if (input.WasPressed(ToggleLamps))
        {
            _lampsOn = !_lampsOn;

            for (int i = 0; i < _lampTweens.Length; i++)
            {
                _lampDelays[i] = i * 0.35f;
                _lampPending[i] = true;
            }

            ConsolePanel.PrintMessage(
                _lampsOn ? "Felinare: aprindere"
                         : "Felinare: stingere");
        }

        // Timpul de joc controleaza palpairea
        _flickerTime += dt;

        for (int i = 0; i < _lampTweens.Length; i++)
        {
            float tweenDt = dt;

            // Felinarele pornesc pe rand
            if (_lampPending[i])
            {
                float wait = MathF.Min(
                    _lampDelays[i], dt);

                _lampDelays[i] -= wait;
                tweenDt -= wait;

                if (_lampDelays[i] <= 0.0f)
                {
                    _lampTweens[i].GoTo(
                        _lampsOn ? 1.0f : 0.0f, 0.8f);

                    _lampPending[i] = false;
                }
            }

            _lampTweens[i].Update(
                _lampPending[i] ? dt : tweenDt);

            // BONUS: fiecare felinar palpaie in alt ritm
            float flicker = 0.95f + 0.05f *
                MathF.Sin(
                    _flickerTime * (3.0f + i) + i * 1.7f);

            float power = _lampTweens[i].Scalar * flicker;

            _night.Uniforms.Set($"uLampPower[{i}]", power);

            // Luminozitatea becului urmareste intensitatea
            _bulbs[i].Tint = new Color4(
                power,
                0.85f * power,
                0.4f * power,
                1.0f);
        }

        UpdateSpot();
        CopyWindowUniforms();
    }

    // Lanterna urmareste camera
    private void UpdateSpot()
    {
        _night.Uniforms.Set("uSpotPos", Camera.Position);

        _night.Uniforms.Set("uSpotDir",
            Vector3.Normalize(Camera.Target - Camera.Position));
    }

    // Ferestrele primesc aceleasi lumini ca restul scenei,
    // dar pastreaza propria uniforma de emisie
    private void CopyWindowUniforms()
    {
        foreach (string name in new[]
        {
            "uMoonStrength",
            "uSpotPower",
            "uSpotAngle",
            "uKs",
            "uShininess"
        })
        {
            _windows.Uniforms.Set(
                name, _night.Uniforms.Get<float>(name));
        }

        foreach (string name in new[]
        {
            "uAmbient",
            "uMoonDir",
            "uMoonColor",
            "uLampColor",
            "uSpotPos",
            "uSpotDir"
        })
        {
            _windows.Uniforms.Set(
                name, _night.Uniforms.Get<Vector3>(name));
        }

        for (int i = 0; i < _lampPositions.Length; i++)
        {
            _windows.Uniforms.Set(
                $"uLampPos[{i}]", _lampPositions[i]);

            _windows.Uniforms.Set(
                $"uLampPower[{i}]",
                _night.Uniforms.Get<float>($"uLampPower[{i}]"));
        }
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
        // Luminile proprii sunt trimise prin materiale
    }

    public override IEnumerable<string> Describe()
    {
        yield return $"Obiecte: {Objects.Count}";
        yield return $"Materiale: {Materials.Count}";
        yield return "Luna: lumina directionala";
        yield return "Felinare: 4 lumini punctiforme";
        yield return "Lanterna: lumina spot";
        yield return Status;
        yield return "Bonus: palpaire individuala";
        yield return "Bonus: 18 ferestre iluminate";

        for (int i = 0; i < _lampPositions.Length; i++)
        {
            float power = _night.Uniforms.Get<float>(
                $"uLampPower[{i}]");

            yield return $"Felinar {i + 1}: {power:F2}";
        }
    }
}