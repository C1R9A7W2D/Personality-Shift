using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Player : MonoBehaviour
{
    [SerializeField]
    InputActionReference moveAction;
    [SerializeField]
    InputActionReference jumpAction;
    [SerializeField]
    InputActionReference worldSwitchAction;

    [SerializeField]
    private float speed;
    [SerializeField]
    private float jumpForce;
    [SerializeField]
    private float speedCoefficient;
    [SerializeField]
    private Text scoreText;
    private Vector2 velocity;
    private bool isGrounded;
    private float xMax;
    private Rigidbody2D rigidbody2d;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private int score;
    private float moveX;
    private bool isInWorld1 = true;

    GameObject[] world1Objects;
    GameObject[] world2Objects;

    private void Awake()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        xMax = Camera.main.orthographicSize * Camera.main.aspect;

        moveAction.action.Enable();
        jumpAction.action.Enable();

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
    }

    private void Jump()
    {
        //animator.SetInteger("State", 2);
        rigidbody2d.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
    }

    private void FixedUpdate()
    {
        rigidbody2d.linearVelocity = new Vector2(moveX * speed, rigidbody2d.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isGrounded && CollisionWithAnyWorld(collision))
        {
            isGrounded = collision.contacts.All(c => c.point.y < transform.position.y);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (CollisionWithAnyWorld(collision))
            isGrounded = !collision.contacts.All(c => c.point.y > transform.position.y);
    }

    private static bool CollisionWithAnyWorld(Collision2D collision)
    {
        return true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene("PrototypeScene");
    }
}
