
using System.Numerics;
using Engine.Game.Resource.Load.Assets;
using Engine.Game.Resource.Load.IO;
using ComponentSystem;
using Raylib_cs;
namespace Engine.scenestate
{
    class Entity
    {
        public static void LoadMapClusterData(int mapClusterLocation)
        {
            var mapclust = Game.Resource.Load.IO.Assets.mapCl;
            
            Console.WriteLine("\n\n\n\n GRINKLE1");
            for(int n = 0; n < mapclust[mapClusterLocation].entityRef.Length; n++)
            {
                
                Console.WriteLine($"\n\n\n\n {mapclust.Count}");
                SetupEntitiesInCluster(mapclust[mapClusterLocation].entityRef[n], new Vector3(mapclust[mapClusterLocation].entTransformX[n], mapclust[mapClusterLocation].entTransformY[n], mapclust[mapClusterLocation].entTransformZ[n]), 1.0f);

            }
            
        }

        public static void SetupEntitiesInCluster(int addr, Vector3 transf, float scale)
        {
            
            Engine_Scenestates.Scenestate.entities.Add(new Game.Entity());
            Console.WriteLine($"\n\n DEBUG: ATTEMPING TO FIND pass\n\n\n\n");
            int curcount = Engine_Scenestates.Scenestate.entities.Count - 1;

            var entloc = Assets.entFab;

            Console.WriteLine($"\n\n DEBUG: ATTEMPING TO FIND {entloc[0].Components.Length}\n\n\n\n");

            for(int i = 0; i < entloc[addr].Components.Length; i++) // Specifically this
            {
                Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new ComponentSystem.Transform());
                Engine_Scenestates.Scenestate.entities[curcount].GetComponent<ComponentSystem.Transform>().position = transf;
                Engine_Scenestates.Scenestate.entities[curcount].GetComponent<ComponentSystem.Transform>().scale.X = scale;

                if(entloc[addr].Components[i].Contains(':'))
                {
                    string[] tags = entloc[addr].Components[i].Split(':', ' ');
                    int[] reference = {};
                    
                    for(int n = 1 ; n < tags.Length; n++)
                    {
                        reference = reference.Append(1).ToArray();
                        reference[reference.Length - 1] = Convert.ToInt32(tags[n]);
                    }
                    switch(tags[0])
                    {
                        case "mesh":   
                            Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new Mesh3D());
                            Engine_Scenestates.Scenestate.entities[curcount].GetComponent<Mesh3D>().meshAssigned = reference[0];
                        break;

                        case "mats":
                            for(int w = 0; w < reference.Length; w++)
                            {
                                Engine_Scenestates.Scenestate.entities[curcount].GetComponent<Mesh3D>().materialAssigned = Engine_Scenestates.Scenestate.entities[curcount].GetComponent<Mesh3D>().materialAssigned.Append(1).ToArray();
                                Engine_Scenestates.Scenestate.entities[curcount].GetComponent<Mesh3D>().materialAssigned[w] = reference[w];
                            }

                        break;
                        case "lightdir":
                            Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new LightDir());
                            var lightdirops = Engine_Scenestates.Scenestate.entities[curcount].GetComponent<LightDir>();
                            Render.LightingEngine.Lighting.lightCount ++;
                            Render.LightingEngine.Lighting.lightAddress = Render.LightingEngine.Lighting.lightAddress.Append(1).ToArray();
                            Render.LightingEngine.Lighting.lightAddress[Render.LightingEngine.Lighting.lightAddress.Length - 1] = curcount;
                            lightdirops.target.X = reference[0];
                            lightdirops.target.Y = reference[1];
                            lightdirops.target.Z = reference[2];
                            lightdirops.intensity = reference[3];
                            Console.WriteLine($"\n\n\n\n\nINFO: LIGHTPATH ||||| {lightdirops.target.Z}");
                        break;
                        case "lcolor":
                            Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new lightcolor());
                            Engine_Scenestates.Scenestate.entities[curcount].GetComponent<lightcolor>().lcolor = colr(reference[0]);
                        break;
                        case "looktarget":
                            Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new LookatTarget());
                            Engine_Scenestates.Scenestate.entities[curcount].GetComponent<LookatTarget>().defaultLookID = reference[0];

                        break;

                    }
                }
                else
                {

                    switch(entloc[addr].Components[i])
                    {
                        case "skybox":
                        Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new Skybox());
                        break;
                        case "cam3d":
                            Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new Camera3DView());
                            Engine_Scenestates.Scenestate.entities[curcount].GetComponent<Camera3DView>().camera3D.Position = Engine_Scenestates.Scenestate.entities[curcount].GetComponent<ComponentSystem.Transform>().position;
                        break;
                        case "target":
                            Engine_Scenestates.Scenestate.entities[curcount].AddComponent(new Target());
                            Engine_Scenestates.Scenestate.entities[curcount].GetComponent<Target>().targetID =  Engine_Scenestates.Scenestate.TargetId.Length;
                            Engine_Scenestates.Scenestate.TargetId = Engine_Scenestates.Scenestate.TargetId.Append(1).ToArray();
                            Engine_Scenestates.Scenestate.TargetId[Engine_Scenestates.Scenestate.TargetId.Length - 1] = Engine_Scenestates.Scenestate.entities[curcount].GetComponent<Target>().targetID;
                        break;
                        
                    }


                }

            }
        }

        public static Raylib_cs.Color colr(int col)
        {
            switch(col)
            {
                case 0:
                    return Raylib_cs.Color.White;
                break;
                case 1:
                    return Raylib_cs.Color.SkyBlue;
                break;

                default:
                    return Raylib_cs.Color.White;
                break;
            }
        }

    }
}