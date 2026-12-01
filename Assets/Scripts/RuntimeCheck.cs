using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public sealed class RuntimeCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod]
    private static void StartCheck()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-rollball-test") >= 0)
            new GameObject("Runtime Check").AddComponent<RuntimeCheck>();
    }

    private IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);
        yield return new WaitForSeconds(1f);
        var game = Object.FindAnyObjectByType<GameController>();
        var player = Object.FindAnyObjectByType<PlayerController>();
        var agent = Object.FindAnyObjectByType<NavMeshAgent>();
        var items = Object.FindObjectsByType<Pickup>(FindObjectsSortMode.None).OrderBy(x => x.name).ToArray();
        if (!agent.isOnNavMesh) throw new System.Exception("TEST: Agent not on NavMesh");
        var before = agent.transform.position;
        yield return new WaitForSeconds(2f);
        if (Vector3.Distance(before, agent.transform.position) < .1f) throw new System.Exception("TEST: Enemy did not move");
        var pulse = Object.FindAnyObjectByType<PrismPulse>();
        var enemy = Object.FindAnyObjectByType<EnemyMovement>();
        if (pulse.Charges != 1) throw new System.Exception("TEST: Incorrect starting charges");
        player.transform.position = enemy.transform.position + new Vector3(6f, 0f, 0f);
        Physics.SyncTransforms();
        pulse.TryActivate();
        if (pulse.Charges != 0 || enemy.IsStunned) throw new System.Exception("TEST: Out-of-range pulse failed");
        pulse.Recharge();
        player.transform.position = enemy.transform.position + new Vector3(2f, 0f, 0f);
        Physics.SyncTransforms();
        pulse.TryActivate();
        if (pulse.Charges != 0 || !enemy.IsStunned) throw new System.Exception("TEST: Pulse did not stun enemy");
        pulse.TryActivate();
        if (pulse.Charges != 0) throw new System.Exception("TEST: Pulse allowed negative charges");
        player.GetComponent<Rigidbody>().position = new Vector3(-7f, .5f, -7f);
        yield return new WaitForSeconds(.2f);
        if (!agent.isStopped) throw new System.Exception("TEST: Stunned agent still moving");
        yield return new WaitForSeconds(2.8f);
        if (enemy.IsStunned || agent.isStopped) throw new System.Exception("TEST: Stun did not expire");
        Debug.Log("TEST_PULSE_OK");
        agent.enabled = false;
        yield return Touch(player, items[1]);
        if (!items[1].gameObject.activeSelf) throw new System.Exception("TEST: Wrong pickup accepted");
        foreach (var item in items)
        {
            yield return Touch(player, item);
            if (item.gameObject.activeSelf) throw new System.Exception("TEST: Pickup trigger failed: " + item.name);
        }
        if (!game.Finished) throw new System.Exception("TEST: Win failed");
        if (pulse.Charges != 3) throw new System.Exception("TEST: Pulse recharge or charge limit failed");
        Debug.Log("TEST_WIN_OK");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        yield return new WaitForSeconds(13f);
        game = Object.FindAnyObjectByType<GameController>();
        if (!game.Finished) throw new System.Exception("TEST: Enemy collision did not cause loss");
        Debug.Log("TEST_LOSE_OK");
        Application.Quit();
    }

    private static IEnumerator Touch(PlayerController player, Pickup item)
    {
        var body = player.GetComponent<Rigidbody>();
        body.linearVelocity = Vector3.zero;
        body.position = new Vector3(0f, 2f, 0f);
        yield return new WaitForFixedUpdate();
        body.linearVelocity = Vector3.zero;
        body.position = item.transform.position;
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
    }
}
