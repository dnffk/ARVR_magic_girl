using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SadSceneManager : MonoBehaviour
{
    [Header("UI 연결")]
    public TextMeshProUGUI dialogueText;
    public GameObject TextPanel;
    public GameObject Man;
    public GameObject RestartPanel;

    void Start()
    {
        StartCoroutine(ShowEndingSequence());
    }

    IEnumerator ShowEndingSequence()
    {
        TextPanel.SetActive(true);
        Man.SetActive(true);
        RestartPanel.SetActive(false);
        dialogueText.text = "마법 소녀 너 때문은 아니야 ..";

        yield return new WaitForSeconds(4.0f); 

        TextPanel.SetActive(false);
        Man.SetActive(false);
        RestartPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Debug.Log("다시 시작 큐브 핀치 완료! 메인 메뉴로 돌아갑니다.");
        SceneManager.LoadScene("StartMenuScene");
    }
}