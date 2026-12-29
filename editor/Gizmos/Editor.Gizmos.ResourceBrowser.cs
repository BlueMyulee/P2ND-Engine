using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using Engine.Logics;

namespace Editor.Gizmos
{
    public class ResourceBrowser
    {
        public static void RunResourceBrowser()
        {
            ImGui.SetNextWindowSize(new Vector2(500, 900), ImGuiCond.Always);
            ImGui.SetNextWindowScroll(new Vector2(0.0f, 40));
            if(ImGui.Begin("Resource browser"))
            {
                ImGui.SetWindowFontScale(2.0f);
                ImGui.Text("Entity prefabs");
                ImGui.SetWindowFontScale(1.5f);
                if (ImGui.BeginChild("ItemScrollRegion", new Vector2(0, 500), ImGuiChildFlags.Borders))
                {
                    for(int i = 0; i < Engine.Game.Resource.Load.IO.Assets.entFab.Count; i++)
                    {
                        ImGui.PushID(i);
                        ImGui.Text("0x" + i.ToString("x6") + "//" + Engine.Game.Resource.Load.IO.Assets.entFab[i].Name);
                        ImGui.NewLine();
                        ImGui.SameLine();
                        if (ImGui.Button("Spawn"))
                        {
                            Console.WriteLine($"Spawned 0x{i.ToString("x6")}");
                            ImGui.Spacing();
                            ImGui.Spacing();
                        }
                        
                        ImGui.PopID();
                        ImGui.Spacing();
                        ImGui.Spacing();
                    }
                }
                ImGui.EndChild();
            }

            ImGui.End();
        }
    }
}