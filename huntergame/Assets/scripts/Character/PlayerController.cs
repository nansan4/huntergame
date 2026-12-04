using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // We need this include to use the Input System package

public class PlayerController : MonoBehaviour
{
    #region Variables

    [Header("Player Input")]
    private PlayerInputActions playerInputActions; // This is the object that listens for inputs at the hardware level
    private Vector2 movementInput;

    [Header("Component / Object References")]
    [SerializeField] private BaseMovement baseMovement;

    #endregion

    #region Unity Functions

    // Awake is called before Start() when an object is created or when the level is loaded
    private void Awake()
    {
        // Set up our player actions in code
        // This class name is based on what you named your .inputactions asset
        playerInputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        // Here we can subscribe functions to our
        // input actions to make code occur when
        // our input actions occur
        SubscribeInputActions();

        // We need to enable our "Player" action map so Unity will listen for our input
        playerInputActions.Player.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        // Here we can unsubscribe our functions
        // from our input actions so our object
        // doesn't try to call functions after
        // it is destroyed
        UnsubscribeInputActions();

        // Disable all action maps
        playerInputActions.Player.Disable();
    }

    #endregion

    #region Custom Functions

    #region Input Handling

    private void SubscribeInputActions()
    {
        // Here we can bind our input actions to functions
        playerInputActions.Player.Move.started += MoveAction;
        playerInputActions.Player.Move.performed += MoveAction;
        playerInputActions.Player.Move.canceled += MoveAction;

        playerInputActions.Player.Jump.performed += JumpActionPerformed;
        playerInputActions.Player.Jump.canceled += JumpActionCanceled;

        playerInputActions.Player.Sprint.performed += SprintActionPerformed;
        playerInputActions.Player.Sprint.canceled += SprintActionCanceled;
    }

    private void UnsubscribeInputActions()
    {
        // It is important to unbind and actions that we bind
        // when our object is destroyed, or this can cause issues
        playerInputActions.Player.Move.started -= MoveAction;
        playerInputActions.Player.Move.performed -= MoveAction;
        playerInputActions.Player.Move.canceled -= MoveAction;

        playerInputActions.Player.Jump.performed -= JumpActionPerformed;
        playerInputActions.Player.Jump.canceled -= JumpActionCanceled;

        playerInputActions.Player.Sprint.performed -= SprintActionPerformed;
        playerInputActions.Player.Sprint.canceled -= SprintActionCanceled;
    }

    #endregion

    #region Input Actions

    private void MoveAction(InputAction.CallbackContext context)
    {
        // Read in the Vector2 of our player input.
        movementInput = context.ReadValue<Vector2>();

        baseMovement.SetMovementInput(movementInput);
    }

    private void JumpActionPerformed(InputAction.CallbackContext context)
    {
        baseMovement.Jump();
    }

    private void JumpActionCanceled(InputAction.CallbackContext context)
    {
        baseMovement.CancelJump();
    }

    private void SprintActionPerformed(InputAction.CallbackContext context)
    {
        baseMovement.StartSprinting();
    }

    private void SprintActionCanceled(InputAction.CallbackContext context)
    {
        baseMovement.StopSprinting();
    }

    #endregion

    #endregion
}