using System;
using System.Collections;
using KBCore.Refs;
using Unity.Cinemachine;
using UnityEngine;

namespace Stealth
{
    public class CameraManager : MonoBehaviour
    {
        
        [Header("References")]
        [SerializeField, Anywhere] InputReader input;
        [SerializeField, Anywhere] CinemachineCamera freeLookVCam;
        
        [Header("Settings")]
        [SerializeField, Range(0.5f, 3f)] float speedMultiplier = 1f;

        [SerializeField] private float horizontalMaxSpeed = 500f;
        [SerializeField] private float verticalMaxSpeed = 500f;

         bool isRMBPressed;
         bool isDeviceMouse;
         bool cameraMovementLock;
         private CinemachineOrbitalFollow orbital;
         private Vector2 lookInput;

         private void Awake()
         {
             orbital = freeLookVCam.GetComponent<CinemachineOrbitalFollow>();

             var axisController = freeLookVCam.GetComponentInChildren<CinemachineInputAxisController>();
             if (axisController != null) axisController.enabled = false;
             else Debug.LogWarning("No Input Axis Controller found");   
         }
         
         void OnValidate() => this.ValidateRefs();

         void OnEnable()
         {
             input.Look += OnLook;
             input.EnableMouseControl += OnEnableMouseControlCamera;
             input.DisableMouseControl += OnDisableMouseControlCamera;
         }

         private void OnLook(Vector2 cameraMovement, bool isDeviceMouse)
         {
             if (cameraMovementLock) return;

             if (isDeviceMouse && !isRMBPressed)
             {
                 lookInput = Vector2.zero;
                 return;
             }

             float deviceMultiplier = isDeviceMouse ? Time.fixedDeltaTime : Time.deltaTime;
             
             //freeLookVCam.m_XAxis.m_InputAxisValue = cameraMovement.x * speedMultiplier * deviceMultiplier;
             //freeLookVCam.m_YAxis.m_InputAxisValue = cameraMovement.y * speedMultiplier * deviceMultiplier;
             
             lookInput = cameraMovement * (speedMultiplier * deviceMultiplier);
         }

         private void Update()
         {
             if (lookInput == Vector2.zero) return;

             var h = orbital.HorizontalAxis;
             h.Value = h.ClampValue(h.Value + lookInput.x * horizontalMaxSpeed * Time.deltaTime);
             orbital.HorizontalAxis = h;

             var v = orbital.VerticalAxis;
             v.Value = Mathf.Clamp(v.Value - lookInput.y * verticalMaxSpeed * Time.deltaTime, v.Range.x, v.Range.y);
             orbital.VerticalAxis = v;
         }

         private void OnDisableMouseControlCamera()
         {
             isRMBPressed = false;
             
             lookInput = Vector2.zero;
             
             Cursor.lockState = CursorLockMode.None;
             Cursor.visible = true;

             //var axisController = freeLookVCam.GetComponent<CinemachineInputAxisController>();
             //axisController.enabled = false;
         }
         

         private void OnEnableMouseControlCamera()
         {
             isRMBPressed = true;
             
             Cursor.lockState = CursorLockMode.Locked;
             Cursor.visible = false;

             StartCoroutine(DisableMouseForFrame());
         }

         IEnumerator DisableMouseForFrame()
         {
             cameraMovementLock = true;
             yield return new WaitForEndOfFrame();
             cameraMovementLock = false;
         }

         void OnDisable()
         {
             input.Look -= OnLook;
             input.EnableMouseControl -= OnEnableMouseControlCamera;
             input.DisableMouseControl -= OnDisableMouseControlCamera;
         }
    }
}
