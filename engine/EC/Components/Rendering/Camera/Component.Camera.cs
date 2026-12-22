using System.Numerics;
using Engine.Game;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ComponentSystem
{
    class Camera3DView : Component
    {
        public Camera3D camera3D;
        
        public Camera3DView()
        {
            camera3D.Projection = CameraProjection.Orthographic;
            camera3D.Up = new Vector3(0.0f, 1.0f, 0.0f);
            camera3D.FovY = 45.0f;

            Camera3DViewSystem.Register(this);
        }

        public override void Update(float gameTime)
        {
            BeginMode3D(camera3D);
        
        }
    }
}