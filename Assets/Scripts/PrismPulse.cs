using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PrismPulse : MonoBehaviour
{
    private const int MaximumCharges = 3;
    private const float Radius = 4f;
    private const float StunSeconds = 2.5f;
    private const float AnimationSeconds = .6f;
    private const int Segments = 64;

    [SerializeField] private GameController game;
    [SerializeField] private EnemyMovement enemy;
    [SerializeField] private TMP_Text chargeText;
    [SerializeField] private Material ringMaterial;
    private int charges = 1;
    private float animationStarted = float.NegativeInfinity;
    private LineRenderer ring;
    public int Charges => charges;

    public void Configure(GameController controller, EnemyMovement target, TMP_Text text, Material material)
    {
        game = controller;
        enemy = target;
        chargeText = text;
        ringMaterial = material;
    }

    private void Awake()
    {
        var ringObject = new GameObject("Prism Pulse Ring");
        ring = ringObject.AddComponent<LineRenderer>();
        ring.material = ringMaterial;
        ring.positionCount = Segments;
        ring.loop = true;
        ring.widthMultiplier = .12f;
        ring.enabled = false;
        UpdateText();
    }

    private void OnDestroy()
    {
        if (ring != null) Destroy(ring.gameObject);
    }

    private void OnPulse(InputValue value)
    {
        if (value.isPressed) TryActivate();
    }

    public void TryActivate()
    {
        if (charges == 0 || game.Finished) return;
        charges--;
        animationStarted = Time.time;
        if (Vector3.Distance(transform.position, enemy.transform.position) <= Radius)
            enemy.Stun(StunSeconds);
        UpdateText();
    }

    public void Recharge()
    {
        charges = Mathf.Min(MaximumCharges, charges + 1);
        UpdateText();
    }

    private void UpdateText() => chargeText.text = $"Prism Pulse [E]: {charges} / {MaximumCharges}    (+1 every 3 pickups)";

    private void Update()
    {
        float progress = (Time.time - animationStarted) / AnimationSeconds;
        ring.enabled = progress >= 0f && progress < 1f;
        if (!ring.enabled) return;
        float radius = Mathf.Lerp(.35f, Radius, progress);
        var center = new Vector3(transform.position.x, .12f, transform.position.z);
        for (int i = 0; i < Segments; i++)
        {
            float angle = 2f * Mathf.PI * i / Segments;
            ring.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
    }
}
