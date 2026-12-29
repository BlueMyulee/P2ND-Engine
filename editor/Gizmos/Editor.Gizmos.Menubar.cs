using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using System.Numerics;

namespace Editor.Gizmos
{
    class Menubar
    {
        public static void RunMenuBar()
        {
            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new Vector2(8f, 10f));
            if (ImGui.BeginMainMenuBar())
            {
                ImGui.SetWindowFontScale(1.5f);
                if(ImGui.BeginMenu("File"))
                {
                    if(ImGui.MenuItem("New", "[Unbounded yet]"))
                    {
                        
                    }

                    if(ImGui.MenuItem("Open", "[Unbounded yet]"))
                    {
                        
                    }

                    if(ImGui.MenuItem("Save", "[Unbounded yet]"))
                    {
                        
                    }

                    if(ImGui.MenuItem("Save As", "[Unbounded yet]"))
                    {
                        
                    }
                    ImGui.EndMenu();
                }

                ImGui.EndMainMenuBar();
            }
            ImGui.PopStyleVar();            
        }
    }
}