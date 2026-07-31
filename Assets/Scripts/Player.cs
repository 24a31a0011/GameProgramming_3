using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float speedMax;
    [SerializeField] float groundaccel;
    [SerializeField] float airaccel;
    [SerializeField] float rotateSpeed;
    [SerializeField] Animator animator;
    [SerializeField] float jumpSpeed;
    [SerializeField] float groundNormalYMin = 0.7f;
    [SerializeField] float groundDamping = 8f;
    [SerializeField] float airDamping = 0.5f;
    [SerializeField] GameObject firePrefab;
    [SerializeField] float fireSpeed;
    [SerializeField] Vector3 fireOffset;

    PlayerInput playerInput;
    Rigidbody rb;
    Vector3 rotateTarget;
    bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        rb.sleepThreshold = -1;
    }

    private void FixedUpdate()
    {
        // 減衰を地上と空中で変える
        if (isGrounded)
        {
            rb.linearDamping = groundDamping;
        }
        else
        {
            rb.linearDamping = airDamping;
        }

        // 物理計算中に接地判定を行うため、一旦ここで false にしておく
        isGrounded = false;
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (var contact in collision.contacts)
        {
            if (contact.normal.y >= groundNormalYMin)
            {
                isGrounded = true;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        var accelVec = playerInput.actions["Move"].ReadValue<Vector2>();

        var cameraDir = playerInput.camera.transform.forward;
        cameraDir.y = 0;
        cameraDir = cameraDir.normalized;

        var cameraRight = playerInput.camera.transform.right;

        float currentaccel;

        if (isGrounded)
        {
            currentaccel = groundaccel;
        }
        else
        {
            currentaccel = airaccel;
        }

        var groundaccelVec3D =
            cameraDir * accelVec.y * currentaccel
            + cameraRight * accelVec.x * groundaccel;
        rb.AddForce(groundaccelVec3D, ForceMode.Acceleration);

        // プレイヤーの向きを変える
        if(groundaccelVec3D != Vector3.zero)
        {
            rotateTarget = groundaccelVec3D.normalized;
        }

        // 前方向をコピーしておく
        Vector3 forward = transform.forward;

        // 上方向を固定
        transform.up = Vector3.up;

        // 前方向をターゲットに向かって補間
        transform.forward =
            Vector3.Slerp(forward, rotateTarget, rotateSpeed * Time.deltaTime);

        // アニメーターのMoveSpeedパラメータに Rigidbody の移動速度の大きさを与える
        Vector3 velocityXZ = rb.linearVelocity;
        velocityXZ.y = 0;
        animator.SetFloat("MoveSpeed", velocityXZ.magnitude);

        // ジャンプ
        if (playerInput.actions["Jump"].WasPressedThisFrame()&& isGrounded)
        {
            Vector3 jumpVec = new Vector3(0, jumpSpeed, 0);
            rb.AddForce(jumpVec, ForceMode.VelocityChange);
        }

        // 攻撃
        if (playerInput.actions["Attack"].WasPressedThisFrame())
        {
            var position = transform.position + transform.TransformVector(fireOffset);
            var fireObj = Object.Instantiate(firePrefab, position, transform.rotation);
            var fireRB = fireObj.GetComponent<Rigidbody>();
            if (fireRB != null)
            {
                fireRB.linearVelocity = transform.forward * fireSpeed;
            }
        }
    }
}
