using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField]
    InputActionReference moveAction;
    [SerializeField]
    InputActionReference jumpAction;
    [SerializeField]
    InputActionReference worldSwitchAction;
    [SerializeField]
    InputActionReference rollAction;

    [SerializeField]
    private float speed;
    [SerializeField]
    private float jumpForce;
    [SerializeField]
    private float rollForce;
    [SerializeField]
    private Text scoreText;
    private Rigidbody2D rigidbody2d;
    private Animator animator;
    private float moveX;
    private bool isInWorld1 = true;
    private bool isGrounded;
    private bool isRolling = false;

    private GameObject[] world1Objects;
    private GameObject[] world2Objects;

    private void Awake()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        moveAction.action.Enable();
        jumpAction.action.Enable();
        rollAction.action.Enable();

        world1Objects = GameObject.FindGameObjectsWithTag("World 1");
        world2Objects = GameObject.FindGameObjectsWithTag("World 2");
    }

    private void Start()
    {
        foreach (var obj in world2Objects)
            obj.SetActive(false);
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null)
            return;

        moveX = moveAction.action.ReadValue<Vector2>().x;

        if (jumpAction.action.WasPressedThisFrame() && isGrounded)
            Jump();

        if (worldSwitchAction.action.WasPressedThisFrame())
            SwitchWorld();

        if (rollAction.action.WasPressedThisFrame() && !isRolling)
            Roll();
    }

    private void Jump()
    {
        //animator.SetInteger("State", 2);
        rigidbody2d.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
    }

    private void SwitchWorld()
    {
        if (isInWorld1)
        {
            foreach (var obj in world1Objects)
                obj.SetActive(false);
            foreach (var obj in world2Objects)
                obj.SetActive(true);
        }
        else
        {
            foreach (var obj in world1Objects)
                obj.SetActive(true);
            foreach (var obj in world2Objects)
                obj.SetActive(false);
        }

        isInWorld1 = !isInWorld1;
    }

    private void Roll()
    {
        StartCoroutine(RollAction(1f));
    }

    private IEnumerator RollAction(float interval)
    {
        StartRolling();
        yield return new WaitForSeconds(interval);
        FinishRolling();
    }

    private void StartRolling()
    {
        isRolling = true;

        if (isGrounded)
            GroundRoll();

        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y / 2);
    }

    private void GroundRoll()
    {
        rigidbody2d.linearVelocity = new Vector2(0, rigidbody2d.linearVelocity.y);
        Vector3 direction = moveX >= 0 ? transform.right : -transform.right;
        rigidbody2d.AddForce(direction * rollForce, ForceMode2D.Impulse);
    }

    private void FinishRolling()
    {
        isRolling = false;
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 2);
    }

    private void FixedUpdate()
    {
        if (!isRolling)
            rigidbody2d.linearVelocity = new Vector2(moveX * speed, rigidbody2d.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isGrounded)
        {
            isGrounded = collision.contacts.All(c => c.point.y < transform.position.y);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = !collision.contacts.All(c => c.point.y > transform.position.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "Level Finish")
            SceneManager.LoadScene("RollRewardPrototypeScene");
    }
}
