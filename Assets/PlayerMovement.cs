using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    public float jumpForce = 7f;
    public KeyCode sprintKey = KeyCode.Q;
    public float sprintMultiplier = 1.8f;
    public float staminaMax = 100f;
    public float staminaDrainSeconds = 6f;
    public float staminaRegenSeconds = 20f;

    private Rigidbody rb;
    private bool isGrounded = true;
    private float stamina;
    private RectTransform staminaFill;
    private const float StaminaBarWidth = 260f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        stamina = staminaMax;
        CreateStaminaBar();
        UpdateStaminaBar();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        float x = Input.GetAxis("Horizontal");
        float z = -Input.GetAxis("Vertical");
        bool isMoving = Mathf.Abs(x) > 0.01f || Mathf.Abs(z) > 0.01f;
        bool isSprinting = Input.GetKey(sprintKey) && isMoving && stamina > 0f;
        float currentSpeed = isSprinting ? speed * sprintMultiplier : speed;

        transform.Translate(x * currentSpeed * Time.deltaTime, z * currentSpeed * Time.deltaTime, 0);

        UpdateStamina(isSprinting);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Plane" || collision.gameObject.name == "Bucket Shop" || collision.gameObject.name == "Sink")
        {
            isGrounded = true;
        }
    }

    void UpdateStamina(bool isSprinting)
    {
        if (isSprinting)
        {
            stamina -= (staminaMax / staminaDrainSeconds) * Time.deltaTime;
        }
        else
        {
            stamina += (staminaMax / staminaRegenSeconds) * Time.deltaTime;
        }

        stamina = Mathf.Clamp(stamina, 0f, staminaMax);
        UpdateStaminaBar();
    }

    void UpdateStaminaBar()
    {
        if (staminaFill == null)
            return;

        float fillAmount = stamina / staminaMax;
        staminaFill.sizeDelta = new Vector2(StaminaBarWidth * fillAmount, 0f);
    }

    void CreateStaminaBar()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
            return;

        GameObject barBackground = new GameObject("StaminaBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        barBackground.transform.SetParent(canvas.transform, false);

        RectTransform backgroundRect = barBackground.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0.5f, 1f);
        backgroundRect.anchorMax = new Vector2(0.5f, 1f);
        backgroundRect.pivot = new Vector2(0.5f, 1f);
        backgroundRect.anchoredPosition = new Vector2(0f, -20f);
        backgroundRect.sizeDelta = new Vector2(StaminaBarWidth, 24f);

        Image backgroundImage = barBackground.GetComponent<Image>();
        backgroundImage.color = new Color(0f, 0f, 0f, 0.55f);

        GameObject fillObject = new GameObject("StaminaFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fillObject.transform.SetParent(barBackground.transform, false);

        staminaFill = fillObject.GetComponent<RectTransform>();
        staminaFill.anchorMin = new Vector2(0f, 0f);
        staminaFill.anchorMax = new Vector2(0f, 1f);
        staminaFill.pivot = new Vector2(0f, 0.5f);
        staminaFill.anchoredPosition = Vector2.zero;
        staminaFill.sizeDelta = new Vector2(StaminaBarWidth, 0f);

        Image fillImage = fillObject.GetComponent<Image>();
        fillImage.color = new Color(0.15f, 0.85f, 0.35f, 0.95f);
    }
}
