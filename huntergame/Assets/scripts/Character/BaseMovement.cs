using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This is the base BaseMovement class. It contains useful parameters
/// and functions that any character would want to have access to in order to move.
/// 
/// This class is abstract, and should be inherited from.
/// </summary>

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public abstract class BaseMovement : MonoBehaviour
{
    #region Variables

    [Header("Character - Ground Movement")]
    [Tooltip("The current max move speed of this character.")]
    public float currentMaxSpeed = 4f;

    [Header("Character - Air Movement")]
    [Tooltip("The amount of power used by this character to jump.")]
    [SerializeField] protected float jumpForce = 6f;

    [Header("Character - Character Input")]
    [Tooltip("The 2D movement input from the controller.")]
    protected Vector2 movementInput;
    [Tooltip("The 3D direction in which this character should move.")]
    protected Vector3 movementDirection;

    [Header("Character - Component/Object References")]
    [SerializeField] protected Animator animator;
    [SerializeField] protected CapsuleCollider capsuleCollider;
    [SerializeField] protected Rigidbody rigidbody;
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected Transform characterModel;

    #endregion

    #region Unity Functions



    #endregion

    #region Custom Functions

    #region Input

    // Virtual functions can have base implementations
    public virtual void SetMovementInput(Vector2 moveInput)
    {
        // Set the value of this Movement script's movement input
        movementInput = moveInput;
    }

    #endregion

    #region Movement

    // All child classes MUST (mandatory) implement this function, thus abstract
    protected abstract void MoveCharacter();

    // All child classes CAN (optional) implement this function, thus virtual
    protected virtual void RotateCharacter()
    {
        // Do nothing
    }

    public virtual void Jump()
    {
        // Do nothing
    }

    public virtual void CancelJump()
    {
        // Do nothing
    }

    public virtual void StartSprinting()
    {
        // Do nothing
    }

    public virtual void StopSprinting()
    {
        // Do nothing
    }

    #endregion

    #endregion
}