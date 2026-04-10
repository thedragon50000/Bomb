using System;
using System.Xml.Schema;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[RequireComponent(typeof(Rigidbody2D))]
public class MovementController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 direction = Vector2.zero;
    public float speed = 5f;


    public InputActionAsset InputAsset;
    public InputActionMap dropBombAction;
    public InputActionReference BomberRef;
    public InputAction MoveAction;
    PlayerInput playerInput;

    [Header("Input")]
    public Key inputUp = Key.W;
    public Key inputDown = Key.S;
    public Key inputLeft = Key.A;
    public Key inputRight = Key.D;


    [Header("Sprites")]
    public AnimatedSpriteRenderer spriteRendererUp;
    public AnimatedSpriteRenderer spriteRendererDown;
    public AnimatedSpriteRenderer spriteRendererLeft;
    public AnimatedSpriteRenderer spriteRendererRight;
    public AnimatedSpriteRenderer spriteRendererDeath;
    private AnimatedSpriteRenderer activeSpriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        activeSpriteRenderer = spriteRendererDown;
        InputActionMap ss = InputAsset.actionMaps[0];

        playerInput = GetComponent<PlayerInput>();
    }

    void Start()
    {
        string k = InputControlPath.Combine(Keyboard.current, Key.CapsLock.ToString());
        Debug.Log($"Key.CapsLock: {InputControlPath.Combine(Keyboard.current, Key.CapsLock.ToString())}");


        KeyControl space = Keyboard.current.spaceKey;
        // 1. 找到你要改的那個 Action (如果是用 InputActionReference)
        // 2. 執行覆蓋 (針對第一個綁定 index 0)
        // 這會把原本的按鍵直接改成空白鍵
        MoveAction.ApplyBindingOverride(0, k);

        // 3. 如果原本是啟用的，記得重新 Enable 才會生效
        MoveAction.Enable();
    }

    private void RebindingInput()
    {
        print("rebinding.");
        InputActionMap bomber = playerInput.currentActionMap;
        // var a = bomber.actions[0];
        playerInput.SwitchCurrentActionMap("Bomber");
        MoveAction.PerformInteractiveRebinding().OnMatchWaitForAnother(0.1f).WithControlsExcluding("").WithCancelingThrough("").OnComplete(_ => { }).OnCancel(_ => { }).Start();
        throw new NotImplementedException();
    }

    private void Update()
    {
        // if (Input.GetKey(inputUp))
        // {
        //     SetDirection(Vector2.up, spriteRendererUp);
        // }
        // else if (Input.GetKey(inputDown))
        // {
        //     SetDirection(Vector2.down, spriteRendererDown);
        // }
        // else if (Input.GetKey(inputLeft))
        // {
        //     SetDirection(Vector2.left, spriteRendererLeft);
        // }
        // else if (Input.GetKey(inputRight))
        // {
        //     SetDirection(Vector2.right, spriteRendererRight);
        // }
        // else
        // {
        //     SetDirection(Vector2.zero, activeSpriteRenderer);
        // }
    }

    private void FixedUpdate()
    {
        Vector2 position = rb.position;
        Vector2 translation = speed * Time.fixedDeltaTime * direction;

        rb.MovePosition(position + translation);
    }

    private void SetDirection(Vector2 newDirection, AnimatedSpriteRenderer spriteRenderer)
    {
        direction = newDirection;

        spriteRendererUp.enabled = spriteRenderer == spriteRendererUp;
        spriteRendererDown.enabled = spriteRenderer == spriteRendererDown;
        spriteRendererLeft.enabled = spriteRenderer == spriteRendererLeft;
        spriteRendererRight.enabled = spriteRenderer == spriteRendererRight;

        activeSpriteRenderer = spriteRenderer;
        activeSpriteRenderer.idle = direction == Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Explosion"))
        {
            DeathSequence();
        }
    }

    private void DeathSequence()
    {
        enabled = false;
        GetComponent<BombController>().enabled = false;

        spriteRendererUp.enabled = false;
        spriteRendererDown.enabled = false;
        spriteRendererLeft.enabled = false;
        spriteRendererRight.enabled = false;
        spriteRendererDeath.enabled = true;

        Invoke(nameof(OnDeathSequenceEnded), 1.25f);
    }

    private void OnDeathSequenceEnded()
    {
        gameObject.SetActive(false);
        GameManager.Instance.CheckWinState();
    }

}
