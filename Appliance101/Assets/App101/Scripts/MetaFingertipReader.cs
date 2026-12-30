using System.Collections.Generic;
using UnityEngine;

public class MetaFingertipReader : MonoBehaviour
{
    [SerializeField] private OVRHand ovrHandLeft;
    [SerializeField] private OVRSkeleton ovrSkeletonLeft;
    [SerializeField] private OVRHand ovrHandRight;
    [SerializeField] private OVRSkeleton ovrSkeletonRight;

    public Transform DebugObject;

    public int CheckColliders(params Collider[] colliders)
    {
        var output = CheckColliders(colliders, ovrHandRight, ovrSkeletonRight);
        if (output > -1) return output;
        return CheckColliders(colliders, ovrHandLeft, ovrSkeletonLeft);
    }

    public int CheckColliders(Collider[] colliders, OVRHand ovrHand, OVRSkeleton ovrSkeleton)
    {
        if (!ovrHand.IsTracked || !ovrSkeleton.IsDataValid) return -2;

        for (var c = 0; c<colliders.Length; c++) 
        {
            var collider = colliders[c];

            if (Vector3.Distance(collider.transform.position, ovrHand.transform.position) > 0.4f) continue;
            
            foreach(var bone in ovrSkeleton.Bones)
            {
                if (collider.bounds.Contains(bone.Transform.position))
                {
                    return c;
                }
            }
        }

        return -1;
    }
}
