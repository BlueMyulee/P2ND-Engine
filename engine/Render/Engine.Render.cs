using static Raylib_cs.Raylib;
using Engine.Game.Objects;
using Engine.Logics.Sub.PlayerCon.FirstPerson;
using Engine_Scenestates;
using Raylib_cs;
using Engine.Resource;
using Engine.Game;
using System.Numerics;
using Engine.Render.LightingEngine;
using ComponentSystem;

namespace Engine.Render
{
    public class Renders
    {
        private class Rend_2D
        {

        }

        private static class Rend_3D
        {
            public static void RenderBrush()
            {
                    Shadercl.ShaderUpdateRuntimeDuringPBR();
            }


            public static void Render_3D()
            {

             //   DrawGrid(40, 5);
                //DrawCube(new Vector3(0, 0, 100), 1, 1, 1, Color.White);
                //DrawCube(new Vector3(0, 0, -100), 1, 1, 1, Color.White);
                //DrawCube(new Vector3(0, 100, 0), 1, 1, 1, Color.White);
               // DrawCube(new Vector3(0, 1, 0), 1, 1, 1, Color.White);
                RenderBrush();
                //SetShaderValueMatrix();
                //DrawModel(Scenestate.entities[0].Getcomponent<Mesh3D>().model, Vector3.Zero, 1, Raylib_cs.Color.White);
                TransformSystem.Update(GetFrameTime());
                Mesh3DSystem.Update(GetFrameTime());
                //Rlgl.DisableDepthMask();
                Mesh3DTransSystem.Update(GetFrameTime());
                //Rlgl.EnableDepthMask();
 
            }
            
        }

        private class Rend_UI
        {
            public static void Render_FpsCounter()
            {
                DrawTextEx(Scenestate.fnt,$"Current fps: {GetFPS()}", new Vector2(10, 1), 80, 10, Raylib_cs.Color.DarkBlue);
                //DrawText($"Reserve: {Engine.Logics.Dev.Variables.memory:F2}MB Actual: {Engine.Logics.Dev.Variables.memoryActual:F2}MB || Screenwidth : {GetScreenWidth()} x {GetScreenHeight()}", 10, 120, 50, Raylib_cs.Color.SkyBlue);
                DrawTextEx(Scenestate.fnt,$"Reserve: {Engine.Logics.Dev.Variables.memory:F2}MB Actual: {Engine.Logics.Dev.Variables.memoryActual:F2}MB || Screenwidth : {GetScreenWidth()} x {GetScreenHeight()}", new Vector2(10, 120), 50, 10, Raylib_cs.Color.DarkBlue);
           
        
               // BeginBlendMode(BlendMode.Multiplied);
                //DrawRectangle(0, 0, 2900, 2900, new Raylib_cs.Color(00.957f, 0.851f, 0.20f, 0.07f));
                //BeginBlendMode(BlendMode.Additive);
                //DrawRectangle(0, 0, 2900, 2900, new Raylib_cs.Color(0.255f, 0.380f, 0.184f, 0.1f));
                //EndBlendMode();
                //EndBlendMode();
            }
        }

        public static unsafe void Rend_Unified()
        {
            Lighting.RenderLightPass();
            for(int i = 0; i < Scenestate.entities.Count; i++)
            {
                var lastCamera = Scenestate.entities[7].GetComponent<Camera3DView>().camera3D;
                if(Scenestate.entities[i].HasComponent<Camera3DView>() == true)
                {
                    UpdateCamera(ref Scenestate.entities[i].GetComponent<Camera3DView>().camera3D, CameraMode.Custom);  
                }
                else UpdateCamera(ref lastCamera, CameraMode.Custom); 
            }
            BeginDrawing();
                Camera3DViewSystem.Update(GetFrameTime());
                //BeginMode3D(ControlCorrespondant.camfps);
            
                    ClearBackground(Raylib_cs.Color.Black);
                    //SetShaderValueMatrix(GetShaderLocation(Shadercl/), Lighting.lightViewProj);
                    Rlgl.SetUniformMatrix(GetShaderLocation(Shadercl.Mat_PBR, "lightVP"), Lighting.lightViewProj);
                    SetShaderValueTexture(Shadercl.Mat_PBR, GetShaderLocation(Shadercl.Mat_PBR, "shadowMap"), Lighting.shadowMap.Texture);
                    Rlgl.SetUniformSampler(GetShaderLocation(Shadercl.Mat_PBR, "shadowMap"), Lighting.shadowMap.Texture.Id);
                    Rlgl.ActiveTextureSlot(1);
                    Rlgl.EnableTexture(Lighting.shadowMap.Id);
                    // /var tl = Lighting.textureActiveSlot;
                   // Rlgl.SetUniform(Shadercl.shadowMapLoc, &tl, (int)ShaderUniformDataType.Int, 1);
                    SetShaderValueTexture(Shadercl.Mat_PBR, Shadercl.shadowMapLoc, Lighting.shadowMap.Depth);
                    Rlgl.EnableDepthMask();
                    //BeginBlendMode(BlendMode.Alpha);//TODO: figure out why the hell transparency keeps clipping everything behind it.
                    //BeginShaderMode(Scenestate.yella);
                    Rend_3D.Render_3D();
                    Rlgl.ActiveTextureSlot(1);
                    Rlgl.DisableTexture();
                   // EndBlendMode();
                   // EndShaderMode();
                    EndMode3D(); 
            Rend_UI.Render_FpsCounter();
            EndDrawing();
        

        }
    }

}
