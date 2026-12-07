using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public enum gameStates
{
    PLAYING,
    PAUSED,
    GAMEOVER,
    NOBATTLE,
}

public class PlayerInputActions : MonoBehaviour
{
    [Header("Character Stats")]
    public float currentSpeed = 1f;
    public Vector2 CurrentVelocity { get; private set; }

    [Header("Referencias")]
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    public InputActionReference input;

    private void Awake()
    {
        input = new();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        input.Player.Move.performed += OnMovementPerformed;
        input.Player.Move.canceled += OnMovementCancelled;

        input.Player.Attack.performed += OnAttackPerformed;

        input.Enable();
    }

    private void OnDisable()
    {
        input.Player.Move.performed -= OnMovementPerformed;
        input.Player.Move.canceled -= OnMovementCancelled;

        input.Disable();
    }

    private void OnMovementPerformed(InputAction.CallbackContext value)
    {
        CurrentVelocity = value.ReadValue<Vector2>();
        CurrentVelocity.Normalize();
    }

    private void OnMovementCancelled(InputAction.CallbackContext value)
    {
        CurrentVelocity = Vector2.zero;
    }

    private void OnAttackPerformed(InputAction.CallbackContext value) { }
}