using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneManager : MonoBehaviour
{
    [Header("컷신 패널들 (순서대로 넣으세요)")]
    public GameObject[] panels;

    [Header("각 패널을 보여줄 시간 (초)")]
    public float timePerPanel = 8f;

    [Header("넘어갈 씬 이름")]
    public string nextSceneName = "TutorialScene";

    private Coroutine cutsceneCoroutine;

    void Start()
    {
        cutsceneCoroutine = StartCoroutine(PlayCutscene());
    }

    IEnumerator PlayCutscene()
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }

        for (int i = 0; i < panels.Length; i++)
        {
            panels[i].SetActive(true);

            yield return new WaitForSeconds(timePerPanel);

            panels[i].SetActive(false);
        }

        LoadNextScene();
    }

    public void SkipCutscene()
    {
        if (cutsceneCoroutine != null)
        {
            StopCoroutine(cutsceneCoroutine);
        }

        LoadNextScene();
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}