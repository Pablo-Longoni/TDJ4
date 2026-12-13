using TMPro;
using UnityEngine;

public class TotalStarsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _starsText;

    private void Start()
    {
        UpdateStars();
    }

    public void UpdateStars()
    {
        int totalStars = StarSystem.GetTotalStars();

        _starsText.text = "STARS: " + totalStars;
    }
}
