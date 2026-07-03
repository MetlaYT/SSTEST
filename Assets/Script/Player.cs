using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 8f;

    [Header("Прыжок")]
    public float jumpForce = 14f;
    public float fallMultiplier = 2.5f; // Ускорение падения для "тяжести" персонажа
    
    [Header("Тайминги (Секреты управления)")]
    public float coyoteTime = 0.15f; // Сколько секунд можно прыгать после срыва с платформы
    private float coyoteTimeCounter;

    public float jumpBufferTime = 0.15f; // За сколько секунд до приземления засчитывать нажатие
    private float jumpBufferCounter;

    [Header("Проверка земли")]
    public LayerMask groundLayer; // Слой, который считается землей
    
    private BoxCollider2D col;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>(); // Теперь нам нужен доступ к коллайдеру
    }

    void Update()
    {
        // 1. СЧИТЫВАНИЕ ВВОДА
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

        // 2. ПРОВЕРКА ЗЕМЛИ (пускаем невидимый прямоугольник под ноги)
        // Он чуть-чуть шире и ниже центра персонажа
        bool isGrounded = Physics2D.BoxCast(col.bounds.center, col.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);

        // 3. ВРЕМЯ КОЙОТА
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime; // Пока на земле, таймер полон
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime; // В воздухе таймер убывает
        }

        // 4. БУФЕР ПРЫЖКА
        if (jumpPressedThisFrame)
        {
            jumpBufferCounter = jumpBufferTime; // Нажали пробел - завели таймер буфера
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime; // Со временем буфер "сгорает"
        }

        // 5. САМ ПРЫЖОК
        if (coyoteTimeCounter > 0f && jumpBufferCounter > 0f)
        {
            // Обнуляем скорость по Y перед прыжком, чтобы прыжок всегда был одинаковым
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            
            // Сбрасываем таймеры, чтобы не прыгнуть дважды
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        // 6. КОРОТКИЙ ПРЫЖОК (Если отпустили кнопку раньше времени)
        if (jumpReleasedThisFrame && rb.linearVelocity.y > 0f)
        {
            // Срезаем вертикальную скорость наполовину
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            coyoteTimeCounter = 0f;
        }

        // 7. УСКОРЕНИЕ ПАДЕНИЯ
        if (rb.linearVelocity.y < 0f)
        {
            // Когда летим вниз, добавляем дополнительную гравитацию
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }

        // 8. ДВИЖЕНИЕ ПО ОСИ X
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
}