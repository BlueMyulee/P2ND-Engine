using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using Raylib_cs;
using System.Numerics;


namespace Editor.InLevel.Viewport 
{
    public class ViewPort3D
    {
        public static float mouseSensitivity = 0.5f;
        private static float phi; //1 
        private static float theta; //2 
        private static float phi2;
        private static Vector2 mouseDelta;
        public static float speedF = 0;
        public static float speedR = 0;

        public static void UpdateViewportCamera()
        {
            mouseDelta = Vector2.Lerp(mouseDelta, GetMouseDelta(), 19.1f * GetFrameTime());
            phi -= mouseDelta.Y * mouseSensitivity * GetFrameTime();
            theta -= mouseDelta.X * mouseSensitivity * GetFrameTime();
            //SetMousePosition(1920 / 2, 1080 / 2);
            phi = (float)Math.Clamp(phi, -MathF.PI / 2.0f + 0.45, MathF.PI / 2.0f - 0.45f);
            phi2 = (float)Math.Clamp(phi, -MathF.PI / 2.0f + 0.045, MathF.PI / 2.0f - 0.45f);
            Vector3 Alt = new();
            Alt.Z = MathF.Cos(phi2) * MathF.Cos(theta);
            Alt.X = MathF.Cos(phi2) * MathF.Sin(theta);
            Alt.Y = MathF.Sin(phi2);

            ViewportInitializer.viewportCamera.Target = Vector3.Add(ViewportInitializer.viewportCamera.Position, Alt);
            
        }

        public static void UpdateCameraControls()
        {
            var normtarg = ViewportInitializer.viewportCamera.Position - ViewportInitializer.viewportCamera.Target;
            var right = Vector3.Cross(ViewportInitializer.viewportCamera.Up, normtarg);
            if (IsKeyDown(KeyboardKey.A))
            {

                    speedR = 30.0f;

            }

            if (IsKeyDown(KeyboardKey.D))
            {
                    speedR = -30.0f;
            }

            else if (IsKeyUp(KeyboardKey.A) && IsKeyUp(KeyboardKey.D))
            {
                    speedR = 0.0f;
            }

            if (IsKeyDown(KeyboardKey.W))
            {
                speedF = 30.0f;
            }

            if (IsKeyDown(KeyboardKey.S))
            {

                speedF = -30.0f;

            }

            if(IsKeyDown(KeyboardKey.E))
            {
                ViewportInitializer.viewportCamera.Position.Y += 30.0f * GetFrameTime();
            }

            if(IsKeyDown(KeyboardKey.Q))
            {
                ViewportInitializer.viewportCamera.Position.Y -= 30.0f * GetFrameTime();
            }

            else if (IsKeyUp(KeyboardKey.W) && IsKeyUp(KeyboardKey.S))
            {
                speedF = 0.0f;
            }

            ViewportInitializer.viewportCamera.Position = Vector3.Lerp(ViewportInitializer.viewportCamera.Position,Vector3.Subtract(ViewportInitializer.viewportCamera.Position, Vector3.Normalize(right) * speedR), 1.0f * GetFrameTime());
            ViewportInitializer.viewportCamera.Position = Vector3.Lerp(ViewportInitializer.viewportCamera.Position, Vector3.Subtract(ViewportInitializer.viewportCamera.Position, Vector3.Normalize(normtarg) * speedF), 1.0f * GetFrameTime());

        }
    }
}