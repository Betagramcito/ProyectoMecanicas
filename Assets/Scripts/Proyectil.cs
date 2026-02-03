using UnityEngine;

public class Proyectil : MonoBehaviour
{
    public float velMov = 1f;
    void Update()
    {
        transform.Translate(0, 0, velMov * Time.deltaTime);
    }
}
