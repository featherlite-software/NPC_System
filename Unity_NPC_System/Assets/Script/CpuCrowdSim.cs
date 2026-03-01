using System;
using System.Buffers;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class NpcState {
    public UnityEngine.Matrix4x4 Pos;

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
	private RenderParams NpcRenderParams;

	public int NpcCount = 0;
    public List<NpcState> NpcData;
    public List<UnityEngine.Matrix4x4> Positions;

    public CpuCrowdSim () {
        NpcData = new List<NpcState>();
        Positions = new List<UnityEngine.Matrix4x4>();
	}

    public void Initialize () {
		NpcRenderParams = new RenderParams(NpcMaterial);
        //NpcRenderParams.worldBounds = new Bounds(new UnityEngine.Vector3(-100.0f, -100.0f, -100.0f), new UnityEngine.Vector3(100.0f, 100.0f, 100.0f));
        MonoBehaviour.print(Positions.Count);
		MonoBehaviour.print(Positions[0]);
	}
    
    public void StepSim (float Delta) {
        for (int Index = 0; Index < NpcCount; Index++) {
            NpcState Npc = NpcData[Index];
            UnityEngine.Vector4 Position = Npc.Pos.GetColumn(3);
            UnityEngine.Vector4 Direction = Npc.Pos.GetColumn(2);
            Console.WriteLine(Direction);
			Npc.Pos.SetColumn(3, Position + Direction * Delta * 3);
            Positions[Index] = Npc.Pos;

		}
    }

    public void DrawNpcs () {
        Graphics.RenderMeshInstanced(NpcRenderParams, NpcMesh, 0, Positions);
    }
}
