using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ShikakuInput : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
	public UnityEvent<float> OnZoomed;
	public event UnityAction OnHighlightStart;
	public event UnityAction OnHighlightEnd;

	public bool CanHighlight { get; private set; }

	private InputSystem_Actions.PlayerActions m_playerActions;
	private float m_zoomValue = 1f;
	private float m_zoomSpeed = 0.01f;

	private void Awake()
	{
		InputSystem_Actions inputActions = new InputSystem_Actions();
		m_playerActions = inputActions.Player;
		m_playerActions.SetCallbacks(this);
	}

	private void OnEnable()
	{
		m_playerActions.Enable();
	}

	private void OnDisable()
	{
		m_playerActions.Disable();
	}

	public void OnHighlight(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			CanHighlight = true;
			OnHighlightStart?.Invoke();
		}
		else if (context.canceled)
		{
			CanHighlight = false;
			OnHighlightEnd?.Invoke();
		}
	}

	public void OnZoom(InputAction.CallbackContext context)
	{
		m_zoomValue = Mathf.Clamp(
			m_zoomValue + context.ReadValue<float>() * m_zoomSpeed,
			0,
			1);
		OnZoomed?.Invoke(m_zoomValue);
	}

	public Vector2 GetPointerPosition() => Pointer.current.position.value;

	public void OnTrackPointerPosition(InputAction.CallbackContext context)
	{

	}
}