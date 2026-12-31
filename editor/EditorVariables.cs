using ImGuiNET;
using rlImGui_cs;
using static Raylib_cs.Raylib;
using Raylib_cs;
using System.Numerics;
using Engine.Logics;
using Engine.Game.Resource.Load.Assets;

namespace Editor
{
    public class EditorVariables
    {
        public static List<MapCluster> mClust = new();
        public static List<int> entityInScene = new();
        public static List<Vector3> positionInScene = new();
        public static Model compass;
    }
}