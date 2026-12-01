using System.Net.Sockets;
using UnityEngine;
using UnityEngine.InputSystem;

public class DragScript2 : MonoBehaviour
{
    [SerializeField] InputActionReference pressAction;
    [SerializeField] InputActionReference pointAction;
    private Vector2 currentPos;
    private bool pressed;
    private LineRenderer lineRenderer;
    [SerializeField] private GameObject secondPoint;
    [SerializeField] private GameObject halfPoint;
    private void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }
    private void Update()
    {
        if (pressed == true)
        {
            transform.position = currentPos;
        }
        LineRender();

        halfPoint.transform.position = (transform.position + secondPoint.transform.position) / 2;
    }
    public void OnPress(InputAction.CallbackContext context)
    {
        if (Vector2.Distance(transform.position, currentPos) < 1)
        {
            pressed = true;
        }
    }
    public void OnRelease(InputAction.CallbackContext context)
    {
        pressed = false;
    }
    public void OnPoint(InputAction.CallbackContext context)
    {
        currentPos = Camera.main.ScreenToWorldPoint(pointAction.action.ReadValue<Vector2>());
    }
    private void LineRender()
    {
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, secondPoint.transform.position);
    }
    public void OnEnable()
    {
        pressAction.action.Enable();
        pointAction.action.Enable();

        pressAction.action.started += OnPress;
        pointAction.action.performed += OnPoint;
        pressAction.action.canceled += OnRelease;
    }
    public void OnDisable()
    {
        pressAction.action.Disable();
        pointAction.action.Disable();

        pressAction.action.canceled -= OnPress;
    }
}
