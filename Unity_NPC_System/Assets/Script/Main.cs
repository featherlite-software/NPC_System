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
            UnityEngine.Matrix4x4 Position = UnityEngine.Matrix4x4.Translate(new Vector3(
			UnityEngine.Random.Range(-SpawnRange.x, SpawnRange.x),
			UnityEngine.Random.Range(-SpawnRange.y, SpawnRange.y),
			UnityEngine.Random.Range(-SpawnRange.z, SpawnRange.z)));

			CrowdSim.Positions.Add(Position);
			
        }

        CrowdSim.Initialize();
	}

    // Update is called once per frame
    void Update()
    {
        CrowdSim.DrawNpcs();
	}
}
