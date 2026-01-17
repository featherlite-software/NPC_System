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

        for (int Index = 0; Index < AmountToSpawn; Index++) {
            UnityEngine.Matrix4x4 Position = new UnityEngine.Matrix4x4 ();

            Position.m30 = UnityEngine.Random.Range(-SpawnRange.x, SpawnRange.x);
			Position.m31 = UnityEngine.Random.Range(-SpawnRange.y, SpawnRange.y);
			Position.m32 = UnityEngine.Random.Range(-SpawnRange.z, SpawnRange.z);

            Position.m00 = 1.0f;
			Position.m11 = 1.0f;
			Position.m22 = 1.0f;
			Position.m33 = 1.0f;

			CrowdSim.Positions.Append(Position);
        }

        CrowdSim.Initialize();
	}

    // Update is called once per frame
    void Update()
    {
        CrowdSim.DrawNpcs();
	}
}
