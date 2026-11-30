using GizmosExtensions;
using UnityEngine;

public class TransformArrayGizmos : MonoBehaviour
{
    [SerializeField] private Transform[] transforms;


    void OnDrawGizmos()
    {
        for (int i = 0; i < transforms.Length; i++)
        {
            Gizmex.DrawNumber(transforms[i].position, i, Color.aquamarine);
        }
    }
}
