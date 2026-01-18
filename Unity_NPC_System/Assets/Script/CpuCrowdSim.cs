using System;
using System.Buffers;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class NpcState {

    Transform Pos;

    public NpcState(Transform NpcPos) {
        Pos = NpcPos;
    }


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
    
    public void DrawNpcs () {
        Graphics.RenderMeshInstanced(NpcRenderParams, NpcMesh, 0, Positions);
    }
}
