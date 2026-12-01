using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private GameController game;
    private NavMeshAgent agent;
    private float stunnedUntil;
    private Renderer enemyRenderer;
    private MaterialPropertyBlock colorOverride;
    private bool shownStunned;
    public bool IsStunned => Time.time < stunnedUntil;
    public void Stun(float duration) => stunnedUntil = Mathf.Max(stunnedUntil, Time.time + duration);
    public void Configure(Transform player, GameController controller) { target = player; game = controller; }
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyRenderer = GetComponent<Renderer>();
        colorOverride = new MaterialPropertyBlock();
    }
    private IEnumerator Start()
    {
        yield return null;
        agent.enabled = true;
    }
    private void Update()
    {
        UpdateStunColor();
        if (!agent.enabled || !agent.isOnNavMesh) return;
        agent.isStopped = game.Finished || IsStunned;
        if (!agent.isStopped) agent.SetDestination(target.position);
    }

    private void UpdateStunColor()
    {
        if (shownStunned == IsStunned) return;
        shownStunned = IsStunned;
        colorOverride.Clear();
        if (shownStunned) colorOverride.SetColor("_Color", new Color(.25f, 1f, 1f));
        enemyRenderer.SetPropertyBlock(colorOverride);
    }
}
