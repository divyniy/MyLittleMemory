using UnityEngine;

public class PlayerController : MonoBehaviour, IService
{
    [SerializeField] private PlayerConfigWraper config;
    private PlayerMover mover;

    private void Start()
    {
        
    }

    private void FixedUpdate()
    {
        mover.FixedUpdate();
    }
    private void Update()
    {
        mover.Update();
    }
    private void LateUpdate()
    {
        mover.LateUpdate();
    }
    public void SetFreeze()
    {
        mover.ChangeFreeze(!mover.isFreezed);
    }

    public void Init()
    {
        if(config == null)
        {
            config = Resources.Load<PlayerConfigWraper>("PlayerConfig");
        }

        mover = new PlayerMover(config.data, transform);
        mover.ChangeCursor(true);
    }
}

public class PlayerMover
{
    private PlayerConfig config;
    private Transform player;
    private Transform camera;

    private Rigidbody rb;

    private float xMove;
    private float yMove;

    private float currentSpeed;

    private float xMouse;
    private float yMouse;
    private bool freezed;

    public PlayerMover(PlayerConfig config, Transform player)
    {
        this.config = config;
        this.player = player;
        rb = player.GetComponent<Rigidbody>();

        freezed = false;

        camera = player.GetComponentInChildren<Camera>().transform;
    }
    public void Update()
    {
        if(freezed) return;

        MyInput();
    }
    public void FixedUpdate()
    {
        Move();
    }
    public void LateUpdate()
    {
        Look();
    }
    private void Move()
    {
        Vector3 currentDirection = camera.forward * yMove + xMove * camera.right;
        Vector3 moveDirection = Vector3.ClampMagnitude(currentDirection, 1) * currentSpeed;
        
        if(!IsGrounded) moveDirection.y = -25;
        else moveDirection.y = 0;

        rb.linearVelocity =  moveDirection ;
    }
    private void Look()
    {
        camera.rotation = Quaternion.Euler(new Vector3(yMouse,xMouse,0));
    }
    private void MyInput()
    {
        xMove = Input.GetAxisRaw("Horizontal");
        yMove = Input.GetAxisRaw("Vertical");

        xMouse += Input.GetAxis("Mouse X") * config.sensivity;
        yMouse -= Input.GetAxis("Mouse Y") * config.sensivity;

        yMouse = Mathf.Clamp(yMouse, -90, 90);

        currentSpeed = Input.GetKey(KeyCode.LeftShift) ? config.runningSpeed : config.speed;
    }
    public void ChangeFreeze(bool newState)
    {
        freezed = newState;
    }
    public void ChangeCursor(bool newState)
    {
        Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.Confined;
    }
    private bool IsGrounded => Physics.Raycast(rb.position, -player.up, 2);
    public bool isFreezed => freezed;
}



[System.Serializable]
public class PlayerConfig
{
    public float speed;
    public float sensivity;
    public float runningSpeed;
}