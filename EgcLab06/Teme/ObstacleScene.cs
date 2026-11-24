
// Varianta B - Evita obstacolele

using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class ObstacleScene : Scene
{
    // Constantele drumului
    private const float LaneWidth = 2.0f;
    private const float RoadWidth = 6.0f;
    private const float RoadLength = 56.0f;
    private const float RoadCenterZ = -22.0f;

    // Constantele jucatorului
    private const float PlayerZ = 2.0f;
    private const float GroundY = 0.5f;
    private const float Gravity = 20.0f;
    private const float JumpSpeed = 8.0f;
    private const float LaneChangeDuration = 0.15f;

    // Constantele obstacolelor
    private const float SpawnZ = -45.0f;
    private const float InitialSpeed = 8.0f;
    private const float MaxSpeed = 20.0f;
    private const float InitialSpawnInterval = 1.5f;
    private const float MinSpawnInterval = 0.5f;

    // Constantele marcajelor
    private const float MarkerStartZ = -48.0f;
    private const float MarkerEndZ = 6.0f;
    private const float MarkerSpacing = 3.0f;

    // Jucatorul si umbra
    private SceneObject _player = null!;
    private SceneObject _shadow = null!;

    private int _lane = 0;
    private Tween _laneTween = null!;
    private float _verticalSpeed = 0.0f;
    private float _playerY = GroundY;

    // Obstacole
    private float _worldSpeed = InitialSpeed;
    private float _spawnInterval = InitialSpawnInterval;
    private float _spawnTimer = 0.0f;

    private readonly Random _random = new();
    private readonly List<SceneObject> _obstacles = new();

    private Mesh _obstacleMesh = null!;

    // Marcajele mobile ale drumului
    private readonly List<SceneObject> _markers = new();
    private readonly List<Vector3> _markerInitialPositions = new();

    // Starea jocului
    private bool _gameOver = false;
    private float _survivalTime = 0.0f;
    private float _bestTime = 0.0f;

    // Actiuni
    private const string RestartAction = "restart joc";
    private const string JumpAction = "salt peste obstacole";

    public override string Name => "Evita obstacolele";

    // Informatiile afisate in titlul ferestrei
    public override string Status =>
        _gameOver
            ? $"GAME OVER | Scor: {_survivalTime:F1}s | Record: {_bestTime:F1}s | R - Restart"
            : $"Scor: {_survivalTime:F1}s | Record: {_bestTime:F1}s | Viteza: {_worldSpeed:F1} | Interval: {_spawnInterval:F2}s";

    // Actiunile afisate la apasarea tastei H
    public override IEnumerable<string> ActionNames => new[]
    {
        Actions.Left,
        Actions.Right,
        JumpAction,
        RestartAction
    };

    public override void Load(Input input)
    {
        // Configurarea camerei
        CameraPosition = new Vector3(0.0f, 6.0f, 10.0f);
        CameraTarget = new Vector3(0.0f, 0.0f, -15.0f);

        // Configurarea comenzilor
        input.Bind(Actions.Left, Keys.A, Keys.Left);
        input.Bind(Actions.Right, Keys.D, Keys.Right);
        input.Bind(JumpAction, Keys.Space);
        input.Bind(RestartAction, Keys.R);

        // Formele utilizate
        Mesh cube = AddMesh(Shapes.ShadedCube());
        _obstacleMesh = cube;

        BuildRoad(cube);
        BuildPlayer(cube);
        BuildShadow();
    }

    // Construirea drumului cu trei benzi
    private void BuildRoad(Mesh cube)
    {
        SceneObject road = AddObject("drum", cube);

        road.Transform.Position =
            new Vector3(0.0f, -0.1f, RoadCenterZ);

        road.Transform.Scale =
            new Vector3(RoadWidth, 0.2f, RoadLength);

        road.Tint =
            new Color4(0.22f, 0.24f, 0.28f, 1.0f);

        // Marcajele sunt copiii drumului
        for (float z = MarkerStartZ;
             z < MarkerEndZ;
             z += MarkerSpacing)
        {
            foreach (float x in new[] { -1.0f, 1.0f })
            {
                SceneObject line =
                    AddObject("marcaj", cube, road);

                // Coordonate locale fata de parinte
                line.Transform.Position = new Vector3(
                    x / RoadWidth,
                    0.55f,
                    (z - RoadCenterZ) / RoadLength
                );

                line.Transform.Scale = new Vector3(
                    0.08f / RoadWidth,
                    0.02f / 0.2f,
                    1.5f / RoadLength
                );

                line.Tint =
                    new Color4(1.0f, 0.95f, 0.65f, 1.0f);

                // Retinem marcajele pentru animatie
                _markers.Add(line);

                // Retinem pozitiile initiale pentru restart
                _markerInitialPositions.Add(
                    line.Transform.Position);
            }
        }
    }

    // Construirea jucatorului
    private void BuildPlayer(Mesh cube)
    {
        _player = AddObject("jucator", cube);

        _player.Transform.Position =
            new Vector3(0.0f, GroundY, PlayerZ);

        _player.Transform.Scale =
            new Vector3(1.0f);

        _player.Tint =
            new Color4(0.3f, 0.85f, 1.0f, 1.0f);

        // Animatia deplasarii intre benzi
        _laneTween = new Tween(
            Vector3.Zero,
            Vector3.Zero,
            LaneChangeDuration,
            Easing.EaseOut
        );
    }

    // Construirea umbrei
    private void BuildShadow()
    {
        Mesh disk = AddMesh(
            Shapes.ShadedCylinder(0.5f, 0.02f, 24));

        _shadow = AddObject("umbra jucatorului", disk);

        _shadow.Transform.Position =
            new Vector3(0.0f, 0.02f, PlayerZ);

        _shadow.Transform.Scale =
            new Vector3(1.1f, 1.0f, 1.1f);

        _shadow.Tint =
            new Color4(0.05f, 0.05f, 0.08f, 1.0f);
    }

    // Schimbarea benzii cu Tween si EaseOut
    private void ChangeLane(int direction)
    {
        int newLane =
            Math.Clamp(_lane + direction, -1, 1);

        // Jucatorul nu poate iesi de pe drum
        if (newLane == _lane)
            return;

        _lane = newLane;

        _laneTween.GoTo(
            new Vector3(
                _lane * LaneWidth,
                0.0f,
                0.0f
            ),
            LaneChangeDuration
        );
    }

    // Actualizarea saltului folosind gravitatia
    private void UpdateJump(float dt)
    {
        if (_playerY > GroundY || _verticalSpeed > 0.0f)
        {
            // Aplicam gravitatia
            _verticalSpeed -= Gravity * dt;

            // Actualizam inaltimea
            _playerY += _verticalSpeed * dt;

            // Aterizarea pe sol
            if (_playerY <= GroundY)
            {
                _playerY = GroundY;
                _verticalSpeed = 0.0f;
            }
        }
    }

    // Actualizarea umbrei jucatorului
    private void UpdateShadow()
    {
        // Umbra urmareste jucatorul pe axa X
        _shadow.Transform.Position = new Vector3(
            _player.Transform.Position.X,
            0.02f,
            PlayerZ
        );

        // Umbra se micsoreaza in timpul saltului
        float height = _playerY - GroundY;

        float size =
            1.1f / (1.0f + 0.25f * height);

        _shadow.Transform.Scale =
            new Vector3(size, 1.0f, size);
    }

    // Generarea unui obstacol
    private void SpawnObstacle()
    {
        // Alegem aleatoriu una dintre cele trei benzi
        int lane = _random.Next(-1, 2);

        // Alegem tipul obstacolului
        bool tall = _random.Next(2) == 0;

        float height = tall ? 2.5f : 0.7f;

        SceneObject obstacle = AddObject(
            tall ? "obstacol inalt" : "obstacol jos",
            _obstacleMesh
        );

        obstacle.Transform.Position = new Vector3(
            lane * LaneWidth,
            height / 2.0f,
            SpawnZ
        );

        obstacle.Transform.Scale =
            new Vector3(1.2f, height, 1.0f);

        // Culori diferite pentru cele doua tipuri
        obstacle.Tint = tall
            ? new Color4(0.85f, 0.2f, 0.5f, 1.0f)
            : new Color4(1.0f, 0.65f, 0.15f, 1.0f);

        _obstacles.Add(obstacle);
    }

    // Deplasarea obstacolelor
    private void UpdateObstacles(float dt)
    {
        _spawnTimer += dt;

        // Generam obstacole periodic
        while (_spawnTimer >= _spawnInterval)
        {
            SpawnObstacle();
            _spawnTimer -= _spawnInterval;
        }

        // Deplasam obstacolele spre jucator
        for (int i = _obstacles.Count - 1; i >= 0; i--)
        {
            SceneObject obstacle = _obstacles[i];

            obstacle.Transform.Position += new Vector3(
                0.0f,
                0.0f,
                _worldSpeed * dt
            );

            // Eliminam obstacolele care au trecut
            if (obstacle.Transform.Position.Z > PlayerZ + 5.0f)
            {
                Objects.Remove(obstacle);
                _obstacles.RemoveAt(i);
            }
        }
    }

    // Cresterea progresiva a dificultatii
    private void UpdateDifficulty()
    {
        // Viteza obstacolelor creste
        _worldSpeed = MathF.Min(
            MaxSpeed,
            InitialSpeed + _survivalTime * 0.2f
        );

        // Intervalul de generare scade
        _spawnInterval = MathF.Max(
            MinSpawnInterval,
            InitialSpawnInterval - _survivalTime * 0.02f
        );
    }

    // BONUS - Animatia marcajelor drumului
    private void UpdateMarkers(float dt)
    {
        // Transformam deplasarea in coordonate locale
        float localMovement =
            _worldSpeed * dt / RoadLength;

        float localEnd =
            (MarkerEndZ - RoadCenterZ) / RoadLength;

        float localDistance =
            (MarkerEndZ - MarkerStartZ) / RoadLength;

        foreach (SceneObject marker in _markers)
        {
            Vector3 position = marker.Transform.Position;

            // Marcajele se deplaseaza spre jucator
            position.Z += localMovement;

            // Marcajele reapar la capatul opus al drumului
            while (position.Z >= localEnd)
            {
                position.Z -= localDistance;
            }

            marker.Transform.Position = position;
        }
    }

    // Detectarea coliziunilor AABB
    private bool CheckCollision(SceneObject a, SceneObject b)
    {
        Vector3 posA = a.WorldPosition;
        Vector3 posB = b.WorldPosition;

        Vector3 halfA = a.Transform.Scale / 2.0f;
        Vector3 halfB = b.Transform.Scale / 2.0f;

        // Suprapunerea pe axa X
        bool collisionX =
            MathF.Abs(posA.X - posB.X)
            <= halfA.X + halfB.X;

        // Suprapunerea pe axa Y
        bool collisionY =
            MathF.Abs(posA.Y - posB.Y)
            <= halfA.Y + halfB.Y;

        // Suprapunerea pe axa Z
        bool collisionZ =
            MathF.Abs(posA.Z - posB.Z)
            <= halfA.Z + halfB.Z;

        // Coliziunea exista daca toate conditiile sunt adevarate
        return collisionX && collisionY && collisionZ;
    }

    // Verificarea coliziunilor cu toate obstacolele
    private void CheckCollisions()
    {
        foreach (SceneObject obstacle in _obstacles)
        {
            if (CheckCollision(_player, obstacle))
            {
                _gameOver = true;

                // Actualizam recordul
                _bestTime = MathF.Max(
                    _bestTime,
                    _survivalTime
                );

                // Jucatorul devine rosu
                _player.Tint = new Color4(
                    1.0f,
                    0.2f,
                    0.2f,
                    1.0f
                );

                break;
            }
        }
    }

    // Repornirea jocului
    private void RestartGame()
    {
        // Pastram recordul obtinut
        _bestTime = MathF.Max(
            _bestTime,
            _survivalTime
        );

        // Eliminam toate obstacolele
        foreach (SceneObject obstacle in _obstacles)
        {
            Objects.Remove(obstacle);
        }

        _obstacles.Clear();

        // Resetam starea jocului
        _gameOver = false;
        _survivalTime = 0.0f;
        _spawnTimer = 0.0f;

        // Resetam dificultatea
        _worldSpeed = InitialSpeed;
        _spawnInterval = InitialSpawnInterval;

        // Resetam jucatorul
        _lane = 0;
        _playerY = GroundY;
        _verticalSpeed = 0.0f;

        _player.Transform.Position =
            new Vector3(0.0f, GroundY, PlayerZ);

        _player.Tint =
            new Color4(0.3f, 0.85f, 1.0f, 1.0f);

        // Resetam animatia deplasarii
        _laneTween = new Tween(
            Vector3.Zero,
            Vector3.Zero,
            LaneChangeDuration,
            Easing.EaseOut
        );

        // Resetam pozitiile marcajelor
        for (int i = 0; i < _markers.Count; i++)
        {
            _markers[i].Transform.Position =
                _markerInitialPositions[i];
        }

        // Resetam umbra
        UpdateShadow();
    }

    // Informatiile afisate la apasarea tastei I
    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe())
        {
            yield return line;
        }

        yield return "Varianta B - Evita obstacolele";

        yield return "A / Sageata stanga: deplasare la stanga";
        yield return "D / Sageata dreapta: deplasare la dreapta";
        yield return "Space: salt";
        yield return "R: restart";

        yield return "Obstacole portocalii: joase, pot fi sarite.";
        yield return "Obstacole roz: inalte, trebuie evitate.";

        yield return $"Scor: {_survivalTime:F1} secunde";
        yield return $"Record: {_bestTime:F1} secunde";
        yield return $"Viteza: {_worldSpeed:F1}";
        yield return $"Interval generare: {_spawnInterval:F2}s";
        yield return $"Obstacole active: {_obstacles.Count}";

        yield return $"Stare: {(_gameOver ? "GAME OVER" : "Activ")}";

        yield return "Animatie: Tween cu EaseOut, 0.15 secunde.";
        yield return "Ierarhie: drum parinte, marcaje copii.";
        yield return "Coliziuni: AABB pe axele X, Y si Z.";
        yield return "Bonus: marcaje mobile si umbra dinamica.";
    }

    // Actualizarea scenei
    public override void Update(float dt, Input input)
    {
        // Restartul este disponibil si dupa Game Over
        if (input.WasPressed(RestartAction))
        {
            RestartGame();
            return;
        }

        // Respectam pauza si oprirea la coliziune
        if (dt <= 0.0f || _gameOver)
            return;

        base.Update(dt, input);

        // Schimbarea benzii la o singura apasare
        if (input.WasPressed(Actions.Left))
            ChangeLane(-1);
        else if (input.WasPressed(Actions.Right))
            ChangeLane(1);

        // Declansam saltul doar daca jucatorul este pe sol
        if (input.WasPressed(JumpAction) &&
            _playerY <= GroundY)
        {
            _verticalSpeed = JumpSpeed;
        }

        // Impartim timpul in pasi mici pentru fizica
        // si detectarea corecta a coliziunilor
        float remainingTime = dt;

        while (remainingTime > 0.0f && !_gameOver)
        {
            float step = MathF.Min(
                remainingTime,
                1.0f / 120.0f
            );

            remainingTime -= step;

            // Calculam timpul de supravietuire
            _survivalTime += step;

            // Actualizam dificultatea
            UpdateDifficulty();

            // Actualizam animatia deplasarii
            _laneTween.Update(step);

            // Actualizam saltul
            UpdateJump(step);

            // Actualizam pozitia jucatorului
            _player.Transform.Position = new Vector3(
                _laneTween.Value.X,
                _playerY,
                PlayerZ
            );

            // Actualizam umbra
            UpdateShadow();

            // Actualizam obstacolele
            UpdateObstacles(step);

            // BONUS - Actualizam marcajele mobile
            UpdateMarkers(step);

            // Verificam coliziunile
            CheckCollisions();
        }
    }
}
