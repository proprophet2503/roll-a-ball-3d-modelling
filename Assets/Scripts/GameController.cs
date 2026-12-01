using UnityEngine;

public sealed class GameController : MonoBehaviour
{
    [SerializeField] private Pickup[] pickups;
    private int nextPickup;
    private bool lost;
    public bool Finished => lost || nextPickup == pickups.Length;

    public void Configure(Pickup[] items) => pickups = items;
    private void Start() => HighlightNext();

    public void Collect(Pickup pickup)
    {
        if (Finished || pickups[nextPickup] != pickup) return;
        pickup.gameObject.SetActive(false);
        nextPickup++;
        HighlightNext();
    }

    public void Lose()
    {
        if (!Finished) lost = true;
    }

    private void HighlightNext()
    {
        for (int i = 0; i < pickups.Length; i++)
            pickups[i].SetActiveTarget(i == nextPickup);
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.skin.label.normal.textColor = Color.white;
        GUI.Label(new Rect(18, 15, 550, 35), $"Pickups: {nextPickup} / {pickups.Length}");
        GUI.Label(new Rect(18, 50, 650, 35), "WASD / arrows: roll    Collect the bright pickup first");
        if (Finished)
            GUI.Label(new Rect(Screen.width / 2f - 100, 80, 400, 45), lost ? "You lose!" : "You win!");
    }
}
