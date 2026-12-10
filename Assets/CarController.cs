using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    private float steeringInput = 0;
    private float throttleInput = 0;

    private InputActionControlls controlls;
    private Rigidbody2D carRb;
    public ParticleSystem smoke;
    [SerializeField] public float throttleForce = 15;
    [SerializeField] private float steeringForce = 5;
    public AudioSource engineStart;
    public AudioSource engineRuning;

    [SerializeField, Range(0, 1)] private float handBrakeLinearDamping = 0.5f;
    [SerializeField, Range(0, 1)] private float handBrakeAngularDamping = 0.5f;
    private float defaultLinearDamping = 5;
    private float deafaultAngularDamping = 5;
    [SerializeField] private float steeringSmoothTime = 0.1f; 
    private float steeringVelocity = 0f;
    private float currentSteering = 0f;

    [SerializeField] private bool isPlayerA = true;

    private void Awake()
    {
        controlls = new InputActionControlls();
        carRb = GetComponent<Rigidbody2D>();

        defaultLinearDamping = carRb.linearDamping;
        deafaultAngularDamping = carRb.angularDamping;
    }

    private void OnEnable()
    {
        controlls.Enable();
        if (isPlayerA)
        {
            SetupPlayerAInputs();
        }
        else
        {
            SetupPlayerBInputs();
        }
    }

    private void OnDisable()
    {
        controlls.Disable();
        if (isPlayerA)
        {
            RemovePlayerAInputs();
        }
        else
        {
            RemovePlayerBInputs();
        }
    }

    void Start()
    {
        engineStart.playOnAwake = true;
        engineRuning.Pause();
    }

    void Update()
    {
        if (carRb.linearVelocity.y <= 0 && carRb.linearVelocity.x == 0)
        {
            smoke.Stop();
        } 
        else if (carRb.linearVelocity.y > 0 && carRb.linearVelocity.x > 0)
        {
            smoke.Play();
        }

        if (carRb.linearVelocity.magnitude > 0.1f) 
        {
            if (!engineRuning.isPlaying)
            {
                engineRuning.Play();
            }
        }
        /*else
        {
            if (engineRuning.isPlaying)
            {
                engineRuning.Pause();
            }
        }*/
    }

    private void SetupPlayerAInputs()
    {
        controlls.PlayerA.Steering.performed += OnSteeringPressed;
        controlls.PlayerA.Steering.canceled += OnSteerinRealesed;
        controlls.PlayerA.Throttle.performed += OnThrottlePressed;
        controlls.PlayerA.Throttle.canceled += OnThrottleReleased;
        controlls.PlayerA.Handbrake.performed += OnHandBrakePressed;
        controlls.PlayerA.Handbrake.canceled += OnHandBrakeReleased;
    }

    private void RemovePlayerAInputs()
    {
        controlls.PlayerA.Steering.performed -= OnSteeringPressed;
        controlls.PlayerA.Steering.canceled -= OnSteerinRealesed;
        controlls.PlayerA.Throttle.performed -= OnThrottlePressed;
        controlls.PlayerA.Throttle.canceled -= OnThrottleReleased;
        controlls.PlayerA.Handbrake.performed -= OnHandBrakePressed;
        controlls.PlayerA.Handbrake.canceled -= OnHandBrakeReleased;
    }

    private void SetupPlayerBInputs()
    {
        controlls.PlayerB.Steering.performed += OnSteeringPressed;
        controlls.PlayerB.Steering.canceled += OnSteerinRealesed;
        controlls.PlayerB.Throttle.performed += OnThrottlePressed;
        controlls.PlayerB.Throttle.canceled += OnThrottleReleased;
        controlls.PlayerB.Handbrake.performed += OnHandBrakePressed;
        controlls.PlayerB.Handbrake.canceled += OnHandBrakeReleased;
    }

    private void RemovePlayerBInputs()
    {
        controlls.PlayerB.Steering.performed -= OnSteeringPressed;
        controlls.PlayerB.Steering.canceled -= OnSteerinRealesed;
        controlls.PlayerB.Throttle.performed -= OnThrottlePressed;
        controlls.PlayerB.Throttle.canceled -= OnThrottleReleased;
        controlls.PlayerB.Handbrake.performed -= OnHandBrakePressed;
        controlls.PlayerB.Handbrake.canceled -= OnHandBrakeReleased;
    }
    private void OnHandBrakeReleased(InputAction.CallbackContext context)
    {
        carRb.linearDamping = defaultLinearDamping;
        carRb.angularDamping = deafaultAngularDamping;
    }

    private void OnHandBrakePressed(InputAction.CallbackContext context)
    {
        carRb.linearDamping = defaultLinearDamping * handBrakeLinearDamping;
        carRb.angularDamping = deafaultAngularDamping * handBrakeAngularDamping;
    }

    private void OnSteerinRealesed(InputAction.CallbackContext context)
    {
        steeringInput = 0;
    }

    private void OnThrottlePressed(InputAction.CallbackContext context)
    {
        throttleInput = context.ReadValue<float>();
    }

    private void OnThrottleReleased(InputAction.CallbackContext context)
    {
        throttleInput = 0;
    }

    private void OnSteeringPressed(InputAction.CallbackContext context)
    {
        steeringInput = context.ReadValue<float>();
    }

    private void FixedUpdate()
    {
        carRb.AddForce(transform.up * throttleInput * throttleForce);
        currentSteering = Mathf.SmoothDamp(currentSteering, steeringInput, ref steeringVelocity, steeringSmoothTime);
        carRb.AddTorque(currentSteering * steeringForce);
    }
}