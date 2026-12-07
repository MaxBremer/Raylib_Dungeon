using Raylib_cs;
//using System.Drawing;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace Raylib_Dungeon
{
    internal class Program
    {
        public static List<BoundingBox> PlayerBlockingColliders = new();

        //Ground plane
        static Color GroundColor = new Color(172, 182, 188);

        const float movementSpeed = 5.0f;
        #region Towers
        const int towerGridLen = 10;
        const float towerYPos = 5;
        const float minHeight = 4f;
        const float maxHeight = 8.5f;
        const float towerSideLen = 2;
        const float towerSpacing = 5;
        #endregion

        const float playerRadius = 1;

        static float groundLevel => towerYPos - (maxHeight / 2);

        const int crosshairSize = 10;
        static Color crosshairColor = Color.Green;

        static List<Color> colorOpts = new() { Color.DarkGreen, Color.Green, Color.Gray, Color.DarkGray, Color.LightGray};

        static Camera3D camera;
        static BoundingBox PlayerBounds;
        static float mouseSensitivity = 0.002f;


        public class TowerDef
        {
            public Vector3 pos;
            public float height;
            public Color c;
        }

        static List<TowerDef> Towers = new();

        static void DrawTowers()
        {
            foreach (var t in Towers)
            {
                Raylib.DrawCube(t.pos, towerSideLen, t.height, towerSideLen, t.c);
                Raylib.DrawCubeWires(t.pos, towerSideLen, t.height, towerSideLen, Color.Maroon);
            }
        }

        static void InitializeTowers()
        {
            for (int i = 0; i < towerGridLen; i++)
            {
                for (int j = 0; j < towerGridLen; j++)
                {
                    var tHeight = Random.Shared.NextSingle() * (maxHeight - minHeight) + minHeight;
                    var yPos = groundLevel + (tHeight / 2);
                    var t = new TowerDef
                    {
                        pos = new Vector3(i * towerSpacing, yPos, j * towerSpacing),
                        c = colorOpts.ElementAt(Random.Shared.Next(colorOpts.Count())),
                        height = tHeight
                    };
                    Towers.Add(t);
                }
            }
        }

        static void Main(string[] args)
        {
            Raylib.InitWindow(800, 600, "Dungeoncrawler");
            Raylib.SetTargetFPS(60);

            var camStartPos = new Vector3(0, 4, 0);

            camera = new Camera3D
            {
                Position = camStartPos,
                Target = new Vector3(2, 1, 2),
                Up = new Vector3(0, 1, 0),
                FovY = 45.0f,
                Projection = CameraProjection.Perspective
            };

            var playerRadVec = Vector3.One * playerRadius;
            PlayerBounds = new BoundingBox(camStartPos - playerRadVec, camStartPos + playerRadVec);

            Initialize();

            Raylib.DisableCursor();

            while (!Raylib.WindowShouldClose())
            {
                CustomCameraMovement();

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.RayWhite);

                Raylib.BeginMode3D(camera);

                DrawModels();

                Raylib.EndMode3D();

                DrawUI();
                
                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }

        //These functions are effectively just organizational.

        static void Initialize()
        {
            InitializeTowers();
            DungeonStructureDrawer.InstantiateDungeonGridObjs();
        }

        static void DrawModels()
        {
            //DrawTowers();
            Raylib.DrawGrid(10, 1.0f);

            //Ground plane
            Raylib.DrawPlane(new Vector3(0, groundLevel, 0), new Vector2(1000, 1000), GroundColor);

            DungeonStructureDrawer.DrawDungeonWallsAndCeilings();
        }

        static void DrawUI()
        {
            Raylib.DrawFPS(10, 10);
            Raylib.DrawText("Cam pos: " + camera.Position.ToString("F2"), 10, 570, 20, Color.DarkGray);

            int centerX = Raylib.GetScreenWidth() / 2;
            int centerY = Raylib.GetScreenHeight() / 2;

            Raylib.DrawLine(centerX - crosshairSize, centerY, centerX + crosshairSize, centerY, crosshairColor);
            Raylib.DrawLine(centerX, centerY - crosshairSize, centerX, centerY + crosshairSize, crosshairColor);
        }

        static void CustomCameraMovement()
        {
            float moveSpeed = movementSpeed * Raylib.GetFrameTime();

            // 1. Mouse input
            Vector2 mouseDelta = Raylib.GetMouseDelta();

            Raylib.CameraYaw(ref camera, -mouseDelta.X * mouseSensitivity, false);
            Raylib.CameraPitch(ref camera, -mouseDelta.Y * mouseSensitivity,
                true, false, false);

            // 2. Capture directional inputs
            float forwardInput = 0.0f;
            float sidewaysInput = 0.0f;

            if (Raylib.IsKeyDown(KeyboardKey.W)) forwardInput += 1.0f;
            if (Raylib.IsKeyDown(KeyboardKey.S)) forwardInput -= 1.0f;
            if (Raylib.IsKeyDown(KeyboardKey.D)) sidewaysInput += 1.0f;
            if (Raylib.IsKeyDown(KeyboardKey.A)) sidewaysInput -= 1.0f;

            // 3. Normalize directional input
            Vector2 inputVec = new Vector2(sidewaysInput, forwardInput);

            if (inputVec.LengthSquared() > 1.0f)
            {
                inputVec = Vector2.Normalize(inputVec);
            }

            // 4. Calculate proposed movement using a temporary camera
            Camera3D proposedCamera = camera;

            Raylib.CameraMoveForward(ref proposedCamera, inputVec.Y * moveSpeed, true);
            Raylib.CameraMoveRight(ref proposedCamera, inputVec.X * moveSpeed, true);

            Vector3 displacement = proposedCamera.Position - camera.Position;

            // 5. Resolve movement independently along each world axis
            TryMovePlayer(new Vector3(displacement.X, 0, 0));
            TryMovePlayer(new Vector3(0, 0, displacement.Z));
        }

        static bool TryMovePlayer(Vector3 displacement)
        {
            if (displacement == Vector3.Zero)
                return true;

            BoundingBox proposedBounds = new BoundingBox(
                PlayerBounds.Min + displacement,
                PlayerBounds.Max + displacement
            );

            foreach (BoundingBox collider in PlayerBlockingColliders)
            {
                if (Raylib.CheckCollisionBoxes(proposedBounds, collider))
                {
                    return false;
                }
            }

            // No collision, commit the movement
            PlayerBounds = proposedBounds;

            camera.Position += displacement;
            camera.Target += displacement;

            return true;
        }
    }
}
