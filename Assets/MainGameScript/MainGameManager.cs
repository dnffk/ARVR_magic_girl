using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Hands.Gestures;
using UnityEngine.XR.Hands.Samples.GestureSample;

public class MainGameManager : MonoBehaviour
{
    //제시하는 손동작 + 문장
    [SerializeField] private RandomGesture randomGesture;
    [SerializeField] private RandomSentence randomSentence;

    //제스처 인식
    [SerializeField] private DetectBothHandsGesture bothHandsGestureDetector;

    //STT(ETRI 서버로 보내기 위한)
    [SerializeField] private ETRISender etriSender;
    [SerializeField] private AudioRecorder audioRecorder;

    //제시 손동작 + 문장 출력 UI
    [SerializeField] private GameObject missionPanel;
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private Slider timerSlider;

    //카운트다운 사운드
    [SerializeField] private AudioSource countdownAudioSource;
    [SerializeField] private AudioClip countdownClip;
    [SerializeField] private float countdownVolume = 1.0f;

    //HP Slider
    [SerializeField] private Slider playerHpSlider;
    [SerializeField] private Slider enemyHpSlider;

    //플레이어 피격 시 화면 붉어지는 Image
    [SerializeField] private Image playerDamageOverlayImage;
    [SerializeField, Range(0f, 255f)] private float playerDamageOverlayMaxAlpha = 60f;

    //마법진 에셋
    [SerializeField] private GameObject[] magicCircleEffects;

    //게임 세션 내에서 딜레이 등 변수설정
    [SerializeField] private float startDelay = 5f;
    [SerializeField] private float missionShowTime = 4f;
    [SerializeField] private float successSessionInterval = 8f;
    [SerializeField] private float failSessionInterval = 4f;
    [SerializeField] private float endingDelay = 5f;
    [SerializeField] private float enemyDamageAnimationDuration = 1.0f;

    //플레이어 + 적 체력관리
    [SerializeField] private int playerMaxHp = 300;
    [SerializeField] private int enemyMaxHp = 300;
    //플레이어 실패시 100데미지씩
    [SerializeField] private int playerDamageOnFail = 100;

    //녹음관련 세팅
    [SerializeField] private int recordSec = 10;
    [SerializeField] private int sampleRate = 16000;
    //AudioRecorder 자동 종료가 MainGameManager 수동 종료보다 먼저 실행되는 것을 막기 위한 여유 시간
    [SerializeField] private int audioRecorderExtraSec = 2;

    //ETRI 결과 대기 최대 시간
    [SerializeField] private float etriResultWaitTimeout = 15f;

    //제스처 지속상황 업데이트
    [SerializeField] private Slider gestureHoldSlider;
    [SerializeField] private float gestureRequiredHoldTime = 3.0f;

    [SerializeField] private MushroomMon_Ani_Test Mushani;
    [SerializeField] private RandomHandPrefabShooter randomHandPrefabShooter;

    private int playerHp;
    private int enemyHp;

    private bool isHoldingTargetGesture = false;
    private bool lastSessionSuccess = false;

    private GameObject currentMagicCircleEffect;

    void Start()
    {
        playerHp = playerMaxHp;
        enemyHp = enemyMaxHp;

        audioRecorder.maxSec = recordSec + audioRecorderExtraSec;
        audioRecorder.sampleRate = sampleRate;

        InitUI();
        UpdateHpUI();

        StartCoroutine(MainGameLoop());

        Mushani.RunAni();
        Mushani.IdleAni();
    }

    private void InitUI()
    {
        missionPanel.SetActive(false);
        countdownText.gameObject.SetActive(false);

        HideSessionSliders();

        playerHpSlider.minValue = 0f;
        playerHpSlider.maxValue = playerMaxHp;
        playerHpSlider.value = playerHp;

        enemyHpSlider.minValue = 0f;
        enemyHpSlider.maxValue = enemyMaxHp;
        enemyHpSlider.value = enemyHp;

        UpdatePlayerDamageOverlayUI();

        HideAllMagicCircles();
    }

    private IEnumerator MainGameLoop()
    {
        //5초뒤에 게임 시작
        yield return new WaitForSeconds(startDelay);

        Mushani.IdleAni();

        //둘다 살아있는 경우 게임진행
        while (playerHp > 0 && enemyHp > 0)
        {
            yield return StartCoroutine(PlayOneSession());

            if (enemyHp <= 0)
            {
                yield return StartCoroutine(EnemyDeathEnding());
                yield break;
            }

            if (playerHp <= 0)
            {
                yield return StartCoroutine(PlayerDeathEnding());
                yield break;
            }

            float waitTime = lastSessionSuccess ? successSessionInterval : failSessionInterval;

            //다음 세션까지 대기
            yield return new WaitForSeconds(waitTime);
        }
    }

    private IEnumerator PlayOneSession()
    {
        isHoldingTargetGesture = false;
        lastSessionSuccess = false;

        ClearETRIOutput();

        HideSessionSliders();
        //HideAllMagicCircles();

        currentMagicCircleEffect = SelectRandomMagicCircle();

        missionPanel.SetActive(true);

        randomGesture.SelectRandomGesture();
        randomSentence.SelectRandomSentence();

        etriSender.currentSentence = randomSentence.currentSentence;

        Debug.Log("[MainGame] 제시 문장: " + randomSentence.currentSentence);
        Debug.Log("[MainGame] 제시 제스처: " + randomGesture.currentGesture.name);

        yield return new WaitForSeconds(missionShowTime);

        missionPanel.SetActive(false);

        yield return StartCoroutine(Countdown());

        float gestureHoldTimer = 0f;

        UnityAction<XRHandShape> onGestureStarted = (recognizedGesture) =>
        {
            if (recognizedGesture == randomGesture.currentGesture)
            {
                isHoldingTargetGesture = true;
                ShowCurrentMagicCircle();

                Debug.Log("[MainGame] 정답 제스처 인식 시작");
            }
        };

        UnityAction<XRHandShape> onGestureEnded = (endedGesture) =>
        {
            if (endedGesture == randomGesture.currentGesture)
            {
                isHoldingTargetGesture = false;
                HideAllMagicCircles();

                Debug.Log("[MainGame] 정답 제스처 끊김");
            }
        };

        bothHandsGestureDetector.OnBothHandsGestureStarted.AddListener(onGestureStarted);
        bothHandsGestureDetector.OnBothHandsGestureEnded.AddListener(onGestureEnded);

        ShowSessionSliders();

        audioRecorder.maxSec = recordSec + audioRecorderExtraSec;
        audioRecorder.sampleRate = sampleRate;
        audioRecorder.StartRecording();

        float sessionStartTime = Time.realtimeSinceStartup;

        Debug.Log("[MainGame] 카운트다운 종료. 10초 메인 세션 및 녹음 시작");

        while (Time.realtimeSinceStartup - sessionStartTime < recordSec)
        {
            float sessionProgress =
                (Time.realtimeSinceStartup - sessionStartTime) / recordSec;

            sessionProgress = Mathf.Clamp01(sessionProgress);

            timerSlider.value = 1f - sessionProgress;

            if (isHoldingTargetGesture)
            {
                gestureHoldTimer += Time.deltaTime;
            }

            gestureHoldTimer = Mathf.Clamp(
                gestureHoldTimer,
                0f,
                gestureRequiredHoldTime
            );

            gestureHoldSlider.value =
                Mathf.Clamp01(gestureHoldTimer / gestureRequiredHoldTime);

            yield return null;
        }

        RemoveGestureListeners(onGestureStarted, onGestureEnded);

        HideSessionSliders();
        //HideAllMagicCircles();

        bool gestureSuccess = gestureHoldTimer >= gestureRequiredHoldTime;

        Debug.Log("[MainGame] 10초 세션 종료");
        Debug.Log("[MainGame] 제스처 누적 시간: " + gestureHoldTimer);
        Debug.Log("[MainGame] 제스처 성공 여부: " + gestureSuccess);

        AudioRecordResult recordResult = audioRecorder.StopRecordingSave(false);

        countdownText.gameObject.SetActive(true);
        countdownText.text = "음성 인식 중...";

        Debug.Log("[MainGame] ETRI 전송 시작");

        etriSender.SendPcmFile(recordResult.filePath, recordResult.avgDb);

        float waitStartTime = Time.realtimeSinceStartup;

        while (true)
        {
            bool hasScore =
                etriSender.damage != null &&
                !string.IsNullOrEmpty(etriSender.damage.text);

            bool hasText =
                etriSender.output != null &&
                !string.IsNullOrEmpty(etriSender.output.text);

            if (hasScore && hasText)
                break;

            if (Time.realtimeSinceStartup - waitStartTime > etriResultWaitTimeout)
            {
                countdownText.gameObject.SetActive(false);

                Debug.LogError("[MainGame] ETRI 결과 대기 시간 초과. 실패 처리");

                yield return StartCoroutine(PlayerFail());
                yield break;
            }

            yield return null;
        }

        countdownText.gameObject.SetActive(false);

        Debug.Log("[MainGame] 음성 인식 결과 출력 완료");
        Debug.Log("[MainGame] 점수: " + etriSender.damage.text);
        Debug.Log("[MainGame] 인식 텍스트: " + etriSender.output.text);

        if (!gestureSuccess)
        {
            Debug.Log("[MainGame] 음성 인식은 완료됐지만 제스처 유지 실패. 플레이어 데미지");

            yield return StartCoroutine(PlayerFail());
            yield break;
        }

        float score = etriSender.lastFinalDamage;
        int enemyDamage = Mathf.RoundToInt(score);

        enemyHp -= enemyDamage;
        enemyHp = Mathf.Max(enemyHp, 0);

        lastSessionSuccess = true;

        UpdateHpUI();

        ShowCurrentMagicCircle();

        randomHandPrefabShooter.FireRandomBurstFromBothHands();

        yield return new WaitForSeconds(1.0f);

        HideAllMagicCircles();

        Debug.Log("[MainGame] 적에게 데미지: " + enemyDamage);
        Debug.Log("[MainGame] Enemy HP: " + enemyHp);

        yield return StartCoroutine(PlayEnemyDamageAnimation());
    }

    private void ShowSessionSliders()
    {
        timerSlider.gameObject.SetActive(true);
        timerSlider.minValue = 0f;
        timerSlider.maxValue = 1f;
        timerSlider.value = 1f;

        gestureHoldSlider.gameObject.SetActive(true);
        gestureHoldSlider.minValue = 0f;
        gestureHoldSlider.maxValue = 1f;
        gestureHoldSlider.value = 0f;
    }

    private void HideSessionSliders()
    {
        timerSlider.value = 0f;
        timerSlider.gameObject.SetActive(false);

        gestureHoldSlider.value = 0f;
        gestureHoldSlider.gameObject.SetActive(false);
    }

    private IEnumerator EnemyDeathEnding()
    {
        Debug.Log("[MainGame] 적 사망. DeathAni 출력 후 엔딩 씬 이동");

        HideAllMagicCircles();
        HideSessionSliders();

        Mushani.DeathAni();

        yield return new WaitForSeconds(endingDelay);

        SceneManager.LoadScene("HappyEndingScene");
    }

    private IEnumerator PlayerDeathEnding()
    {
        Debug.Log("[MainGame] 플레이어 사망. 5초 후 배드 엔딩 씬 이동");

        HideAllMagicCircles();
        HideSessionSliders();

        yield return new WaitForSeconds(endingDelay);

        SceneManager.LoadScene("SadEndingScene");
    }

    private IEnumerator Countdown()
    {
        countdownText.gameObject.SetActive(true);

        countdownText.text = "3";
        PlayCountdownSound();
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "START!";
        yield return new WaitForSeconds(0.5f);

        countdownText.gameObject.SetActive(false);
    }

    private void PlayCountdownSound()
    {
        countdownAudioSource.Stop();
        countdownAudioSource.clip = countdownClip;
        countdownAudioSource.volume = countdownVolume;
        countdownAudioSource.Play();
    }

    private IEnumerator PlayerFail()
    {
        lastSessionSuccess = false;

        playerHp -= playerDamageOnFail;
        playerHp = Mathf.Max(playerHp, 0);

        UpdateHpUI();

        Mushani.AttackAni();

        Debug.Log("[MainGame] 실패. 플레이어 데미지: " + playerDamageOnFail);
        Debug.Log("[MainGame] Player HP: " + playerHp);

        HideSessionSliders();
        HideAllMagicCircles();

        yield return new WaitForSeconds(2.0f);

        if (playerHp > 0)
        {
            Mushani.IdleAni();
        }
    }

    private IEnumerator PlayEnemyDamageAnimation()
    {
        Mushani.DamageAni();

        yield return new WaitForSeconds(enemyDamageAnimationDuration);

        if (enemyHp > 0)
        {
            Mushani.IdleAni();
        }
    }

    private void RemoveGestureListeners(
        UnityAction<XRHandShape> onGestureStarted,
        UnityAction<XRHandShape> onGestureEnded)
    {
        bothHandsGestureDetector.OnBothHandsGestureStarted.RemoveListener(onGestureStarted);
        bothHandsGestureDetector.OnBothHandsGestureEnded.RemoveListener(onGestureEnded);
    }

    private void UpdateHpUI()
    {
        Debug.Log("플레이어 체력: " + playerHp);
        Debug.Log("적 체력: " + enemyHp);

        playerHpSlider.value = playerHp;
        enemyHpSlider.value = enemyHp;

        UpdatePlayerDamageOverlayUI();
    }

    private void UpdatePlayerDamageOverlayUI()
    {
        float damageRatio = 1f - Mathf.Clamp01((float)playerHp / playerMaxHp);
        float maxAlpha01 = Mathf.Clamp(playerDamageOverlayMaxAlpha, 0f, 255f) / 255f;
        float targetAlpha = maxAlpha01 * damageRatio;

        Color color = playerDamageOverlayImage.color;
        color.a = targetAlpha;
        playerDamageOverlayImage.color = color;
    }

    private void ClearETRIOutput()
    {
        etriSender.output.text = "";
        etriSender.damage.text = "";
        etriSender.lastFinalDamage = 0f;
    }

    private GameObject SelectRandomMagicCircle()
    {
        int index = UnityEngine.Random.Range(0, magicCircleEffects.Length);
        return magicCircleEffects[index];
    }

    private void ShowCurrentMagicCircle()
    {
        currentMagicCircleEffect.SetActive(true);
    }

    private void HideAllMagicCircles()
    {
        foreach (GameObject effect in magicCircleEffects)
        {
            effect.SetActive(false);
        }
    }
}