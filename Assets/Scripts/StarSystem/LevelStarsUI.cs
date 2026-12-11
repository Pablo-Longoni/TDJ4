using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelStarsUI : MonoBehaviour
{
    [SerializeField] private int _levelNumber;
    [SerializeField] private Image[] _stars;
    [SerializeField] private TextMeshProUGUI _starText;
    private void Start()
    {
        UpdateStars();
    }

    public void UpdateStars()
    {
        int earnedStars = StarSystem.GetLevelStars(_levelNumber);

        _starText.text = earnedStars + "/3";

     /*   for (int i = 0; i < _stars.Length; i++)
        {
            _stars[i].enabled = i < earnedStars;
        }*/
    }
}
