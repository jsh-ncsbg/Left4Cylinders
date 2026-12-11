using UnityEngine;

public class BloodImpact : MonoBehaviour
{
    private Transform target;
    private Vector3 localPosition;
    private Quaternion localRotation;

    internal void Follow(Transform target)
    {
        this.target = target;
        localPosition = target.InverseTransformPoint(transform.position);
        localRotation = Quaternion.Inverse(target.rotation) * transform.rotation;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        transform.SetPositionAndRotation(
            target.TransformPoint(localPosition),
            target.rotation * localRotation
        );
    }
}
