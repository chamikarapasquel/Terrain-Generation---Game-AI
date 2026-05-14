using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using Unity.AI.Navigation;


public class RuntimeNavmeshBaker : MonoBehaviour
{
    public NavMeshSurface[] surfaces;
    public float delay = 0.2f;

    void Awake()
    {
        if (surfaces == null || surfaces.Length == 0)
        {
            surfaces = FindObjectsOfType<NavMeshSurface>();
        }
    }

    public void Bake()
    {
        StartCoroutine(BakeDelayed());
    }

    IEnumerator BakeDelayed()
    {
        yield return new WaitForSeconds(delay);

        foreach (var surface in surfaces)
        {
            if (surface == null) continue;

            surface.RemoveData();
            surface.BuildNavMesh();
        }

        Debug.Log("✔ Runtime NavMesh baked!");
    }
}
