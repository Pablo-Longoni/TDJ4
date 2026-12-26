using UnityEngine;
public class HideUI : MonoBehaviour
{
    public GameObject[] _canvasUI;
    public bool _isHidden = false;
    [SerializeField] private GameObject _infoLvl;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            _isHidden = !_isHidden;

            if(_isHidden)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }
    }


    public void Hide()
    {
        foreach (GameObject go in _canvasUI)
        {
            go.SetActive(false);
        }
    }

    public void Show()
    {
        foreach (GameObject go in _canvasUI)
        {
            go.SetActive(true);
        }
    }

    public void ShowInfoLvl()
    {
        _infoLvl.SetActive(true);
    }

    public void HideInfoLvl()
    {
        _infoLvl.SetActive(false);
    }
}
