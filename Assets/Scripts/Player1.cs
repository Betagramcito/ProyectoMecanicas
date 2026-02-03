using System;
using UnityEngine;

public class Player1 : MonoBehaviour
{
    public float velMov = 1f;
    public float velRot = 120f;
    float rot;
    float mov;

    void Update()
    {
        if (Input.GetAxis("Vertical")!=0)
        {
            Traslacion();
        }

        if (Input.GetAxis("Horizontal") != 0)
        {
            Rotacion();
        }

        void Traslacion()
        {
            mov = Input.GetAxis("Vertical") * velMov * Time.deltaTime;
            transform.Translate(0, 0, mov);
        }

        void Rotacion()
        {
            rot = Input.GetAxis("Horizontal") * velRot * Time.deltaTime;
            transform.Rotate(0, rot, 0);
        }
    }
}
