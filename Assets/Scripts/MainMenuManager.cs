using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI 패널/캔버스 연결")]
    public GameObject StartMenuCanvas;   // 메인 캔버스 (MainCanvas)
    public GameObject settingsCanvas;    // 설정 캔버스 (SettingsCanvas)
    public GameObject exitConfirmCanvas; // 나가기 확인 캔버스 (ExitCanvas)
    public GameObject startCanvas;       // 혼자하기/같이하기 클릭 시 3초간 뜰 환영 패널


    void Start()
    {
        if (StartMenuCanvas != null) StartMenuCanvas.SetActive(true);
        if (settingsCanvas != null) settingsCanvas.SetActive(false);
        if (exitConfirmCanvas != null) exitConfirmCanvas.SetActive(false);
        if (startCanvas != null) startCanvas.SetActive(false);

    }

    // ==========================================
    // 1. 게임 시작 관련 큐브 기능 (MainCanvas 내 배치)
    // ==========================================

    public void SoloStartGame()
    {
        StartCoroutine(SoloStartGameCoroutine());
    }

    private IEnumerator SoloStartGameCoroutine()
    {
        if (StartMenuCanvas != null) StartMenuCanvas.SetActive(false); // 메인 캔버스 끄기
        if (startCanvas != null) startCanvas.SetActive(true);          // 시작 패널 켜기

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("BackgroundTutorialScene");
    }

    public void TogetherStartGame()
    {
        StartCoroutine(TogetherStartGameCoroutine());
    }

    private IEnumerator TogetherStartGameCoroutine()
    {
        if (StartMenuCanvas != null) StartMenuCanvas.SetActive(false); // 메인 캔버스 끄기
        if (startCanvas != null) startCanvas.SetActive(true);          // 시작 패널 켜기

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("WaitTogetherScene");
    }

    // ==========================================
    // 2. 설정 관련 큐브 기능 (MainCanvas 및 SettingsCanvas 내 배치)
    // ==========================================

    public void OpenSettings()
    {
        if (StartMenuCanvas != null) StartMenuCanvas.SetActive(false); // 메인 캔버스 끄기
        if (settingsCanvas != null) settingsCanvas.SetActive(true);    // 설정 캔버스만 켜기
    }

    public void CloseSettings()
    {
        if (settingsCanvas != null) settingsCanvas.SetActive(false);   // 설정 캔버스 끄기
        if (StartMenuCanvas != null) StartMenuCanvas.SetActive(true);  // 메인 캔버스 다시 켜기
    }

  

    // ==========================================
    // 3. 나가기 관련 큐브 기능 (MainCanvas 및 ExitCanvas 내 배치)
    // ==========================================

    public void OpenExitConfirm()
    {
        if (StartMenuCanvas != null) StartMenuCanvas.SetActive(false); // 메인 캔버스 끄기
        if (exitConfirmCanvas != null) exitConfirmCanvas.SetActive(true); // 나가기 확인 캔버스만 켜기
    }

    public void CloseExitConfirm()
    {
        if (exitConfirmCanvas != null) exitConfirmCanvas.SetActive(false); // 나가기 확인 캔버스 끄기
        if (StartMenuCanvas != null) StartMenuCanvas.SetActive(true);    // 메인 캔버스 다시 켜기
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("게임이 종료되었습니다!");
    }
}