using System;
using System.Linq;
using System.Security.Cryptography;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.VFX;

public class Main : MonoBehaviour
{

    [SerializeField]
    Material NpcMaterial;
	[SerializeField]
	Mesh NpcMesh;
	[SerializeField]
	int AmountToSpawn = 1000;
	[SerializeField]
	Vector3 SpawnRange = new Vector3(100.0f,100.0f,100.0f);


	CpuCrowdSim CrowdSim = new CpuCrowdSim();
	void Start()
    {
        CrowdSim.NpcMaterial = NpcMaterial;
        CrowdSim.NpcMesh = NpcMesh;
		CrowdSim.NpcCount = AmountToSpawn;

        for (int Index = 0; Index < AmountToSpawn; Index++) {
            UnityEngine.Matrix4x4 Position = UnityEngine.Matrix4x4.Translate(new Vector3(
			UnityEngine.Random.Range(-SpawnRange.x, SpawnRange.x),
			0,
			UnityEngine.Random.Range(-SpawnRange.z, SpawnRange.z)));

			float Angle = (float)(UnityEngine.Random.Range(-180, 180));
			UnityEngine.Matrix4x4 Rotation = UnityEngine.Matrix4x4.Rotate(Quaternion.Euler(0.0f,Angle,0.0f));

			CrowdSim.Positions.Add(Position*Rotation);

			NpcState NewNpc = new NpcState(Position * Rotation);
			CrowdSim.NpcData.Add(NewNpc);
			
        }

        CrowdSim.Initialize();
	}

    // Update is called once per frame
    void Update()
    {
		CrowdSim.StepSim((float)Time.deltaTime);
        CrowdSim.DrawNpcs();
	}
}
