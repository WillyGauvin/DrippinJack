using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

[DefaultExecutionOrder(-100)]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    public enum ActionMap
    {
        Player,
        UI,
    }

    private PlayerControls m_controller;

    private Action<InputAction.CallbackContext> moveInputCallback;
    private Action<InputAction.CallbackContext> moveInputCancelledCallback;

    private Action<InputAction.CallbackContext> interactCallback;

    private Action<InputAction.CallbackContext> toggleMovementCallback;
    private Action<InputAction.CallbackContext> pauseCallback;

    public Vector2 moveInput = Vector2.zero;

    public static event Action OnToggleMovement;
    public static event Action OnInteract;

    [SerializeField] private Ragdoll ragdoll;

    private void Awake()
    {
        Instance = this;

        m_controller = new PlayerControls();
        m_controller.Player.Enable();

        moveInputCallback = ctx => SetInput(ctx.ReadValue<Vector2>());
        moveInputCancelledCallback = ctx => SetInput(Vector2.zero);
        toggleMovementCallback = ctx => ToggleMovement();
        pauseCallback = ctx => PauseGame();
        interactCallback = ctx => Interact();
    }

    private void OnEnable()
    {
        m_controller.Player.Move.performed += moveInputCallback;
        m_controller.Player.Move.canceled += moveInputCancelledCallback;
        m_controller.Player.Carry.performed += toggleMovementCallback;
        m_controller.Player.RagDoll.performed += ToggleRagDoll;
        m_controller.Player.Pause.performed += pauseCallback;
        m_controller.Player.Interact.performed += interactCallback;
    }

    private void OnDisable()
    {
        m_controller.Player.Move.performed -= moveInputCallback;
        m_controller.Player.Move.canceled -= moveInputCancelledCallback;
        m_controller.Player.Carry.performed -= toggleMovementCallback;
        m_controller.Player.RagDoll.performed -= ToggleRagDoll;
        m_controller.Player.Pause.performed -= pauseCallback;
        m_controller.Player.Interact.performed -= interactCallback;
    }

    private void OnDestroy()
    {
        if (m_controller != null)
        {
            m_controller.Player.Disable();
            m_controller.UI.Disable();
            m_controller.Dispose();
        }
    }

    private void SetInput(Vector2 input)
    {
        moveInput = input;
    }

    private void ToggleMovement()
    {
        OnToggleMovement?.Invoke();
    }

    private void ToggleRagDoll(InputAction.CallbackContext ctx)
    {
        ragdoll.TriggerRagdoll(Vector3.right * 5.0f, ragdoll.transform.position + Vector3.up);
    }

    public void SetActionMap(ActionMap map)
    {
        m_controller.Disable();

        switch (map)
        {
            case ActionMap.Player:
                m_controller.Player.Enable();
                break;

            case ActionMap.UI:
                m_controller.UI.Enable();
                break;
        }
    }

    private void PauseGame()
    {
        if (MenuManager.Instance != null)
            MenuManager.Instance.Pause();
    }

    private void Interact()
    {
        OnInteract?.Invoke();
    }
}
