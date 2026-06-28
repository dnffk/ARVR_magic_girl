using UnityEngine;
using UnityEngine.UI; // Image 등 UI 컴포넌트를 사용하기 위해 반드시 필요합니다.

public class TimerBarController: MonoBehaviour
{
    [Header("UI 연결")]
    private Image timerBarImage;
    public GameObject magicVoicePanel;
    public  GameObject magicHandPanel;
    public GameObject timerBackground;

    [Header("타이머 설정")]
    public float totalTime = 10f; // 타이머의 총 시간 (기본값: 60초)

    private float currentTime;    // 현재 남은 시간
    private bool isTimerRunning = false; // 타이머가 현재 작동 중인지 확인하는 변수
     void Awake()
    {
        timerBarImage = GetComponent<Image>();
    }

    void Start()
    {
        ResetTimer();
        magicVoicePanel.SetActive(true);
        magicHandPanel.SetActive(true);
        timerBarImage.enabled = true;

        if (timerBackground != null)
        {
            timerBackground.SetActive(true); 
        }
        StartTimer();
    }

    void Update()
    {
        if (isTimerRunning)
        {
            if (currentTime > 0)
            {
                currentTime -= Time.deltaTime;

                timerBarImage.fillAmount = currentTime / totalTime;
            }
            else
            {
                currentTime = 0;
                timerBarImage.fillAmount = 0;
                isTimerRunning = false;

                TimerFinished();
            }
        }
    }


    public void StartTimer()
    {
        if (timerBarImage == null)
        {
            return;
        }
        isTimerRunning = true;
    }

    public void StopTimer()
    {
        isTimerRunning = false;
    }

    public void ResetTimer()
    {
        currentTime = totalTime;
        if (timerBarImage != null)
        {
            timerBarImage.fillAmount = 1f;
        }
    }

    private void TimerFinished()
    {
        Debug.Log("타이머 종료!");
        magicVoicePanel.SetActive(false);
        magicHandPanel.SetActive(false);
        timerBarImage.enabled = false;
        if (timerBackground != null)
        {
            timerBackground.SetActive(false);
        }
    }
}