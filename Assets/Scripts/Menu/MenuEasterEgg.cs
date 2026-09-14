using UnityEngine;
using System.Collections;

public class MenuEasterEgg : MonoBehaviour
{
    public float waitTime = 12f;
    public float walkSpeed = 1.5f;
    public Vector3 walkDirection = Vector3.left; // Geçip gideceği yön

    void Start()
    {
        StartCoroutine(EasterEggRoutine());
    }

    private IEnumerator EasterEggRoutine()
    {
        yield return new WaitForSeconds(waitTime);
        
        float passedTime = 0f;
        while (passedTime < 6f) // 6 saniye boyunca yürü ve kaybol
        {
            transform.position += walkDirection * walkSpeed * Time.deltaTime;
            passedTime += Time.deltaTime;
            yield return null;
        }
        
        gameObject.SetActive(false);
    }
}