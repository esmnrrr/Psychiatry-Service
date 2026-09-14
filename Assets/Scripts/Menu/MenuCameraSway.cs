using UnityEngine;

public class MenuCameraSway : MonoBehaviour
{
    public float swayAmount = 0.5f; 
    public float swaySpeed = 0.5f;
    private Vector3 startPos;
    private Quaternion startRot;

    void Start()
    {
        startPos = transform.position;
        startRot = transform.rotation;
    }

    void Update()
    {
        float xSway = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
        float ySway = Mathf.Cos(Time.time * swaySpeed * 0.8f) * (swayAmount * 0.5f);
        
        transform.position = startPos + new Vector3(xSway, ySway, 0) * 0.1f;
        transform.rotation = startRot * Quaternion.Euler(ySway, xSway, 0);
    }
}