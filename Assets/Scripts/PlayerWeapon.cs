using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform rectTransform;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance = 250f;
    bool isFiring = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Cursor.visible=false;
    }

    // Update is called once per frame
    void Update()
    {
        ProcessFire();
        MoveCrosshair();
        MoveTarget();
        AimTarget();
    }

    void OnFire(InputValue inputvalue)
    {
        isFiring = inputvalue.isPressed;
        // UnityEngine.Debug.Log(isFiring);

    }

    void ProcessFire()
    {
        foreach (var laser in lasers)
        {
            ParticleSystem.EmissionModule emissionModule = laser.GetComponent<ParticleSystem>().emission;
            // var emissionModule=laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isFiring;

        }
    }

    void MoveCrosshair()
    {
        rectTransform.position = Mouse.current.position.ReadValue(); ;
    }
    void MoveTarget()
    {
        Vector3 targetPointPosition = new Vector3(Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
    }

    void AimTarget()
    {
        Vector3 targetDirection = targetPoint.position - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        foreach (GameObject laser in lasers)
        {
            laser.transform.rotation = targetRotation;
        }

    }
}
