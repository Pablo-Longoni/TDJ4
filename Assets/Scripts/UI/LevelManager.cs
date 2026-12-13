using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static int _currentLevel;
    public static int _unlockedLevels;
    public Button[] _levelButtons;

    [Header("Level group blockers")]
    [SerializeField] private GameObject _groupBlocker2;
    [SerializeField] private GameObject _groupBlocker3;
    [SerializeField] private GameObject _groupBlocker4;

    [Header("Amount to unlock groups")]
    [SerializeField] private int _amountForGroup2;
    [SerializeField] private int _amountForGroup3;
    [SerializeField] private int _amountForGroup4;

    public void onClickLevel(int level)
    {
        _currentLevel = level + 1; // el +1 es porque se agregó el splash al indice
        PlayerPrefs.SetInt("CurrentLevel", _currentLevel); 
        Debug.Log("n° del indice es: " + _currentLevel);
        PlayerPrefs.Save();
        SceneManager.LoadScene(_currentLevel);
    }

    void Start()
    {

        _unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 0);
        Debug.Log("Unlocked levels al iniciar: " + _unlockedLevels);
        UnlockGroup();

        for (int i = 0; i < _levelButtons.Length; i++)
        {
            // Verificar si el nivel está desbloqueado
            bool isUnlocked = i <= _unlockedLevels;

            // Configurar interacción
            _levelButtons[i].interactable = isUnlocked;

            // SOLUCIÓN: Desactivar navegación para niveles bloqueados
            Navigation nav = _levelButtons[i].navigation;
            nav.mode = isUnlocked ? Navigation.Mode.Automatic : Navigation.Mode.None;
            _levelButtons[i].navigation = nav;

            // Opcional: Cambiar visual de botones bloqueados
            // Puedes descomentar esto si quieres que se vean diferentes
            /*
            if (!isUnlocked)
            {
                // Cambiar alpha o color
                var colors = _levelButtons[i].colors;
                colors.normalColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                _levelButtons[i].colors = colors;
            }
            */
        }
    }

    private void UnlockGroup()
    {
        int totalStars = StarSystem.GetTotalStars();

        if (totalStars >= _amountForGroup2)
        {
            _groupBlocker2.SetActive(false);
            Debug.Log("Unlocked only group 2, total stars are: " + totalStars);
        }

        if(totalStars >= _amountForGroup3)
        {
            _groupBlocker2.SetActive(false);
            _groupBlocker3.SetActive(false);
            Debug.Log("Unlocked only group 2 and 3, total stars are: " + totalStars);
        }

         if( totalStars >= _amountForGroup4)
        {
            _groupBlocker2.SetActive(false);
            _groupBlocker3.SetActive(false);
            _groupBlocker4.SetActive(false);
            Debug.Log("Unlocked only group 2, 3 and 4, total stars are: " + totalStars);
        }
    }
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.P))
        {
            PlayerPrefs.DeleteAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}