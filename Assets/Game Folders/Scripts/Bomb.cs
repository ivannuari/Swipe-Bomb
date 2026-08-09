using System;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] private BombSO data;
    [SerializeField] private LayerMask enemyLayer; // set layer "Enemy" di inspector

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetData(BombSO activeBomb)
    {
        data = activeBomb;
    }

    public void Shoot(Vector3 force)
    {
        rb.AddForce(force, ForceMode.Impulse);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            Explode();
        }
    }

    private void Explode()
    {
        GameController _controller = GameController.Instance;
        Instantiate(GameController.Instance.GetExplotionFx(), transform.position, Quaternion.identity);

        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, _controller.GetBombExplotion(), enemyLayer);
        foreach (Collider hit in hitEnemies)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(_controller.GetBombDamage(), transform.position);
            }
        }

        Destroy(gameObject);
    }

    // Biar radius kelihatan di Scene view saat bomb prefab dipilih
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, data.combat.explotionRadius);
    }
}