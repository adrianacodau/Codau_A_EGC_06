// Varianta A: Ceas analogic procedural + bonus cifre romane

using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class ClockScene : Scene
{
    private const string ChangeTheme = "ceas: schimbare tema";

    private Material _clock = null!;

    private Tween _themeTween = null!;
    private Tween _secondTween = null!;

    private bool _night = false;

    // Ora initiala: 10:10:00
    private double _elapsed = 0.0;
    private const double StartTime = 10 * 3600 + 10 * 60;

    private int _lastSecond = 0;

    public override string Name => "ceas";

    public override IEnumerable<string> ActionNames =>
        new[] { ChangeTheme };

    public override string Status =>
        $"{CurrentTime:hh\\:mm\\:ss} | tema: " +
        (_night ? "noapte" : "zi");

    private TimeSpan CurrentTime =>
        TimeSpan.FromSeconds(StartTime + _elapsed);

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0, 2, 7);
        CameraTarget = new Vector3(0, 2, 0);

        input.Bind(ChangeTheme, Keys.Space);

        // Un singur dreptunghi pentru intregul ceas
        Mesh quad = AddMesh(Shapes.Quad(4.5f, 4.5f));

        // Materialul procedural
        _clock = AddMaterial(
            "ceas",
            "procedural.vert",
            "clock.frag"
        )
        .Param("uRimWidth", 0.02f, 0.09f, 0.055f)
        .Param("uTickWidth", 0.002f, 0.012f, 0.004f);

        _clock.Transparent = true;

        // Unghiurile initiale ale acelor, in radiani
        _clock.Uniforms.Set("uHourAngle",
            MathHelper.DegreesToRadians(305.0f));

        _clock.Uniforms.Set("uMinuteAngle",
            MathHelper.DegreesToRadians(60.0f));

        _clock.Uniforms.Set("uSecondAngle", 0.0f);

        // Tema initiala: zi
        _clock.Uniforms.Set("uTheme", 0.0f);

        // Culorile ceasului
        _clock.Uniforms.Set("uFaceDay",
            new Vector3(0.96f, 0.93f, 0.85f));

        _clock.Uniforms.Set("uFaceNight",
            new Vector3(0.07f, 0.12f, 0.21f));

        _clock.Uniforms.Set("uRimColor",
            new Vector3(0.76f, 0.58f, 0.29f));

        _clock.Uniforms.Set("uAccentColor",
            new Vector3(0.85f, 0.08f, 0.10f));

        // Tween pentru schimbarea temei
        _themeTween = new Tween(
            Vector3.Zero,
            Vector3.Zero,
            0.8f,
            Easing.EaseInOut
        );

        // Tween pentru miscarea secundarului
        _secondTween = new Tween(
            Vector3.Zero,
            Vector3.Zero,
            0.18f,
            Easing.EaseOut
        );

        SceneObject clock = AddObject(
            "ceas analogic", quad, _clock);

        clock.Transform.Position = new Vector3(0, 2, 0);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);

        // Timpul de joc
        _elapsed += dt;

        double total = StartTime + _elapsed;

        // Orarul si minutarul se deplaseaza continuu
        float hourAngle = (float)(
            total / 43200.0 * 2.0 * Math.PI
        );

        float minuteAngle = (float)(
            total / 3600.0 * 2.0 * Math.PI
        );

        // Secundarul sare o data pe secunda
        int currentSecond = (int)Math.Floor(_elapsed);

        if (currentSecond != _lastSecond)
        {
            _lastSecond = currentSecond;

            float targetAngle =
                currentSecond * MathHelper.TwoPi / 60.0f;

            _secondTween.GoTo(
                new Vector3(targetAngle, 0, 0),
                0.18f
            );
        }

        _secondTween.Update(dt);

        // Space: schimbare tema zi/noapte
        if (input.WasPressed(ChangeTheme))
        {
            _night = !_night;

            float target = _night ? 1.0f : 0.0f;

            _themeTween.GoTo(
                new Vector3(target, 0, 0),
                0.8f
            );

            ConsolePanel.PrintMessage(
                $"Tema ceasului: {(_night ? "noapte" : "zi")}"
            );
        }

        _themeTween.Update(dt);

        // Trimitem uniformele la fiecare cadru
        _clock.Uniforms.Set("uHourAngle", hourAngle);
        _clock.Uniforms.Set("uMinuteAngle", minuteAngle);

        _clock.Uniforms.Set(
            "uSecondAngle", _secondTween.Value.X);

        _clock.Uniforms.Set(
            "uTheme", _themeTween.Value.X);
    }

    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe())
            yield return line;

        yield return $"Ora: {CurrentTime:hh\\:mm\\:ss}";
        yield return $"Tema: {(_night ? "noapte" : "zi")}";
        yield return "Cadran: cifre romane";
    }
}