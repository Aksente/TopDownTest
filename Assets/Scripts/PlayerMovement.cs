using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public enum MoveMode { Free360, EightDirections }

    [Header("Движение")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private MoveMode moveMode = MoveMode.Free360;

    [Header("Анимация")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("В спрайтах нет левой стороны - зеркалим правую")]
    [SerializeField] private bool flipForLeft = true;

    private Rigidbody2D rb;
    private Vector2 input;
    private Vector2 facing = Vector2.down; // всегда одно из 4 направлений

    private static readonly int HorizontalHash = Animator.StringToHash("Horizontal");
    private static readonly int VerticalHash = Animator.StringToHash("Vertical");
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        ReadInput();
        UpdateFacing();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + input * moveSpeed * Time.fixedDeltaTime);
    }

    private void ReadInput()
    {
        if (moveMode == MoveMode.Free360)
        {
            input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);
        }
        else
        {
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = input.normalized;
        }
    }

    // Из любого вектора получаем одну из 4 сторон
    private void UpdateFacing()
    {
        if (input.sqrMagnitude < 0.01f) return;

        float ax = Mathf.Abs(input.x);
        float ay = Mathf.Abs(input.y);

        // >= : при идеальной диагонали приоритет у горизонтали
        if (ax >= ay)
            facing = new Vector2(Mathf.Sign(input.x), 0f);
        else
            facing = new Vector2(0f, Mathf.Sign(input.y));
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        float h = flipForLeft ? Mathf.Abs(facing.x) : facing.x;

        animator.SetFloat(HorizontalHash, h);
        animator.SetFloat(VerticalHash, facing.y);
        animator.SetFloat(SpeedHash, input.sqrMagnitude);

        if (flipForLeft && spriteRenderer != null && Mathf.Abs(facing.x) > 0.01f)
            spriteRenderer.flipX = facing.x < 0f;
    }
}

