using UnityEngine;

public sealed class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    private Vector3 offset;
    public void Configure(Transform target) => player = target;
    private void Start() => offset = transform.position - player.position;
    private void LateUpdate() => transform.position = player.position + offset;
}
