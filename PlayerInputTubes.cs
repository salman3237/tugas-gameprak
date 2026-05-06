using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerInputTubes : MonoBehaviour
{
    public float moveSpeed = 5f;
    public TMP_Text inputValueText;

    [Header("Rotation Setting")]
    public bool rotateToMoveDirection = true;
    public bool spriteFacesUp = false;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current == null) return;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            moveInput.x = -1;

        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            moveInput.x = 1;

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            moveInput.y = -1;

        else if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            moveInput.y = 1;

        moveInput = moveInput.normalized;

        if (inputValueText != null)
        {
            inputValueText.text =
                "Input X : " + moveInput.x.ToString("F1") +
                "\nInput Y : " + moveInput.y.ToString("F1");
        }

        if (rotateToMoveDirection && moveInput != Vector2.zero)
        {
            float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;

            if (spriteFacesUp)
                angle -= 90f;

            rb.rotation = angle;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
}