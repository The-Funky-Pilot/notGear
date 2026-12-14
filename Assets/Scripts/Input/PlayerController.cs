using System;
using System.Net.Http.Headers;
using KBCore.Refs;
using Unity.Cinemachine;

using UnityEngine;


namespace Stealth
{
    public class PlayerController : MonoBehaviour
    {

        [SerializeField, Self] CharacterController controller;
        [SerializeField, Self] Animator animator;
        [SerializeField, Anywhere] CinemachineCamera freeLookVCam;
        [SerializeField, Anywhere] InputReader input;
        [SerializeField, Self] Health Health;
        [SerializeField] private Playergun playerGun;
        

        [SerializeField]  float moveSpeed = 6f;
        [SerializeField]  float rotationSpeed = 15f;
        [SerializeField] float smoothTime = 0.2f;
        

        
        const float Zerof = 0f;
        
        float currentSpeed;
        float velocity;
        
        static readonly int Speed = Animator.StringToHash("Speed");

        Transform mainCam;

        private StateMachine stateMachine;

        private void Awake()
        {
            mainCam = Camera.main.transform;
            freeLookVCam.Follow = transform;
            freeLookVCam.LookAt = transform;
            freeLookVCam.OnTargetObjectWarped(transform, positionDelta:transform.position - freeLookVCam.transform.position - Vector3.forward);
            
            stateMachine = new StateMachine();

            var locomotionState = new LocomotionState(this, animator);
            var deathState = new DeathState(this, animator);
            Any(deathState, new FuncPredicate(() => Health.isDead) );
            
            stateMachine.SetState(locomotionState);
            
  
        }
        
        void At(IState from, IState to, IPredicate condition) => stateMachine.AddTransition(from, to, condition);
        void Any(IState to, IPredicate condition) => stateMachine.AddAnyTransition(to, condition);

        private void Start() => input.EnablePlayerActions();

        private void Update()
        {
            stateMachine.update();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            stateMachine.FixedUpdate();
        }

        private void UpdateAnimator()
        {
            animator.SetFloat(Speed, currentSpeed);
        }


        public void HandleMovement()
        {
            
            var movementDirection = playerGun.IsShooting
                ? Vector3.zero
                : new Vector3(input.Direction.x, 0f, input.Direction.y).normalized;
            
            //var movementDirection = new Vector3(input.Direction.x, y: 0f, z: input.Direction.y).normalized;
            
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
