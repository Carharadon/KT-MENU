using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Level : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public GameObject lockIcon;
    public GameObject[] activeStar;
    public Button button;

    void Start()
    {

    }

    // Update is called once per frame
    public void Init(int levelNumber, bool isLocked, int starCount)
    {
        levelText.text = levelNumber.ToString();

        lockIcon.SetActive(isLocked);
        button.interactable = !isLocked;
        levelText.gameObject.SetActive(!isLocked);

        for (int i = 0; i < activeStar.Length; i++)
        {
            activeStar[i].SetActive(!isLocked && i < starCount);
        }

        if (!isLocked)
        {
            button.onClick.AddListener(() => Debug.Log("Level " + levelNumber + " clicked"));
        }
    }
}
