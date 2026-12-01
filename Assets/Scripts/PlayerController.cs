using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private float force = 10f;
    [SerializeField] private GameController game;
    private Rigidbody body;
    private Vector2 movement;

    public void Configure(GameController controller) => game = controller;
    private void Awake() => body = GetComponent<Rigidbody>();
    private void Update() => movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    private void FixedUpdate()
    {
        if (!game.Finished) body.AddForce(new Vector3(movement.x, 0f, movement.y) * force);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Pickup pickup)) game.Collect(pickup);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<EnemyMovement>() != null) game.Lose();
    }
}
