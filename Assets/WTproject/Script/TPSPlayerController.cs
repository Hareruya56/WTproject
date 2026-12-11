using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump")]
    [SerializeField] private float jumpPower = 3f;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform cameraTransform;

    private CharacterController _characterController;
    private Transform _transform;

    private Vector3 _moveVelocity;

    private InputAction _move;
    private InputAction _jump;

    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _transform = transform;

        var input = GetComponent<PlayerInput>();

        input.currentActionMap.Enable();

        _move = input.currentActionMap.FindAction("Move");
        _jump = input.currentActionMap.FindAction("Jump");
    }

    void Update()
    {
        Vector2 moveValue = _move.ReadValue<Vector2>();

        // カメラ基準の方向取得
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection =
            cameraForward * moveValue.y +
            cameraRight * moveValue.x;

        // プレイヤーを移動方向へ向ける
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            _transform.rotation = Quaternion.Slerp(
                _transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // 水平方向の移動
        _moveVelocity.x = moveDirection.x * moveSpeed;
        _moveVelocity.z = moveDirection.z * moveSpeed;

        // 接地時
        if (_characterController.isGrounded)
        {
            if (_moveVelocity.y < 0)
            {
                _moveVelocity.y = -2f;
            }

            if (_jump.WasPressedThisFrame())
            {
                Debug.Log("ジャンプ");
                _moveVelocity.y = jumpPower;
            }
        }
        else
        {
            _moveVelocity.y += Physics.gravity.y * Time.deltaTime;
        }

        // 移動
        _characterController.Move(_moveVelocity * Time.deltaTime);

        // Animator
        animator.SetBool("Air", !_characterController.isGrounded);

        float moveAmount =
            new Vector3(_moveVelocity.x, 0, _moveVelocity.z).magnitude;

        animator.SetFloat("MoveSpeed", moveAmount);
    }
}