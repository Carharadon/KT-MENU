using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Script_Menu : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public GameObject lockIcon;
    public GameObject[] activeStart;
    private Button button;

    void Start()
    {

    }

    // Update is called once per frame
    public void Setup(int levelNumber, bool isLocked, int starCount)
    {
        button = GetComponent<Button>();
        levelText.text = levelNumber.ToString();

        lockIcon.SetActive(isLocked);
        button.interactable = !isLocked;
        levelText.gameObject.SetActive(!isLocked);

        for (int i = 0; i < activeStart.Length; i++)
        {
            activeStart[i].SetActive(!isLocked && i < starCount);
        }

        if (!isLocked)
        {
            button.onClick.AddListener(() => Debug.Log("Level " + levelNumber + " clicked"));
        }
    }
}
