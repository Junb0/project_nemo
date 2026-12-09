using UnityEngine;

public class SpinIceAttack : AttThrowObject
{
    private float rotateSpeed = 250f;
    private float orbitRadius = 0.5f;

    protected override void Update()
    {
        base.Update();
        float angle = Time.time * rotateSpeed;
        float x = myNamo.transform.position.x + Mathf.Cos(angle * Mathf.Deg2Rad) * orbitRadius * myNamo.GetSize();
        float y = myNamo.transform.position.y + Mathf.Sin(angle * Mathf.Deg2Rad) * orbitRadius * myNamo.GetSize();
        Vector3 newPosition = new Vector3(x, y, myNamo.transform.position.z);
        transform.position = newPosition;
    }
}
