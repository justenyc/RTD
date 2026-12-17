using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Player
{
    public class PlayerController : MonoBehaviour
    {
        public string currentState;
        IPlayerState m_currentState;

        [Header("References")]
        [SerializeField] CharacterController m_controller;
        [SerializeField] Animator m_animator;
        [SerializeField] InputHandler m_inputHandler;
        [SerializeField] InteractionHub m_interactionHub;
        [SerializeField] Inventory m_inventory;
        [SerializeField] Transform m_playerTransform;
        [SerializeField] Transform m_cameraFollow;
        [SerializeField] Transform m_cameraTarget;
        [SerializeField] Transform m_throwPoint;
        [SerializeField] RigidbodyThrower m_rigidbodyThrower;
        [SerializeField] Status m_status;
        [SerializeField] AttackDB_SO m_attackDB;
        [SerializeField] EventBus_Thea m_eventBus;
        [SerializeField] Orb m_orb;

        [Header("State Properties")]
        [SerializeField] MovementProperties m_freeMovementProperties;
        [SerializeField] AimProperties m_aimProperties;
        [SerializeField] SprintProperties m_sprintProperties;
        [SerializeField] SharedProperties m_sharedProperties;
        [SerializeField] bool m_canMove;
        [SerializeField] bool m_useRootMotion;
        [SerializeField] bool m_listeningForInputs;
        [SerializeField] bool m_canItemSwap = true;
        [SerializeField] bool m_canThrow;
        public Vector2 animationVector;
        public Vector2 movementVector;
        public bool isMoving = true;

        #region Public References

        public CharacterController controller => m_controller;
        public Animator Animator => m_animator;
        public InputHandler inputHandler => m_inputHandler;
        public InteractionHub interactionHub => m_interactionHub;
        public Inventory inventory => m_inventory;
        public Transform playerTransform => m_playerTransform;
        public Transform cameraFollow => m_cameraFollow;
        public Transform cameraTarget => m_cameraTarget;
        public Transform throwPoint => m_throwPoint;
        public RigidbodyThrower rigidbodyThrower => m_rigidbodyThrower;
        public Status status => m_status;
        public MovementProperties freeMovementProperties => m_freeMovementProperties;
        public AimProperties aimProperties => m_aimProperties;
        public SharedProperties sharedProperties => m_sharedProperties;
        public SprintProperties sprintProperties => m_sprintProperties;
        public EventBus_Thea eventBus => m_eventBus;
        public Orb orb => m_orb;
        public bool canMove => m_canMove;
        public bool useRootMotion => m_useRootMotion;
        public bool listeningForInputs => m_listeningForInputs;
        public bool canThrow => m_canThrow;
        public bool hasOrb = true;
        #endregion

        #region State Properties

        [System.Serializable]
        public class MovementProperties
        {
            public float moveSpeed = 1;
            public float cameraRotateSpeed = 1;
            [Tooltip("How strong the rotation of the camera needs to be before the player stops moving and only rotates. A.K.A \"The Leon Shuffle\"")]
            public float leonShuffleThreshold = 100f;
            public float accelerationStrength = 1;
            public float decelerationStrength = 1;
            public float easeInAnimationStrength = 1;
            public float easeOutAnimationStrength = 1;
            public float maxCameraVert = 75f;
            public float minCameraVert = -75f;
            public float orbInteractRange = 3f;
        }
        
        [System.Serializable]
        public class AimProperties
        {
            public float moveSpeed = 1;
            public float rotateSpeed = 1;
            public float accelerationStrength = 1;
            public float decelerationStrength = 1;
            public float easeInAnimationStrength = 1;
            public float easeOutAnimationStrength = 1;
            public Vector3 cameraPos = new Vector3(1, -0.4f, 0.5f);
            public float maxCameraVert = 75f;
            public float minCameraVert = -75f;
            public float throwStrength = 10f;
            public int currentAttackindex = -1;
            [Range(0.1f,1)]
            public float guardStrength = 0.5f;
        }

        [System.Serializable]
        public class SprintProperties
        {
            public float sprintSpeed = 4f;
            public float cameraRotateSpeed = 50f;
            public float cameraResetSpeed = 0.1f;
            public float sprintRotateSpeed = 1;
        }

        [System.Serializable]
        public class SharedProperties
        {
            public Vector3 defaultCameraPos = new Vector3(1, -0.4f, -0.5f);
        }

        #endregion

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            inputHandler.CycleItemNext += CycleItemNext;
            inputHandler.CycleItemPrev += CycleItemPrev;
            inputHandler.OpenMenu += OnOpenMenu;

            m_currentState = new FreeMovementState(this);
        }

        private void Update()
        {
            m_controller.Move(-Vector3.up * 9.81f);
            m_currentState.StateUpdate();
        }

        private void FixedUpdate()
        {
            m_currentState.StateFixedUpdate();
        }

        public void OnAnimatorMove()
        {
            // Check if the animator has valid root motion data this frame
            if (m_animator)
            {
                // Extract the velocity calculated by the animation
                Vector3 velocity = m_animator.deltaPosition / Time.deltaTime;

                // Add gravity manually if your script doesn't handle it elsewhere
                velocity.y += Physics.gravity.y * Time.deltaTime;

                // Move the controller using the animation's exact speed
                m_controller.Move(velocity * Time.deltaTime);

                // Match the rotation change from the animation
                //transform.rotation *= anim.deltaRotation;
            }
        }


        #region EventBus Methods
        // Set in inspector. Used by EventBus_Thea

        public void SetCanMove(bool b)
        {
            m_canMove = b;
        }

        public void SetListeningForInputs(bool b)
        {
            m_listeningForInputs = b;
        }

        public void SetCanThrow(bool b)
        {
            m_canThrow = b;
        }

        //public void SetUseRootMotion(bool b)
        //{
        //    m_useRootMotion = b;
        //}

        public void SetCanItemSwap(bool b)
        {
            m_canItemSwap = b;
        }
        #endregion
        
        public void OnChangeCurrentHealth(Status s)
        {
            InGameUiManager.instance.UpdateHealthBar(s);
        }

        public void CycleItemPrev(InputAction.CallbackContext context)
        {
            if(context.performed && m_canItemSwap)
            {
                inventory.MoveCurrentItemIndex(-1);
            }
        }

        public void CycleItemNext(InputAction.CallbackContext context)
        {
            if(context.performed && m_canItemSwap)
            {
                inventory.MoveCurrentItemIndex(1);
            }
        }


        public void OnOpenMenu(InputAction.CallbackContext context)
        {
            GameStateManager.instance.IsPaused = !GameStateManager.instance.IsPaused;
            InGameUiManager.instance.OpenPauseMenu(GameStateManager.instance.IsPaused);
        }

        public void SetState(IPlayerState newState)
        {
            m_currentState.StateEnd();
            m_currentState = newState;
        }

        public void SetCurrentAttackIndex(int index)
        {
            if(index < 0 || index >= m_attackDB.GetDbLength())
            {
                Logger.LogError($"Invalid index: {index} - SCAI110");
                return;
            }

            m_aimProperties.currentAttackindex = index;
        }

        public void OnHit(Hurtbox hurtbox)
        {
            string a = m_animator.GetCurrentAnimatorClipInfo(0)[0].clip.name;
            //Logger.LogMessage(a);
            Hitbox.Args args = m_attackDB.GetArgsByName(a);

            if(args != null)
                hurtbox.PostOnHurt(m_status.GenerateHbArgs(args));
        }

        public void OnHurt(Hitbox.Args args)
        {
            if (Animator.GetBool("Guard") && IsInFront(transform, args.transform))
            { 
                Hitbox.Args newArgs = new Hitbox.ArgsBuilder()
                    .WithName(args.name)
                    .WithPower(args.power * (1 - aimProperties.guardStrength))
                    .WithKnockback(args.knockback * (1 - aimProperties.guardStrength))
                    .WithDamageType(args.damageType)
                    .WithExceptions(args.exceptions)
                    .Build();

                status.TakeDamage(newArgs);
                Animator.SetTrigger("Hurt");
                return;
            }

            Animator.SetBool("Guard", false);
            Animator.SetTrigger("Hurt");
            status.TakeDamage(args);
        }

        bool IsInFront(Transform observer, Transform target)
        {
            Vector3 directionToTarget = target.position - observer.position;
            float dot = Vector3.Dot(observer.forward, directionToTarget);

            Logger.LogMessage($"{dot}");
            return dot > 0f; // > 0 is in front, < 0 is behind, 0 is directly to the side
        }

        public void OnDeath()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
        }

        public void ResetAnimParams()
        {
            movementVector = Vector2.zero;
            animationVector = Vector2.zero;
        }

        public void ResetInputListeners()
        {
            m_listeningForInputs = true;
            m_canItemSwap = true;
            m_canMove = true;
            m_canThrow = true;
        }

        public void ThrowCurrentItem()
        {
            var itemToThrow = inventory.GetCurrentItem();
            Vector3 throwDir = (Camera.main.transform.forward.normalized * aimProperties.throwStrength) - (rigidbodyThrower.transform.right + -Camera.main.transform.right);

            itemToThrow.Throw(rigidbodyThrower, throwDir, aimProperties.throwStrength, onSuccessCallback: () => inventory.AddOrRemoveItemFromInventory(itemToThrow, -1));
            return;
        }

        public void UseCurrentItem()
        {
            var itemToUse = inventory.GetCurrentItem();
            itemToUse.Use(this.gameObject, (go) => inventory.AddOrRemoveItemFromInventory(itemToUse, -1));
            return;
        }
    }
}