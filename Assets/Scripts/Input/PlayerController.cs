using System;
using KBCore.Refs;
using Unity.Cinemachine;
using UnityEngine;


namespace Stealth
{
    public class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField, Self] CharacterController controller;
        [SerializeField, Self] Animator animator;
        [SerializeField, Anywhere] CinemachineCamera freeLookVCam;
        [SerializeField, Anywhere] InputReader input;
        
        [Header("Settings")]
        [SerializeField]  float moveSpeed = 6f;
        [SerializeField]  float rotationSpeed = 15f;
        [SerializeField] float smoothTime = 0.2f;
        
        const float Zerof = 0f;
        
        float currentSpeed;
        float velocity;
        
        static readonly int Speed = Animator.StringToHash("Speed");

        Transform mainCam;

        private void Awake()
        {
            mainCam = Camera.main.transform;
            freeLookVCam.Follow = transform;
            freeLookVCam.LookAt = transform;
            freeLookVCam.OnTargetObjectWarped(transform, positionDelta:transform.position - freeLookVCam.transform.position - Vector3.forward);
        }

        private void Start() => input.EnablePlayerActions();

        private void Update()
        {
            HandleMovement();
            UpdateAnimator();
        }

        private void UpdateAnimator()
        {
            animator.SetFloat(Speed, currentSpeed);
        }


        private void HandleMovement()
        {
            var movementDirection = new Vector3(input.Direction.x, y: 0f, z: input.Direction.y).normalized;
            
            var adjustedDirection =  Quaternion.AngleAxis(mainCam.eulerAngles.y, Vector3.up) * movementDirection;
            
            if (adjustedDirection.magnitude > Zerof)
            {
                HandleRotation(adjustedDirection);

                HandleCharacterController(adjustedDirection);

                SmoothSpeed(adjustedDirection.magnitude);
            }
            else
            {
                SmoothSpeed(Zerof);
            }
        }

            void HandleCharacterController(Vector3 adjustedDirection)
        {
            var adjustedMovement = adjustedDirection * (moveSpeed * Time.deltaTime);
            controller.Move(adjustedMovement);

        }

        private void HandleRotation(Vector3 adjustedDirection)
        {
            var targetRotation = Quaternion.LookRotation(adjustedDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.LookAt(transform.position + adjustedDirection);
        }

        void SmoothSpeed(float Value)
        {
            currentSpeed = Mathf.SmoothDamp(currentSpeed, Value, ref velocity, smoothTime);
        }
        
        void OnValidate() => this.ValidateRefs();
    }
}
