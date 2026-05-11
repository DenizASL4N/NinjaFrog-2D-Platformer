using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;  
    public Vector3 offset = new Vector3(0, 1, -10); 

    void LateUpdate()
    {
        if (target == null) return;

        transform.position = new Vector3(target.position.x + offset.x, target.position.y + offset.y, offset.z);
    }
}
