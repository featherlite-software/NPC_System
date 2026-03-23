using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class NpcState {
    public UnityEngine.Matrix4x4 Pos;
    public float AnimationBegin = 0.0f;
    public NpcState(UnityEngine.Matrix4x4 NpcPos) {
        Pos = NpcPos;
    }


}

public class NpcSettings {

    float BoidInteractDistance = 10;
    float BoidAlignmentInfluence = 0.5f;
    float BoidAvoidanceInflucence = 0.2f;
    float BoidAvoidanceDistance = 4;
    float BoidCohesionInfluence = 0.1f;
}

public class CpuCrowdSim
{

    public Material NpcMaterial;
    public Mesh NpcMesh;
    public Mesh[] AnimationMeshes;
    private RenderParams NpcRenderParams;

    public int NpcCount = 0;
    public float AnimationFrameTime = 1.0f;
    private int AnimationFrameCount = 0;
    public List<NpcState> NpcData;
    public List<UnityEngine.Matrix4x4>[] Positions;

    public CpuCrowdSim() {
        NpcData = new List<NpcState>();
    }

    public void Initialize() {
        NpcRenderParams = new RenderParams(NpcMaterial);
		MonoBehaviour.print(AnimationMeshes);
		AnimationFrameCount = AnimationMeshes.Length;
		Positions = new List<UnityEngine.Matrix4x4>[AnimationFrameCount];
		for (int Frame = 0; Frame < AnimationFrameCount; Frame++)
		{
			Positions[Frame] = new List<UnityEngine.Matrix4x4>();
		}
		NpcRenderParams.worldBounds = new Bounds(new UnityEngine.Vector3(-1000.0f, -1000.0f, -1000.0f), new UnityEngine.Vector3(1000.0f, 1000.0f, 1000.0f));
	}

    public void StepSim(float Delta) {
        //Compare performance of clearing buffers vs actually good solutuion later
        for (int Index = 0; Index < Positions.Length; Index++) {
            Positions[Index].Clear();
        }
        for (int Index = 0; Index < NpcCount; Index++) {
            NpcState Npc = NpcData[Index];
            UnityEngine.Vector4 Position = Npc.Pos.GetColumn(3);
            UnityEngine.Vector4 Direction = Npc.Pos.GetColumn(2);
            Console.WriteLine(Direction);
            Npc.Pos.SetColumn(3, Position + Direction * Delta * 3);
            int CurrentFrame = ((int)Math.Floor((Time.time - Npc.AnimationBegin) / AnimationFrameTime)) % AnimationFrameCount;
            Positions[CurrentFrame].Append<UnityEngine.Matrix4x4>(Npc.Pos);

        }
    }

    public void DrawNpcs() {
		Graphics.RenderMeshInstanced(NpcRenderParams, AnimationMeshes[0], 0, Positions[0]);
		//for (int Index = 0; Index < AnimationFrameCount; Index++) { 
		//   Graphics.RenderMeshInstanced(NpcRenderParams, AnimationMeshes[Index], 0, Positions[0]);
		//}
	}
}
