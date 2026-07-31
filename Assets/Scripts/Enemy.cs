using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Collider playerCollider { get; set; }
    Rigidbody rb;
    public  float moveSpeed = 10;
    public float hp = 1;
    [SerializeField] float invincibleTime = 0.1f;
    [SerializeField] float invincibleTimeMax = 0.5f;
    [SerializeField] float knockbackSpeed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        var subVec = playerCollider.bounds.center - rb.position;
        subVec.y = 0;
        rb.linearVelocity = subVec.normalized * moveSpeed;

        var direction = playerCollider.bounds.center - rb.position;

        bool isSeenPlayer = true;

        // 無敵時間を減らす
        if (invincibleTime > 0)
        {
            invincibleTime -= Time.deltaTime;
        }

        if (Physics.Raycast(rb.position, direction.normalized,
            out var hitInfo))
        {
            if (isSeenPlayer && invincibleTime <= 0)
            {
                // プレイヤー以外の障害物に当たった場合は見えない1
                isSeenPlayer = false;
            }
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        var attackObj = collision.gameObject.GetComponent<AttackObject>();
        if (attackObj != null && invincibleTime <= 0)
        {
            hp -= attackObj.power;
            invincibleTime = invincibleTimeMax;
            if (hp <= 0)
            {
                Destroy(gameObject);
            }
        }
        if (attackObj != null)
        {
            hp -= attackObj.power;
            if (hp <= 0)
            {
                Destroy(gameObject);
            }
            // ノックバック
            var dir = transform.position - collision.transform.position;
            dir.y = 0;
            var knockbackVec = dir.normalized * knockbackSpeed;
            rb.linearVelocity = knockbackVec;
        }
    }
}
