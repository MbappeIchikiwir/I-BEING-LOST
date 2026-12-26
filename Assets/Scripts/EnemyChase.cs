using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 2.5f; // Lebih lambat sedikit dari Player
    public float despawnDistance = 30f; // Hapus jika terlalu jauh dari Player

    [HideInInspector]
    public Transform player;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Otomatis mencari objek dengan Tag "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // Optimasi Unlimited Map: Hapus musuh jika tertinggal terlalu jauh
        if (Vector2.Distance(transform.position, player.position) > despawnDistance)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // 1. Hitung arah menuju Player
        Vector2 direction = (player.position - transform.position).normalized;

        // 2. Gerakkan musuh ke arah Player
        rb.linearVelocity = direction * moveSpeed; 
        // (Gunakan rb.linearVelocity jika memakai Unity 6)
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Sementara pakai Debug.Log sebelum kita buat Health System
            Debug.Log("Player terkena serangan Enemy!");
        }
    }
}