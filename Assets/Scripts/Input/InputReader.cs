using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static PlayerInputActions;

namespace Stealth
{
    [CreateAssetMenu(fileName = "InputReader", menuName = "Stealth/InputReader")]
    public class InputReader: ScriptableObject, IPlayerActions 
    {
    
        public event UnityAction<Vector2> Move = delegate { };
        public event UnityAction<Vector2, bool> Look = delegate { };
        public event UnityAction EnableMouseControl = delegate { };
        public event UnityAction DisableMouseControl = delegate { };
    
        PlayerInputActions inputActions;
    
        public Vector3 Direction => (Vector3) inputActions.Player.Move.ReadValue<Vector2>();

        private void OnEnable()
        {
            if (inputActions == null)
            {
                inputActions = new PlayerInputActions();
                inputActions.Player.SetCallbacks(instance: this);
            }

        }

        public void EnablePlayerActions()
        {
            inputActions.Enable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            Move.Invoke(arg0:context.ReadValue<Vector2>());
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            Look.Invoke(context.ReadValue<Vector2>(), isDeviceMouse(context));
        }

        private bool isDeviceMouse(InputAction.CallbackContext context) => context.control.device.name == "Mouse";

        public void OnFire(InputAction.CallbackContext context)
        {
            //noop
        }

        public void OnMouseControlCamera(InputAction.CallbackContext context)
        {
            switch (context.phase)
            {
                case InputActionPhase.Started:
                    EnableMouseControl.Invoke();
                    break;
                case InputActionPhase.Canceled:
                    DisableMouseControl.Invoke();
                    break;
            }
        }

        public void OnRun(InputAction.CallbackContext context)
        {
            //noop
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            //noop
        }
    }

}

