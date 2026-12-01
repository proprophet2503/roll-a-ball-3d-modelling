using UnityEngine;
using TMPro;

public sealed class GameController : MonoBehaviour
{
    [SerializeField] private Pickup[] pickups;
    [SerializeField] private PrismPulse pulse;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text resultText;
    private int nextPickup;
    private bool lost;
    public bool Finished => lost || nextPickup == pickups.Length;

    public void Configure(Pickup[] items) => pickups = items;
    public void ConfigurePulse(PrismPulse ability) => pulse = ability;
    public void ConfigureUI(TMP_Text score, TMP_Text result) { scoreText = score; resultText = result; }
    private void Start() { HighlightNext(); UpdateUI(); }

    public void Collect(Pickup pickup)
    {
        if (Finished || pickups[nextPickup] != pickup) return;
        pickup.gameObject.SetActive(false);
        nextPickup++;
        if (nextPickup % 3 == 0) pulse.Recharge();
        HighlightNext();
        UpdateUI();
    }

    public void Lose()
    {
        if (!Finished) { lost = true; UpdateUI(); }
    }

    private void HighlightNext()
    {
        for (int i = 0; i < pickups.Length; i++)
            pickups[i].SetActiveTarget(i == nextPickup);
    }

    private void UpdateUI()
    {
        scoreText.text = $"Pickups: {nextPickup} / {pickups.Length}";
        resultText.text = Finished ? (lost ? "You lose!" : "You win!") : "";
    }
}
