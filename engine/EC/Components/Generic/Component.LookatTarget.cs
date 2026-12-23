
using System.Globalization;
using Engine.Game;
using Engine_Scenestates;

namespace ComponentSystem
{
    class LookatTarget : Component
    {
        public int defaultLookID;

        public LookatTarget()
        {
            LookatTargetSystem.Register(this);
        }

        public override void Update(float gameTime)
        {
            for(int i = 0; i < Scenestate.entities.Count; i++)
            {
                if(Scenestate.entities[i].HasComponent<Target>() == true)
                {
                    if(Scenestate.entities[i].GetComponent<Target>().targetID == defaultLookID)
                    {
                        entity.GetComponent<Camera3DView>().camera3D.Target = Scenestate.entities[i].GetComponent<Transform>().position;
                    }
                }
            }
        }
    }
}