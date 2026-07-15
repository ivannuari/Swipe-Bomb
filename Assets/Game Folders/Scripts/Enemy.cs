using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public EnemySO enemyData;

    [SerializeField] private GameObject hitFx; // fx kena damage (opsional)
    [SerializeField] private float _currentHealth;
    private bool _isDead;

    [SerializeField] private float attackRange;
    [SerializeField] private LayerMask playerMask;

    private NavMeshAgent _agent;
    private Animator _animator;
    private AnimationListener _listener;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _listener = GetComponentInChildren<AnimationListener>();
        _agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        _listener.OnAnimationPlayed += _listener_OnAnimationPlayed;

        _agent.SetDestination(Vector3.zero);
        _currentHealth = enemyData.enemyHp;
    }

    private void OnDestroy()
    {
        _listener.OnAnimationPlayed -= _listener_OnAnimationPlayed;
    }

    private void _listener_OnAnimationPlayed(string key)
    {
        if(key == "Die")
        {
            GameManager.Instance.GetUserEconomy().AddCurrencies(CurrenciesType.Coin, UnityEngine.Random.Range(0, 3));
            Destroy(gameObject);
        }
        if (key == "Boss Die")
        {
            GameController.Instance.BossDie();
        }
    }

    private void Update()
    {
        _animator.SetFloat("Move", _agent.velocity.magnitude);

        Collider[] hitPlayer = Physics.OverlapSphere(transform.position, attackRange, playerMask);
        foreach (Collider hit in hitPlayer)
        {
            Cannon _cannon = hit.GetComponent<Cannon>();
            if (_cannon != null)
            {
                GameController.Instance.TakeDamage(enemyData.enemyDamage);
                Destroy(gameObject);
            }
        }
    }

    public async void TakeDamage(float damage, Vector3 explosionPosition)
    {
        if (_isDead) return;

        _currentHealth -= damage;
        _animator.Play("Hit");

        if (hitFx != null)
            Instantiate(hitFx, transform.position, Quaternion.identity);

        ApplyKnockback(explosionPosition);

        if (_currentHealth <= 0f)
        {
            Die();
        }
        else
        {
            await Awaitable.WaitForSecondsAsync(enemyData.enemyReactionTime);
            if (_agent != null) { _agent.SetDestination(Vector3.zero); }
        }
    }

    private void ApplyKnockback(Vector3 explosionPosition)
    {
        Vector3 dir = transform.position - explosionPosition;
        dir.y = 0f;
        dir.Normalize();

        float knockbackDistance = 1.5f;
        Vector3 targetPos = transform.position + dir * knockbackDistance;

        if (NavMesh.SamplePosition(targetPos, out NavMeshHit navHit, knockbackDistance, NavMesh.AllAreas))
        {
            _agent.Warp(navHit.position);
        }
    }

    private void Die()
    {
        _isDead = true;
        _agent.isStopped = true;
        _animator.Play("Die");

        GameController.Instance.EnemyDie();
    }

    public void SetModifier(int currentLevel, int wavesNumber)
    {
        float speed = enemyData.enemySpeed;
        float modLevel = Mathf.Lerp(0.25f, 1f, wavesNumber / 10f);

        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = speed + modLevel;
    }

    public void SetBoss()
    {
        float speed = enemyData.enemySpeed;

        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = speed;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}