using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 8f;
    public float movementAcceleration = 35f;

    [Header("Прыжок")]
    public float jumpForce = 15f; 
    public float fallMultiplier = 2.5f; // Насколько сильно тянет вниз при падении
    
    [Tooltip("Насколько сильно режется скорость, если отпустить Пробел. 0 - падает камнем, 1 - летит до конца")]
    public float jumpCutMultiplier = 0.1f; 

    [Header("Тайминги")]
    public float coyoteTime = 0.1f;
    private float coyoteTimeCounter;

    public float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;

    [Header("Проверка земли")]
    public LayerMask groundLayer;
    
    private BoxCollider2D col;
    private Rigidbody2D rb;

    void Start()
    {
        // Лок FPS на 60 кадрах, чтобы не было лагов и фризов
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        // 1. СЧИТЫВАНИЕ ВВОДА (Новая система ввода)
        float moveInput = 0f;
        bool jumpPressedThisFrame = false;
        bool jumpReleasedThisFrame = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed) moveInput = 1f;
            else if (Keyboard.current.aKey.isPressed) moveInput = -1f;

            jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
            jumpReleasedThisFrame = Keyboard.current.spaceKey.wasReleasedThisFrame;
        }

        // 2. ПРОВЕРКА ЗЕМЛИ (Пускаем невидимый луч под ноги)
        bool isGrounded = Physics2D.BoxCast(col.bounds.center, col.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);

        // 3. ТАЙМЕРЫ: ВРЕМЯ КОЙОТА И БУФЕР ПРЫЖКА
        if (isGrounded) coyoteTimeCounter = coyoteTime;
        else coyoteTimeCounter -= Time.deltaTime;

        if (jumpPressedThisFrame) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        // 4. НАЧАЛО ПРЫЖКА
        if (coyoteTimeCounter > 0f && jumpBufferCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        // 5. МИКРО-ПРЫЖОК (Если легонько нажали и сразу отпустили пробел)
        if (jumpReleasedThisFrame && rb.linearVelocity.y > 0f)
        {
            // Резко гасим скорость полета вверх
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            coyoteTimeCounter = 0f;
        }

        // 6. УСКОРЕННОЕ ПАДЕНИЕ (Для ощущения тяжести)
        if (rb.linearVelocity.y < 0f)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }

        // 7. ПЛАВНОЕ ДВИЖЕНИЕ С ИНЕРЦИЕЙ (РАЗГОН И ТОРМОЖЕНИЕ)
        // Вычисляем скорость, к которой персонаж должен стремиться
        float targetSpeed = moveInput * moveSpeed;
        
        // Плавно приближаем текущую скорость к целевой
        float newXVelocity = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, movementAcceleration * Time.deltaTime);
        
        // Применяем высчитанную скорость
        rb.linearVelocity = new Vector2(newXVelocity, rb.linearVelocity.y);
        
        // 8. ПОВОРОТ ЧЕРЕЗ FLIPX
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (moveInput > 0f)
        {
            sr.flipX = false; // Смотрит вправо
        }
        else if (moveInput < 0f)
        {
            sr.flipX = true;  // Смотрит влево
        }
        
        
    }
}