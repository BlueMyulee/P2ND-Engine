using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using System.Numerics;

namespace Editor.Gizmos
{
    public class Inspector
    {  
        public static Vector3 testforNow;
        public static Vector3 testforNow2;
        public static float testfornow3 = 0;
        public static void RunInspector()
        {
            ImGui.SetNextWindowSize(new Vector2(480, 800), ImGuiCond.FirstUseEver);
            //ImGui.SetWindowFontScale(1.5f);
            ImGui.Begin("Inspector - Selection(TODO)");
            ImGui.SetWindowFontScale(1.5f);
            ImGui.Text("Transform");
            ImGui.SetWindowFontScale(1.2f);
            ImGui.DragFloat3("Position", ref testforNow);
            ImGui.DragFloat3("Rotation", ref testforNow2);
            ImGui.DragFloat("Scale", ref testfornow3);
            ImGui.SetWindowFontScale(1.0f);
            ImGui.Text("Fyi,  ALL entities start with a transform.");
            ImGui.End();
        }
    }
}