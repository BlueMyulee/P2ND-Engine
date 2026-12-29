using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using Raylib_cs;

namespace Editor.InLevel.Viewport
{
    public class ViewportInitializer
    {
        public static Camera3D viewportCamera;

        public static void ViewPortInitialize()
        {
            viewportCamera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            viewportCamera.FovY = 45.0f;
            viewportCamera.Projection = CameraProjection.Perspective;
            viewportCamera.Position = new Vector3(0.0f, 30.0f, 50.0f);
            viewportCamera.Target = Vector3.Zero;
        }

        public static void UpdateViewport()
        {
            if(IsMouseButtonDown(MouseButton.Right))
            {
                ViewPort3D.UpdateViewportCamera();
            }
            BeginMode3D(viewportCamera);
            DrawGrid(40, 5);
            EndMode3D();
        }
        
    }
}