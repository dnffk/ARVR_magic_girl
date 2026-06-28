using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class HappySceneManager : MonoBehaviour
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
        dialogueText.text = "역시 내 안목이야 정말 고마워";

        yield return new WaitForSeconds(4.0f); 

        TextPanel.SetActive(false);
        Man.SetActive(false);
        RestartPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Debug.Log("나가기 큐브 핀치 완료! 메인 메뉴로 돌아갑니다.");
        SceneManager.LoadScene("StartMenuScene");
    }
}