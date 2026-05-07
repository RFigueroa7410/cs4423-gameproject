using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    float xRotation = 0, yRotation = 0;
    float xSpeed = 10f, ySpeed = 10f;
    public float maxLookUpAngle = 85f, maxLookDownAngle = -85;

    public Transform cameraTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AdjustRotation(float xDelta, float yDelta)
    {
        xDelta *= xSpeed * Time.deltaTime;
        yDelta *= ySpeed * Time.deltaTime;

        xRotation -= yDelta;
        yRotation += xDelta;

        xRotation = Mathf.Clamp(xRotation, maxLookDownAngle, maxLookUpAngle);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, yRotation, 0);
    }
}
