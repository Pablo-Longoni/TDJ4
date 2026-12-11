using UnityEngine;
public class StarSystem : MonoBehaviour
{
    [SerializeField] private PlayerTransformation _flipsUsed;

    [Header("Star thresholds")]
    [SerializeField, Range(0f, 1f)]
    private float _twoStarsThreshold = 0.5f;

    [SerializeField]
    private int _earnedStars;

    private int _totalStars;

    private void Start()
    {
        _flipsUsed = FindAnyObjectByType<PlayerTransformation>();
    }

    public void GiveStars()
    {
        int used = _flipsUsed._currentTrans;
        int total = _flipsUsed._totalAmountOfFlips;

        // Caso especial: el nivel no requiere ningún flip.
        if (total <= 0)
        {
            _earnedStars = (used == 0) ? 3 : 1;
        }
        else
        {
            float usageRatio = (float)used / total;

            if (usageRatio <= 1f)
            {
                _earnedStars = 3;
            }
            else if (usageRatio <= 1f + _twoStarsThreshold)
            {
                _earnedStars = 2;
            }
            else
            {
                _earnedStars = 1;
            }
        }

        SaveLevelStars();

        Debug.Log(
            $"Flips utilizados: {used}/{total}. " +
            $"Estrellas obtenidas: {_earnedStars}"
        );
    }

    private void SaveLevelStars()
    {
        // CurrentLevel contiene el índice de la escena del nivel.
        int level = PlayerPrefs.GetInt("CurrentLevel", 0);

        string levelKey = "LevelStars_" + level;

        // Estrellas que ya tenía guardadas ese nivel.
        int previousStars = PlayerPrefs.GetInt(levelKey, 0);

        // Solamente guardamos si consiguió mejorar su resultado.
        if (_earnedStars > previousStars)
        {
            int difference = _earnedStars - previousStars;

            // Actualizamos las estrellas individuales.
            PlayerPrefs.SetInt(levelKey, _earnedStars);

            // Sumamos únicamente la diferencia al total.
            _totalStars = PlayerPrefs.GetInt("TotalStars", 0);
            _totalStars += difference;

            PlayerPrefs.SetInt("TotalStars", _totalStars);

            PlayerPrefs.Save();

            Debug.Log($"Nivel {level}: {previousStars} -> {_earnedStars} estrellas. " + $"Total acumulado: {_totalStars}");
        }
        else
        {
            _totalStars = PlayerPrefs.GetInt("TotalStars", 0);

            Debug.Log($"No se mejoró el resultado. " + $"Estrellas actuales: {_earnedStars}. " + $"Mejor resultado: {previousStars}. " + $"Total acumulado: {_totalStars}");
        }
    }

    public int GetEarnedStars()
    {
        return _earnedStars;
    }

    public static int GetTotalStars()
    {
        return PlayerPrefs.GetInt("TotalStars", 0);
    }

    public static int GetLevelStars(int level)
    {
        return PlayerPrefs.GetInt("LevelStars_" + level, 0);
    }

    public static bool HasEnoughStars(int requiredStars)
    {
        return GetTotalStars() >= requiredStars;
    }
}
