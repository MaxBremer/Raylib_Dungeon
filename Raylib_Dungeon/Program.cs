using Raylib_cs;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace Raylib_Dungeon
{
    internal class Program
    {
        const int towerGridLen = 10;
        const float towerYPos = 5;
        const float minHeight = 4f;
        const float maxHeight = 8.5f;
        const float towerSideLen = 2;
        const float towerSpacing = 5;

        static List<Color> colorOpts = new() { Color.DarkGreen, Color.Green, Color.Gray, Color.DarkGray, Color.LightGray};

        static Camera3D camera;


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
            }
        }

        static void InitializeTowers()
        {
            float groundLevel = towerYPos - (maxHeight / 2);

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

            InitializeTowers();

            Raylib.DisableCursor();

            while (!Raylib.WindowShouldClose())
            {
                Raylib.UpdateCamera(ref camera, CameraMode.FirstPerson);

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.RayWhite);

                Raylib.BeginMode3D(camera);

                DrawModels();

                Raylib.EndMode3D();

                Raylib.DrawFPS(10, 10);
                Raylib.DrawText("Cam pos: " + camera.Position.ToString("F2"), 10, 570, 20, Color.DarkGray);
                

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }

        //These functions are effectively just organizational.

        static void DrawModels()
        {
            Raylib.DrawCubeWires(new Vector3(0, 1, 0), 2, 2, 2, Color.Maroon);
            DrawTowers();
            Raylib.DrawGrid(10, 1.0f);
        }
    }
}
