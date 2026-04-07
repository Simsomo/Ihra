using UnityEngine;

public class MinimapCamera : MonoBehaviour
{
    [SerializeField] private Transform carTransform;   // Transform auta, ktoré má minimapa sledova
    [SerializeField] private float height = 80f;       // Vıška minimap kamery nad autom
    [SerializeField] private bool rotateWithCar = true; // Ak true, mapa sa otáèa pod¾a auta

    void LateUpdate()
    {
        // Ak nie je priradené auto, niè nerobíme
        if (carTransform == null) return;

        // Kamera sleduje X a Z pozíciu auta, ale drí si pevnú vıšku nad ním
        Vector3 newPos = carTransform.position;
        newPos.y = carTransform.position.y + height;
        transform.position = newPos;

        // Ak je zapnuté rotateWithCar,
        // minimapa sa bude otáèa pod¾a smeru auta
        if (rotateWithCar)
            transform.rotation = Quaternion.Euler(90f, carTransform.eulerAngles.y, 0f);
        else
            // Inak zostane mapa pevne natoèená na sever hore
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}