using Cinemachine;
using DG.Tweening;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace Player
{
    public class AimState : IPlayerState
    {
        PlayerController m_manager;
        private Cinemachine3rdPersonFollow _3rdPersonFollow;
        Vector2 animationVector;
        Vector2 movementVector;

        bool inStartUp;
        bool isMoving;
        bool m_aimInputState = true;

        List<Tween> cameraTweens = new();
        Coroutine swordRoutine;

        public AimState(PlayerController manager)
        {
            m_manager = manager;
            StateStart();
        }

        public void StateStart()
        {
            //Logger.LogMessage("Starting Aim State");

            m_manager.currentState = "Aim";
            //inStartUp = true;
            m_manager.Animator.SetBool("Aim", true);
            m_manager.ResetAnimParams();
            
            m_manager.inputHandler.Aim += OnAim;
            m_manager.inputHandler.UseCurrentItem += OnUseCurrentItem;
            m_manager.inputHandler.UseWeapon += OnUseWeapon;
            m_manager.inputHandler.Guard += OnGuard;
            m_manager.inputHandler.Step += OnStep;

            m_manager.eventBus.GetEvent(EventBus_Thea.EventId.EnableMovement).AddListener(CheckInputForStartupException);

            _3rdPersonFollow = CameraManager.instance.VirtualCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
            var tween = DOTween.To(
                () => _3rdPersonFollow.ShoulderOffset,
                e => _3rdPersonFollow.ShoulderOffset = e,
                m_manager.aimProperties.cameraPos,
                0.1f).Pause();
            tween.OnComplete(() => cameraTweens.Remove(tween));
            tween.Play();

            cameraTweens.Add(tween);
            if (!m_manager.GetComponent<PlayerInput>().currentActionMap.FindAction("Aim").IsPressed())
            {
                GoToFreeMovementState();
            }
        }

        /// <summary>
        /// Used to make entering and exiting stance more intuitive by checking if "Aim" is pressed after inputs are re-enabled at the end of the animation
        /// </summary>
        void CheckInputForStartupException()
        {
            if (!m_aimInputState)
            {
                GoToFreeMovementState();
            }
        }

        public void StateEnd()
        {
            m_manager.inputHandler.Aim -= OnAim;
            m_manager.inputHandler.UseCurrentItem -= OnUseCurrentItem;
            m_manager.inputHandler.UseWeapon -= OnUseWeapon;
            m_manager.inputHandler.Guard -= OnGuard;
            m_manager.inputHandler.Step -= OnStep;

            m_manager.eventBus.GetEvent(EventBus_Thea.EventId.EnableMovement).RemoveListener(CheckInputForStartupException);


            m_manager.Animator.SetBool("Guard", false);

            if (cameraTweens.Count > 0)
            {
                foreach (var tween in cameraTweens)
                {
                    tween?.Kill();
                }
            }

            DOTween.To(
                () => _3rdPersonFollow.ShoulderOffset,
                e => _3rdPersonFollow.ShoulderOffset = e,
                m_manager.sharedProperties.defaultCameraPos,
                0.1f);
        }

        public void StateUpdate()
        {
            Move();
            ControlCamera();
        }

        public void StateFixedUpdate()
        {

        }

        #region State Inputs

        private void Move()
        {
            if (!m_manager.canMove || m_manager.useRootMotion)
            {
                isMoving = false;
                m_manager.Animator.SetBool("IsMoving", isMoving);
                return;
            }

            m_manager.interactionHub.HighlightInteractable(m_manager.interactionHub.GetNearestInteractable());

            Vector2 targetVector = m_manager.inputHandler.moveVector;

            isMoving = m_manager.inputHandler.moveVector != Vector2.zero;
            float easeTime = isMoving ?
                Time.deltaTime * m_manager.aimProperties.accelerationStrength :
                Time.deltaTime * m_manager.aimProperties.decelerationStrength;

            Vector3 cameraForward = Camera.main.transform.forward;
            Vector3 cameraRight = Camera.main.transform.right;

            movementVector.x = Mathf.Lerp(movementVector.x, targetVector.x, easeTime);
            movementVector.y = Mathf.Lerp(movementVector.y, targetVector.y, easeTime);

            cameraForward.y = 0;
            cameraRight.y = 0;

            Vector3 forwardRelative = cameraForward * movementVector.y;
            Vector3 rightRelative = cameraRight * movementVector.x;

            Vector3 moveVector = forwardRelative + rightRelative;
            m_manager.controller.Move(moveVector * Time.deltaTime);

            AnimateMovement();
        }

        void AnimateMovement()
        {
            float easeTime = isMoving ? Time.deltaTime * m_manager.aimProperties.easeInAnimationStrength : Time.deltaTime * m_manager.aimProperties.easeOutAnimationStrength;
            animationVector.x = Mathf.Lerp(animationVector.x, m_manager.inputHandler.moveVector.x, easeTime);
            animationVector.y = Mathf.Lerp(animationVector.y, m_manager.inputHandler.moveVector.y, easeTime);

            m_manager.Animator.SetBool("IsMoving", m_manager.inputHandler.moveVector != Vector2.zero);
            m_manager.Animator.SetFloat("MovementX", animationVector.x);
            m_manager.Animator.SetFloat("MovementY", animationVector.y);
        }

        private void ControlCamera()
        {
            Vector2 inputVector = m_manager.inputHandler.lookVector.normalized;
            Vector3 currentPlayerRot = m_manager.playerTransform.rotation.eulerAngles;
            Vector3 newPlayerRot = currentPlayerRot + Vector3.up * inputVector.x * m_manager.aimProperties.rotateSpeed * Time.deltaTime;
            m_manager.playerTransform.rotation = Quaternion.Euler(newPlayerRot);

            Vector3 currentCameraFollowRot = m_manager.cameraFollow.rotation.eulerAngles;
            Vector3 newCameraFollowRot = currentCameraFollowRot + Vector3.right * -inputVector.y * m_manager.aimProperties.rotateSpeed * Time.deltaTime;
            //Logger.LogMessage(newCameraFollowRot);
            newCameraFollowRot.x = (newCameraFollowRot.x > 180) ? newCameraFollowRot.x - 360 : newCameraFollowRot.x;
            newCameraFollowRot.x = Mathf.Clamp(newCameraFollowRot.x, m_manager.aimProperties.minCameraVert, m_manager.aimProperties.maxCameraVert);
            m_manager.cameraFollow.rotation = Quaternion.Euler(newCameraFollowRot);
        }

        void OnAim(InputAction.CallbackContext context)
        {
            m_aimInputState = context.action.IsPressed();
            if(!context.action.IsPressed() && m_manager.listeningForInputs)
            {
                m_manager.Animator.ResetTrigger("Attack");
                GoToFreeMovementState();
            }
        }

        void GoToFreeMovementState()
        {
            m_manager.SetState(new FreeMovementState(m_manager));
            m_manager.Animator.SetBool("Aim", false);
            //m_manager.eventBus.InvokeEvent(EventBus_Thea.EventId.SwordDisappear);
        }

        void OnUseCurrentItem(InputAction.CallbackContext context)
        {
            if (m_manager.inventory.GetCount() < 1) return;
			m_manager.Animator.SetBool("UseItem", context.control.IsPressed());
		}

        void OnUseWeapon(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                m_manager.Animator.SetTrigger("Attack");
            }
        }

        void OnGuard(InputAction.CallbackContext context)
        {
            if (!m_manager.listeningForInputs)
            {
                return;
            }

            if (context.performed)
            {
                m_manager.Animator.SetBool("Guard", true);
            }

            if (context.canceled)
            {
                m_manager.Animator.SetBool("Guard", false);
                m_manager.Animator.ResetTrigger("Attack");
            }
        }

        void OnStep(InputAction.CallbackContext context)
        {
            if (!m_manager.listeningForInputs)
            {
                return;
            }

            if (context.performed)
            {
                //Use raw input data instead so the player can buffer their dodge direction
                int vectorCheck = Mathf.Abs(m_manager.inputHandler.moveVector.x) - Mathf.Abs(m_manager.inputHandler.moveVector.y) > 0 ? 
                    1 * Mathf.Sign(m_manager.inputHandler.moveVector.x) > 0 ? 2 : 4 : 
                    1 * Mathf.Sign(m_manager.inputHandler.moveVector.y) > 0 ? 1 : 3;

                m_manager.Animator.SetInteger("Step", vectorCheck);
            }

            if (context.canceled)
            {
                m_manager.Animator.SetInteger("Step", 0);
            }
        }
        #endregion
    }
}