using UnityEngine;
using UnityEngine.UI;
using YG;

public class Tutorial : MonoBehaviour
{

    [SerializeField] Toggle chekTutorial;
    [SerializeField] GameObject tutorialPanel;


    bool isTutorialChek;
    private void Start()
    {
        isTutorialChek = YG2.saves.isTutorialCheckMark;
        if (!isTutorialChek)
            YG2.PauseGameNoEditEventSystem(true);
        tutorialPanel.SetActive(!isTutorialChek);
    }

    public void SetChetMarkTutorial(bool chetMarkTutorial)
    {
        YG2.saves.isTutorialCheckMark = chetMarkTutorial;
        YG2.SaveProgress();
    }
}
