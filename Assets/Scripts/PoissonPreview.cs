using System.Collections.Generic;
using UnityEngine;
using Vector2 = System.Numerics.Vector2;
public class PoissonPreview : MonoBehaviour
{
    public float width = 100f, height = 100f;
    [Range(1f, 20f)] public float radius = 3.5f;
    [Range(1, 9)] public int tries = 6;
    public int seed = 23;
    public GameObject objectToBeCreated;
    public Transform parentObject;
    List<Vector2> points = new();

    private void OnValidate()
    {
        points = PoissonDisk.Generate(width, height, radius, tries, seed);
        Debug.Log(points.Count + " points");
    }

    [ContextMenu("Generate Points")]
    public void GeneratePoints()
    {
        ClearChildren();
        foreach(Vector2 p in points)
        {
            Instantiate(objectToBeCreated, transform.position + new Vector3(p.X, 0, p.Y), Quaternion.Euler(radius * 0.15f, 0, 0), parentObject);
        }
    }

    [ContextMenu("Clear Children")]
    void ClearChildren()
    {
        while (parentObject.childCount > 0)
        {
            if (Application.isPlaying)
            {
                Destroy(parentObject.GetChild(0).gameObject);
            }
            else 
            {
                DestroyImmediate(parentObject.GetChild(0).gameObject);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if(points == null) return;
        Gizmos.color = Color.cyan;
        foreach(Vector2 p in points)
        {
            Gizmos.DrawSphere(transform.position + new Vector3(p.X, 0, p.Y), radius * 0.15f);
        }
    }
}
