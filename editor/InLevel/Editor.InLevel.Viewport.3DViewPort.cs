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
            if (IsKeyDown(KeyboardKey.A))
            {
                if (speedR < 4.0f)
                {
                    speedR += 1.0f;
                }

            }

            if (IsKeyDown(KeyboardKey.D))
            {
                if (speedR > -4.0f)
                {
                    speedR -= 1.0f;
                }

            }

            else if (IsKeyUp(KeyboardKey.A) && IsKeyUp(KeyboardKey.D))
            {
                if (speedR > 0.00f)
                {
                    speedR -= 0.5f;
                }

                if (speedR < 0.00f)
                {
                    speedR += 0.5f;
                }

                if (speedR < 0.01f && speedR > -0.01)
                {
                    speedR = 0.0f;
                }
            }

            if (IsKeyDown(KeyboardKey.W))
            {
                if (speedF < 8.0f)
                {
                    speedF += 2.0f;
                }

            }

            if (IsKeyDown(KeyboardKey.S))
            {
                if (speedF > -8.0f)
                {
                    speedF -= 2.0f;
                }

            }

            else if (IsKeyUp(KeyboardKey.W) && IsKeyUp(KeyboardKey.S))
            {
                if (speedF > 0.00f)
                {
                    speedF -= 0.5f;
                }

                if (speedF < 0.00f)
                {
                    speedF += 0.5f;
                }

                if (speedF < 0.01f && speedF > -0.01f)
                {
                    speedF = 0.0f;
                }
            }

        }
    }
}