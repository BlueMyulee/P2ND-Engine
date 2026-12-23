using System.Numerics;
using Engine.Game;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ComponentSystem
{
    class Target : Component
    {
        public static int targetIDAmt = 0;
        public int targetID;
        public Target()
        {
            TargetSystem.Register(this);
        }

        public override void Update(float gameTime)
        {

        }
    }
}