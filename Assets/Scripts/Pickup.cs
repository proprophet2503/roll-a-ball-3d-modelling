using UnityEngine;

public sealed class Pickup : MonoBehaviour
{
    [SerializeField] private Material activeMaterial;
    [SerializeField] private Material waitingMaterial;
    private Renderer objectRenderer;

    public void Configure(Material active, Material waiting)
    {
        activeMaterial = active;
        waitingMaterial = waiting;
    }

    public void SetActiveTarget(bool active)
    {
        if (objectRenderer == null) objectRenderer = GetComponent<Renderer>();
        objectRenderer.sharedMaterial = active ? activeMaterial : waitingMaterial;
    }

    private void Update() => transform.Rotate(15f * Time.deltaTime, 45f * Time.deltaTime, 30f * Time.deltaTime);
}
