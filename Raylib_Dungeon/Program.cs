using Raylib_cs;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace Raylib_Dungeon
{
    internal class Program
    {
        const int towerGridLen = 5;
        const float towerYPos = 3;
        const float minHeight = 3f;
        const float maxHeight = 6.5f;

        //Quick math: maxheight is 6.5. We want all on same ground, all have to be on 6.5 ground.
        //6.5 ground is ypos - 3.25. So for ypos of 3, -0.25.
        //To GET a tower on that ground, it needs to be towerY - (1/2 towerheight) = -0.25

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
                Raylib.DrawCube(t.pos, 2, t.height, 2, t.c);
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
                        pos = new Vector3(i * 3, yPos, j * 3),//3 mult leaves gaps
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
