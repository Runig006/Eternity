using UnityEngine;

public class InfiniteCylinder : MonoBehaviour
{
    public Transform target;
    public bool lockX = true;
    public bool lockY = true;

    void LateUpdate()
    {
        if (target == null) {
            return;
        }

        Vector3 pos = transform.position;
        Vector3 t = target.position;

        if (lockX) {
            pos.x = t.x;
        }
        if (lockY) {
            pos.y = t.y;
        }
        pos.z = t.z;

        transform.position = pos;
    }
}
