using UnityEngine;

public class RotarConstante : MonoBehaviour
{
    // Velocidad de rotación
    public Vector3 velocidadRotacion = new Vector3(0, 50, 0);

    void Update()
    {
        transform.Rotate(velocidadRotacion * Time.deltaTime);
    }
}
