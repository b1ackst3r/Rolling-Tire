using System.Collections;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float speedIncreaseRate = 0.5f;
    public float maxSpeed = 25f;
    public float laneDistance = 3f;
    public float jumpForce = 2f;
    public float gravity = -40f;
    public float slideDuration = 0.8f;
    public Animator animator;

    private int currentLane = 1;
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isSliding = false;
    private float slideTimer = 0f;
    private Vector3 normalCenter;
    private Vector3 normalSize;
    private Vector3 slideCenter;
    private Vector3 slideSize;
    private Vector2 startTouchPos;
    private Vector2 endTouchPos;
    private float swipeThreshold = 50f;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        normalCenter = controller.center;
        normalSize = new Vector3(controller.radius, controller.height, controller.radius);
        slideCenter = new Vector3(controller.center.x, controller.center.y / 3f, controller.center.z);
        slideSize = new Vector3(controller.radius, controller.height / 3f, controller.radius);
    }
    void Update()
    {
        animator.SetBool("isGameStarted", true);
        HandleSwipe();
        HandleKeyboard();

        if(isSliding)
        {
            slideTimer += Time.deltaTime;
            if (slideTimer <= 0f)
            {
                StopSlide();
            }
        }
        animator.SetBool("isSliding", isSliding);
        Vector3 move = Vector3.forward * forwardSpeed;

        isGrounded = controller.isGrounded;
        animator.SetBool("isGrounded", isGrounded);
        {
            velocity.y = -2f;
        }

        Vector3 targetPosition = transform.position.z * Vector3.forward;

        if (currentLane == 0)
            targetPosition += Vector3.left * laneDistance;
        else if (currentLane == 2)
            targetPosition += Vector3.right * laneDistance;

        Vector3 diff = targetPosition - transform.position;
        move.x = diff.x * 10f;

        velocity.y += gravity * Time.deltaTime;

        controller.Move((move + velocity) * Time.deltaTime);

        if (forwardSpeed < maxSpeed)
        {
            forwardSpeed += speedIncreaseRate * Time.deltaTime;
        }
    }
    void HandleKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            MoveLane(-1);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            MoveLane(1);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            Slide();
        }
    }
    void HandleSwipe()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            startTouchPos = touch.position;
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            endTouchPos = touch.position;
            Vector2 delta = endTouchPos - startTouchPos;

            if (delta.magnitude < swipeThreshold)
                return;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                if (delta.x > 0)
                    MoveLane(1);
                else
                    MoveLane(-1);
            }
            else
            {
                if (delta.y > 0)
                    Jump();
                else
                    Slide();
            }
        }
    }
    void MoveLane(int direction)
    {
        currentLane += direction;
        currentLane = Mathf.Clamp(currentLane, 0, 2);
    }

    void Jump()
    {
        if (isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
    }
    void Slide()
    {
        if (!isSliding && isGrounded)
        {
            isSliding = true;
            slideTimer = slideDuration;
            controller.height = controller.height / 3f;
            controller.center = slideCenter;
        }
    }
    void StopSlide()
    {
        isSliding = false;
        controller.height = normalSize.y;
        controller.center = normalCenter;
    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.tag == "Obstacle")
        {
            PlayerManager.gameOver = true;
        }
    }
}