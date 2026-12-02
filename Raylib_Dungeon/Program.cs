using Raylib_cs;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace Raylib_Dungeon
{
    internal class Program
    {
        static Camera3D camera;
        static string camString = "";
        static float moveMult = 1.1f;


        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Raylib.InitWindow(800, 600, "Dungeoncrawler");
            Raylib.SetTargetFPS(60);

            camera = new Camera3D
            {
                Position = new Vector3(6, 4, 6),
                Target = new Vector3(0, 1, 0),
                Up = new Vector3(0, 1, 0),
                FovY = 45.0f,
                Projection = CameraProjection.Perspective
            };

            Raylib.DisableCursor();

            while (!Raylib.WindowShouldClose())
            {
                Raylib.UpdateCamera(ref camera, CameraMode.FirstPerson);

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.RayWhite);

                Raylib.BeginMode3D(camera);

                DrawModels();
                PlayerMovementHandling();

                Raylib.EndMode3D();

                Raylib.DrawFPS(10, 10);
                Raylib.DrawText("Cam pos: " + camString, 10, 570, 20, Color.DarkGray);
                

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }

        //These functions are effectively just organizational.

        static void DrawModels()
        {
            Raylib.DrawCubeWires(new Vector3(0, 1, 0), 2, 2, 2, Color.Maroon);

            Raylib.DrawGrid(10, 1.0f);
        }

        static void PlayerMovementHandling()
        {
            Vector3 movementOffset = new Vector3(0, 0, 0);
            if (Raylib.IsKeyDown(KeyboardKey.S))
            {
                movementOffset.X += moveMult * Raylib.GetFrameTime();
            }
            else if (Raylib.IsKeyDown(KeyboardKey.W))
            {
                movementOffset.X -= moveMult * Raylib.GetFrameTime();
            }
            if (Raylib.IsKeyDown(KeyboardKey.D))
            {
                movementOffset.Z -= moveMult * Raylib.GetFrameTime();
            }
            else if (Raylib.IsKeyDown(KeyboardKey.A))
            {
                movementOffset.Z += moveMult * Raylib.GetFrameTime();
            }

            /*if(movementOffset.Length() != 0)
            {
                movementOffset = Vector3.Normalize(movementOffset) * 0.03f;
            }*/

            //Left as a reminder to do collision.
            /*if (lessonActive("5 + 6 grid world + collision"))
            {
                var potentialPosition = cubePosition + movementOffset;
                var playerBB = boundingBoxOfCube(potentialPosition, 2 * collisionEasing);
                foreach (var bbObj in Walls)
                {
                    if (Raylib.CheckCollisionBoxes(playerBB, bbObj.Bounds))
                        return;
                }
            }*/

            camString = "Speed: " + movementOffset.Length().ToString("F2");

            camera.Position += movementOffset;

            camString = camera.Position.ToString("F2") + " " + camString;
        }
    }
}
