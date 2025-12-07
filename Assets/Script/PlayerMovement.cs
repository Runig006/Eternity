using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float coyoteTime = 0.15f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivityX = 100f;
    [SerializeField] private float mouseSensitivityY = 100f;
    [SerializeField] private float verticalLimit = 80f;
    [SerializeField] private Transform cam;
    
    [Header("Wall Jump")]
    [SerializeField] private float wallCheckDistance = 0.8f;
    [SerializeField] private LayerMask wallMask;

    //Controls
    private CharacterController controller;
    private PlayerInput input;
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;

    //Current
    private float verticalSpeed = 0.0f;
    private float pitch = 0f;
    private float coyoteTimeLeft = 0f;
    private bool wasGrounded = false;

    //Wall Jump
    private GameObject currentWall;
    private GameObject lastWallJump;

    // Public properties for PlatformManager
    public float MoveSpeed => this.moveSpeed;
    public float JumpHeight => this.jumpHeight;
    public float Gravity => this.gravity;
    public float WallCheckDistance => this.wallCheckDistance;
    public LayerMask WallMask => this.wallMask;

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    public void RestartCamera()
    {
        this.cam.localRotation = Quaternion.Euler(0f, 0f, 0f);
    }

    private void Awake()
    {
        this.input = this.GetComponent<PlayerInput>();
        this.moveAction = this.input.actions.FindAction("Move");
        this.lookAction = this.input.actions.FindAction("Look");
        this.jumpAction = this.input.actions.FindAction("Jump");

        this.controller = this.GetComponent<CharacterController>();
    }
    
    private void Update()
    {
        this.HandleLook();
        this.HandleMovement();
    }

    private void HandleLook()
    {
        Vector2 look = this.lookAction.ReadValue<Vector2>();

        if (Mathf.Abs(look.x) > 50f || Mathf.Abs(look.y) > 50f)
        {
            //Avoid imposible "mouse shake"
            return;
        }

        float mouseX = look.x * this.mouseSensitivityX * Time.deltaTime;
        float mouseY = look.y * this.mouseSensitivityY * Time.deltaTime;

        this.transform.Rotate(0f, mouseX, 0f);

        this.pitch -= mouseY;
        this.pitch = Mathf.Clamp(this.pitch, -this.verticalLimit, this.verticalLimit);
        this.cam.localRotation = Quaternion.Euler(this.pitch, 0f, 0f);
    }

    #region Movement
    private void HandleMovement()
    {
        Vector2 inputVec = this.moveAction.ReadValue<Vector2>();
        Vector3 move = (this.transform.right * inputVec.x) + (this.transform.forward * inputVec.y);
        if (move.sqrMagnitude > 1f){
            move.Normalize();
        }

        this.UpdateCoyoteTime();
        this.HandleJump();
        this.ApplyGravity();

        Vector3 horizontal = move * this.moveSpeed;

        Vector3 finalVel = new Vector3(horizontal.x, this.verticalSpeed, horizontal.z);
        this.controller.Move(finalVel * Time.deltaTime);
    }

    private void UpdateCoyoteTime()
    {
        bool isGrounded = this.controller.isGrounded;
        
        if (this.wasGrounded && !isGrounded)
        {
            this.coyoteTimeLeft = this.coyoteTime;
        }
        
        if (isGrounded)
        {
            this.coyoteTimeLeft = 0f;
        }
        else
        {
            this.coyoteTimeLeft -= Time.deltaTime;
            if (this.coyoteTimeLeft < 0f)
            {
                this.coyoteTimeLeft = 0f;
            }
        }
        
        this.wasGrounded = isGrounded;
    }

    private Collider FindWall()
    {
        Collider[] cols = Physics.OverlapSphere(this.transform.position, this.wallCheckDistance, wallMask);
        if (cols.Length == 0)
        {
            return null;
        }

        Collider closest = cols[0];
        float minDistance = float.MaxValue;

        for (int i = 1; i < cols.Length; i++)
        {
            Vector3 p = cols[i].ClosestPoint(this.transform.position);
            float sq = (p - this.transform.position).sqrMagnitude;
            if (sq < minDistance)
            {
                minDistance = sq;
                closest = cols[i];
            }
        }
        return closest;
    }

    private void HandleJump()
    {
        if (!this.jumpAction.triggered){
            return;
        }

        // Normal Jump
        if (this.controller.isGrounded || this.coyoteTimeLeft > 0f)
        {
            this.verticalSpeed = Mathf.Sqrt(this.jumpHeight * -2f * this.gravity);
            this.coyoteTimeLeft = 0f;
            this.lastWallJump = null;
            return;
        }

        // Wall Jump
        Collider nearWallCollider = this.FindWall();
        GameObject nearWall = nearWallCollider?.gameObject;
        
        if (nearWall != null && nearWall != this.lastWallJump)
        {
            this.verticalSpeed = Mathf.Sqrt(this.jumpHeight * -2f * this.gravity);
            this.lastWallJump = nearWall;
            this.currentWall = nearWall;
        }
    }

    private void ApplyGravity()
    {
        this.verticalSpeed += this.gravity * Time.deltaTime;

        if (this.controller.isGrounded && this.verticalSpeed < 0f)
        {
            this.verticalSpeed = -2f;
            this.lastWallJump = null;
        }
    }
    #endregion
}
