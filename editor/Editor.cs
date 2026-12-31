using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using Engine.Logics;
using Engine.Game.Resource.Load.Assets;

namespace Editor
{
    public class EditorContext
    {
        public static bool isNew = false;
 
        public static void RunEditor()
        {
            Editor.InLevel.Viewport.ViewPort3D.UpdateCameraControls();
            BeginDrawing();
            ClearBackground(Raylib_cs.Color.DarkGray);
            DrawModel(EditorVariables.compass, Vector3.Zero, 1.0f, Raylib_cs.Color.White);
            Editor.InLevel.Viewport.ViewportInitializer.UpdateViewport();
           
            rlImGui.Begin();
            ImGui.ShowDemoWindow();
            Gizmos.Menubar.RunMenuBar();
            Gizmos.Inspector.RunInspector();
            Gizmos.ResourceBrowser.RunResourceBrowser();
            rlImGui.End();

            EndDrawing();
        }
    }
}