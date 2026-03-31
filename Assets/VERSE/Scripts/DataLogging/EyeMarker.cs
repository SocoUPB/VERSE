using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeMarker : MonoBehaviour
{
    public Transform leftEye;  // Transform des linken Auges
    public Transform rightEye; // Transform des rechten Auges

    public Transform leftMarker;  // Transform für den Marker des linken Auges
    public Transform rightMarker; // Transform für den Marker des rechten Auges

    public float rayDistance = 100f; // Entfernung des Raycasts

    void Update()
    {
        // Raycast vom linken Auge
        RaycastHit leftHit;
        if (Physics.Raycast(leftEye.position, leftEye.forward, out leftHit, rayDistance))
        {
            // Setze den linken Marker an die Trefferposition
            leftMarker.position = leftHit.point;
        }

        // Raycast vom rechten Auge
        RaycastHit rightHit;
        if (Physics.Raycast(rightEye.position, rightEye.forward, out rightHit, rayDistance))
        {
            // Setze den rechten Marker an die Trefferposition
            rightMarker.position = rightHit.point;
        }

        // Zeichne Debug-Rays für die Visualisierung
        Debug.DrawRay(leftEye.position, leftEye.forward * rayDistance, Color.red);
        Debug.DrawRay(rightEye.position, rightEye.forward * rayDistance, Color.blue);
    }
}
