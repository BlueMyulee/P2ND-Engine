using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using System.Numerics;


namespace Editor
{
    public class EditorContext
    {
        
        public static bool isNew = false;
 
        public static void RunEditor()
        {
            BeginDrawing();
            ClearBackground(Raylib_cs.Color.DarkGray);
                        DrawText("You should press ESC to close", 1000, 400, 20, Raylib_cs.Color.White);
           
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