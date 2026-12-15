using Raylib_cs;
using Raylib_Dungeon.Interfaces;
using System.Numerics;

namespace Raylib_Dungeon
{
    internal class Program
    {

        //Registries
        public static List<IRenderable> Renderables = new();
        public static List<ICollidable> Collidables = new();
        public static List<IInteractable> Interactables = new();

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
        const float interactionRange = 20;

        static float groundLevel => towerYPos - (maxHeight / 2);

        const int crosshairSize = 10;
        static Color crosshairColor = Color.Green;

        //static List<Color> colorOpts = new() { Color.DarkGreen, Color.Green, Color.Gray, Color.DarkGray, Color.LightGray};
        static List<Vector3> testCubeInteracts = new() { new Vector3(3, 3, 3), new Vector3(3, 6, 3), new Vector3(3, 9, 3), };

        static Camera3D camera;
        static BoundingBox PlayerBounds;
        static float mouseSensitivity = 0.002f;
        static Vector2 CenterPos => new Vector2(Raylib.GetScreenWidth() / 2, Raylib.GetScreenHeight() / 2);
        static IInteractable? CurrentlyAimedAt;

        public class TowerDef
        {
            public Vector3 pos;
            public float height;
            public Color c;
        }

        //static List<TowerDef> Towers = new();

        /*static void DrawTowers()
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
        }*/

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
                // INPUT / UPDATE
                CustomCameraMovement();
                CheckMouseOverInteractable();
                HandleInteractionInput();

                // RENDER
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

        public static void Register(object item)
        {
            if (item is IRenderable r)
                Renderables.Add(r);
            if (item is ICollidable c)
                Collidables.Add(c);
            if (item is IInteractable i)
                Interactables.Add(i);
        }

        public static void UnRegister(object item)
        {
            if (item is IRenderable r && Renderables.Contains(r))
                Renderables.Remove(r);
            if (item is ICollidable c && Collidables.Contains(c))
                Collidables.Remove(c);
            if (item is IInteractable i && Interactables.Contains(i))
                Interactables.Remove(i);
        }

        static void HandleInteractionInput()
        {
            if (Raylib.IsKeyPressed(KeyboardKey.E) && CurrentlyAimedAt != null)
            {
                CurrentlyAimedAt.Interact();
            }
        }

        static void CheckMouseOverInteractable()
        {
            var potentialInteractable = GetPotentialInteractableAimedAt();
            if(potentialInteractable != null && potentialInteractable != CurrentlyAimedAt)
            {
                if (CurrentlyAimedAt != null)
                    CurrentlyAimedAt.MouseLeaves();
                potentialInteractable.MouseOver();
                CurrentlyAimedAt = potentialInteractable;
            }else if(potentialInteractable == null && CurrentlyAimedAt != null)
            {
                CurrentlyAimedAt.MouseLeaves();
                CurrentlyAimedAt = null;
            }
        }

        public static IInteractable? GetPotentialInteractableAimedAt()
        {
            var aimRay = Raylib.GetScreenToWorldRay(CenterPos, camera);
            //first, does it hit any interactable?
            float leastDist = interactionRange;
            IInteractable? foundResult = null;
            foreach (var opt in Interactables)
            {
                RayCollision coll = Raylib.GetRayCollisionBox(aimRay, opt.InteractionBounds);
                if(coll.Hit && coll.Distance < leastDist)
                {
                    leastDist = coll.Distance;
                    foundResult = opt;
                }
            }

            //second, does it hit a wall before an interactable?
            foreach (var wallBox in Collidables)
            {
                RayCollision coll = Raylib.GetRayCollisionBox(aimRay, wallBox.Bounds);
                if (coll.Hit && coll.Distance < leastDist && wallBox != foundResult)
                    return null;
            }

            return foundResult;
        }

        //These functions are effectively just organizational.

        static void Initialize()
        {
            //InitializeTowers();
            foreach (var pos in testCubeInteracts)
            {
                TestCubeInteractible(pos.X, pos.Y, pos.Z);
            }
            DungeonStructureDrawer.InstantiateDungeonGridObjs();
        }

        static void TestCubeInteractible(float x, float y, float z)
        {
            var cIObj = new CubeObj
            {
                Color = Color.Red,
                Position = new Vector3(x, y, z),
                Height = 2,
                Width = 2,
                Length = 2
            };
            var cInt = new CubeInteractable(cIObj, Color.Yellow);
            Register(cInt);
        }

        static void DrawModels()
        {
            //DrawTowers();
            Raylib.DrawGrid(10, 1.0f);

            //Ground plane
            Raylib.DrawPlane(new Vector3(0, groundLevel, 0), new Vector2(1000, 1000), GroundColor);

            //Draw Renderables
            foreach (var r in Renderables)
            {
                r.Draw();
            }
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

            foreach (ICollidable coll in Collidables)
            {
                if (Raylib.CheckCollisionBoxes(proposedBounds, coll.Bounds))
                    return false;
            }

            // No collision, commit the movement
            PlayerBounds = proposedBounds;

            camera.Position += displacement;
            camera.Target += displacement;

            return true;
        }
    }
}
