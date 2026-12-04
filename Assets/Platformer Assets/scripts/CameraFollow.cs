using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float followspeed = 2f;
    public Transform target;
    public float yOffest = -4;

    
    void Update()
    {
        Vector3 newPos = new Vector3(target.position.x, target.position.y + yOffest, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, followspeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -.6f, 100000f), -10f);
    }
}
