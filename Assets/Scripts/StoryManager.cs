using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR.Hands.Gestures;
using System;
using System.IO;

public class StoryManager : MonoBehaviour
{
    [Header("환경 (맵) 설정")]
    public GameObject granFaRoomGroup;    // 할아버지 방 (시작할 때 켜져 있을 배경)
    public GameObject tutorialRoomGroup;  // 튜토리얼 방 (핀치하면 켜질 배경)

    [Header("할아버지 대사 설정")]
    public GameObject speechBubble;       // 대사 말풍선 
    public TextMeshProUGUI speechText;    // 대사 텍스트
    public GameObject speechMan;          // 할아버지 모델
    public GameObject furniture;          // 할아버지 방 가구들
    public float dialogueDelay = 3f;      // 각 대사가 화면에 머무는 시간 (초)

    [Header("Tutorial Gesture")]
    [SerializeField] private DetectBothHandsGesture bothHandsGestureDetector;
    // 브이 제스처 XRHandShape Asset 연결
    [SerializeField] private XRHandShape tutorialVGesture;
    // 제스처 유지 상태를 보여줄 Slider UI
    [SerializeField] private Slider gestureHoldSlider;
    // 브이 제스처를 몇 초 유지하면 성공으로 볼지
    [SerializeField] private float gestureHoldRequiredTime = 5.0f;

    [Header("Tutorial Voice Recognition")]
    [SerializeField] private AudioRecorder audioRecorder;
    [SerializeField] private ETRISender etriSender;
    [SerializeField] private string tutorialVoiceSentence = "마법소녀 변신 악당들아 기다려라 내가 간다";

    [Header("Tutorial Combined Voice + Gesture")]
    [SerializeField] private XRHandShape tutorialHeartGesture;
    [SerializeField] private string tutorialCombinedSentence = "나는 멋있는 마법소녀이다";
    [SerializeField] private Slider combinedGestureHoldSlider;

    [Header("Tutorial Countdown")]
    [SerializeField] private TextMeshProUGUI tutorialCountdownText;

    [Header("Tutorial Success Sound")]
    [SerializeField] private AudioSource successAudioSource;
    [SerializeField] private AudioClip successClip;
    [SerializeField] private float successVolume = 1.0f;

    [Header("Tutorial Success Effect")]
    [SerializeField] private GameObject successEffectObject;
    [SerializeField] private float successEffectDuration = 2.0f;

    private Coroutine successEffectCoroutine;

    [TextArea(3, 10)]
    public string[] dialogues = new string[]
    {
        "오느라 고생했다, \n마법 소녀야.",
        "자네가 마법 소녀 인가?\n한번 만나보고 싶었네.",
        "지금 상황이 아주 좋지 않아...",
        "악당이 들어와 \n 모든 마을을 파괴하고 있다네!",
        "우리 마을을 지켜줄 수 있겠나?"
    };

    [Header("UI 및 튜토리얼 설정")]
    public GameObject helpRequestPanel;   // "네" 큐브가 있는 수락 패널
    public GameObject[] tutorialPanels;   // 튜토리얼 패널 5개

    void Start()
    {
        if (successEffectObject != null)
            successEffectObject.SetActive(false);

        if (tutorialCountdownText != null)
            tutorialCountdownText.gameObject.SetActive(false);

        // 1. 초기 맵 셋팅: 할아버지 방은 켜고, 튜토리얼 방은 끕니다.
        if (granFaRoomGroup != null) granFaRoomGroup.SetActive(true);
        if (tutorialRoomGroup != null) tutorialRoomGroup.SetActive(false);

        // 2. 오브젝트 초기화
        if (speechMan != null) speechMan.SetActive(true);
        if (furniture != null) furniture.SetActive(true);
        if (speechBubble != null) speechBubble.SetActive(false);
        if (helpRequestPanel != null) helpRequestPanel.SetActive(false);

        // 3. 튜토리얼 패널들 전부 숨기기
        foreach (GameObject panel in tutorialPanels)
        {
            if (panel != null) panel.SetActive(false);
        }

        // 4. 할아버지 대사 시작!
        StartCoroutine(PlayDialogueSequence());
    }

    IEnumerator PlayDialogueSequence()
    {
        // 시작하자마자 1초 정도 숨 고르기
        yield return new WaitForSeconds(1f);
        if (speechBubble != null) speechBubble.SetActive(true);

        // 준비된 5개의 대사를 차례대로 3초씩 띄웁니다.
        for (int i = 0; i < dialogues.Length; i++)
        {
            speechText.text = dialogues[i];
            yield return new WaitForSeconds(dialogueDelay);
        }

        // 대사가 다 끝나면 말풍선, 할아버지, 가구를 화면에서 치웁니다.
        if (speechBubble != null) speechBubble.SetActive(false);
        if (speechMan != null) speechMan.SetActive(false);
        if (furniture != null) furniture.SetActive(false);

        // "네" 수락을 기다리는 패널을 켭니다.
        if (helpRequestPanel != null) helpRequestPanel.SetActive(true);
    }

    public void OnAcceptHelp()
    {
        // 도움 요청창(수락 패널) 닫기
        if (helpRequestPanel != null) helpRequestPanel.SetActive(false);

        // 튜토리얼 맵으로 이동 및 패널 자동 재생 시작!
        StartCoroutine(StartTutorialSequence());
    }

    IEnumerator StartTutorialSequence()
    {
        // [1단계] 맵 전환 (할아버지 방 OFF, 튜토리얼 방 ON)
        if (granFaRoomGroup != null) granFaRoomGroup.SetActive(false);
        if (tutorialRoomGroup != null) tutorialRoomGroup.SetActive(true);

        if (tutorialPanels.Length > 0)
        {
            tutorialPanels[0].SetActive(true);
            yield return new WaitForSeconds(8f); // 딱 8초 기다립니다.
            tutorialPanels[0].SetActive(false);
        }

        //인덱스 1번이 브이
        //인덱스 2번이 텍스트 인식
        //인덱스 3번이 동시인식

        if (tutorialPanels.Length > 1)
        {
            yield return StartCoroutine(TutorialVGestureStep());
        }
        if (tutorialPanels.Length > 2)
        {
            yield return StartCoroutine(TutorialVoiceRecognitionStep());
        }
        // 튜토리얼 3번: 다음 튜토리얼
        if (tutorialPanels.Length > 3)
        {
            yield return StartCoroutine(TutorialCombinedVoiceGestureStep());
        }
        /*// [3단계] 나머지 4개 패널 (인덱스 1~4)을 각각 6초 동안 차례대로 켭니다.
        for (int i = 1; i < tutorialPanels.Length; i++)
        {
            tutorialPanels[i].SetActive(true);
            yield return new WaitForSeconds(6f); // 6초씩 기다립니다.
            tutorialPanels[i].SetActive(false);
        }*/

        SceneManager.LoadScene("GameScene");
    }

    private IEnumerator PlayTutorialCountdown()
    {
        if (tutorialCountdownText == null)
        {
            yield break;
        }

        tutorialCountdownText.gameObject.SetActive(true);

        tutorialCountdownText.text = "3";
        yield return new WaitForSeconds(1f);

        tutorialCountdownText.text = "2";
        yield return new WaitForSeconds(1f);

        tutorialCountdownText.text = "1";
        yield return new WaitForSeconds(1f);

        tutorialCountdownText.text = "START!";
        yield return new WaitForSeconds(0.5f);

        tutorialCountdownText.gameObject.SetActive(false);
    }

    private void PlayTutorialSuccessFeedback()
    {
        // 성공 오디오 출력
        if (successAudioSource != null && successClip != null)
        {
            successAudioSource.PlayOneShot(successClip, successVolume);
        }

        // 성공 이펙트 출력
        if (successEffectObject != null)
        {
            if (successEffectCoroutine != null)
                StopCoroutine(successEffectCoroutine);

            successEffectCoroutine = StartCoroutine(PlaySuccessEffect());
        }
    }

    private IEnumerator PlaySuccessEffect()
    {
        successEffectObject.SetActive(false);
        successEffectObject.SetActive(true);

        yield return new WaitForSeconds(successEffectDuration);

        successEffectObject.SetActive(false);
        successEffectCoroutine = null;
    }

    private IEnumerator TutorialVGestureStep()
    {
        bool isHoldingTargetGesture = false;
        bool isGestureCompleted = false;
        float holdTimer = 0f;

        // 슬라이더 초기화
        if (gestureHoldSlider != null)
        {
            gestureHoldSlider.gameObject.SetActive(true);
            gestureHoldSlider.minValue = 0f;
            gestureHoldSlider.maxValue = 1f;
            gestureHoldSlider.value = 0f;
        }

        // 브이 제스처 패널 켜기
        tutorialPanels[1].SetActive(true);
        Debug.Log("[튜토리얼] TutorialVGestureStep 시작");

        UnityAction<XRHandShape> onGestureStarted = (recognizedGesture) =>
        {
            Debug.Log("[튜토리얼] 제스처 이벤트 들어옴: " +
              (recognizedGesture != null ? recognizedGesture.name : "null"));

            if (recognizedGesture == tutorialVGesture)
            {
                isHoldingTargetGesture = true;
                Debug.Log("[튜토리얼] 브이 제스처 인식 시작");
            }
        };

        UnityAction<XRHandShape> onGestureEnded = (endedGesture) =>
        {
            Debug.Log("[튜토리얼] 제스처 종료 이벤트 들어옴: " +
              (endedGesture != null ? endedGesture.name : "null"));
            if (endedGesture == tutorialVGesture)
            {
                isHoldingTargetGesture = false;
                holdTimer = 0f;

                if (gestureHoldSlider != null)
                {
                    gestureHoldSlider.value = 0f;
                }

                Debug.Log("[튜토리얼] 브이 제스처 끊김");
            }
        };

        // DetectBothHandsGesture 이벤트 연결
        if (bothHandsGestureDetector != null)
        {
            bothHandsGestureDetector.OnBothHandsGestureStarted.AddListener(onGestureStarted);
            bothHandsGestureDetector.OnBothHandsGestureEnded.AddListener(onGestureEnded);
        }
        else
        {
            Debug.LogError("[튜토리얼] bothHandsGestureDetector가 연결되지 않았습니다.");
        }

        // 브이 제스처 유지 검사
        while (!isGestureCompleted)
        {
            if (isHoldingTargetGesture)
            {
                holdTimer += Time.deltaTime;

                if (gestureHoldSlider != null)
                {
                    gestureHoldSlider.value = holdTimer / gestureHoldRequiredTime;
                }

                if (holdTimer >= gestureHoldRequiredTime)
                {
                    isGestureCompleted = true;
                }
            }

            yield return null;
        }

        // 이벤트 연결 해제
        if (bothHandsGestureDetector != null)
        {
            bothHandsGestureDetector.OnBothHandsGestureStarted.RemoveListener(onGestureStarted);
            bothHandsGestureDetector.OnBothHandsGestureEnded.RemoveListener(onGestureEnded);
        }

        // 성공 처리
        Debug.Log("[튜토리얼] 브이 제스처 튜토리얼 완료");
        PlayTutorialSuccessFeedback();

        if (gestureHoldSlider != null)
        {
            gestureHoldSlider.value = 1f;
            yield return new WaitForSeconds(1.0f);
            gestureHoldSlider.gameObject.SetActive(false);
        }

        tutorialPanels[1].SetActive(false);
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator TutorialVoiceRecognitionStep()
    {
        Debug.Log("[튜토리얼] 음성인식 튜토리얼 시작");

        tutorialPanels[2].SetActive(true);

        // StoryManager에서 지정한 멘트를 ETRISender 기준 문장으로 전달
        etriSender.currentSentence = tutorialVoiceSentence;

        // 기존 방식: AudioRecorder가 maxSec 뒤 자동으로 StopRecordingSave() 호출하고 ETRI 전송함
        audioRecorder.maxSec = 7;
        audioRecorder.sampleRate = 16000;

        // 이전 출력 초기화
        etriSender.output.text = "";
        etriSender.damage.text = "";
        etriSender.lastFinalDamage = 0f;

        Debug.Log("[튜토리얼] 제시 문장: " + tutorialVoiceSentence);

        yield return StartCoroutine(PlayTutorialCountdown());

        Debug.Log("[튜토리얼] 7초 녹음 시작");

        bool recordingStarted = audioRecorder.StartRecording();

        if (!recordingStarted)
        {
            Debug.LogError("[튜토리얼] 녹음 시작 실패");
            etriSender.output.text = "녹음 시작에 실패했습니다.";
            etriSender.damage.text = "0";

            yield return new WaitForSeconds(2f);
            tutorialPanels[2].SetActive(false);
            yield break;
        }

        float waitStartTime = Time.realtimeSinceStartup;
        float maxWaitTime = audioRecorder.maxSec + 25f;

        // AudioRecorder가 자동으로 저장/전송한 뒤 ETRISender가 결과를 채울 때까지 대기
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

            if (Time.realtimeSinceStartup - waitStartTime > maxWaitTime)
            {
                Debug.LogError("[튜토리얼] 음성인식 결과 대기 시간 초과");

                audioRecorder.CancelRecording();

                etriSender.output.text = "음성인식에 실패했습니다. 다시 시도해주세요.";
                etriSender.damage.text = "0";

                yield return new WaitForSeconds(2f);

                tutorialPanels[2].SetActive(false);
                yield break;
            }

            yield return null;
        }

        Debug.Log("[튜토리얼] 음성인식 결과 출력 완료");
        Debug.Log("[튜토리얼] 점수: " + etriSender.damage.text);
        Debug.Log("[튜토리얼] 인식 텍스트: " + etriSender.output.text);

        PlayTutorialSuccessFeedback();

        // 결과 잠깐 보여주기
        yield return new WaitForSeconds(6f);

        tutorialPanels[2].SetActive(false);

        Debug.Log("[튜토리얼] 음성인식 튜토리얼 완료");
    }

    private IEnumerator TutorialCombinedVoiceGestureStep()
    {
        Debug.Log("[튜토리얼] 하트 제스처 + 음성인식 동시 튜토리얼 시작");

        tutorialPanels[3].SetActive(true);

        combinedGestureHoldSlider.gameObject.SetActive(true);
        combinedGestureHoldSlider.minValue = 0f;
        combinedGestureHoldSlider.maxValue = 1f;
        combinedGestureHoldSlider.value = 0f;

        bool isHoldingHeartGesture = false;
        bool gestureBroken = false;
        bool completed = false;

        UnityAction<XRHandShape> onGestureStarted = (recognizedGesture) =>
        {
            if (recognizedGesture == tutorialHeartGesture)
            {
                isHoldingHeartGesture = true;
                Debug.Log("[튜토리얼] 하트 제스처 인식 시작");
            }
        };

        UnityAction<XRHandShape> onGestureEnded = (endedGesture) =>
        {
            if (endedGesture == tutorialHeartGesture)
            {
                isHoldingHeartGesture = false;
                gestureBroken = true;
                Debug.Log("[튜토리얼] 하트 제스처 끊김");
            }
        };

        bothHandsGestureDetector.OnBothHandsGestureStarted.AddListener(onGestureStarted);
        bothHandsGestureDetector.OnBothHandsGestureEnded.AddListener(onGestureEnded);

        int tutorialRecordSec = 7;

        while (!completed)
        {
            gestureBroken = false;
            isHoldingHeartGesture = false;

            etriSender.output.text = "";
            etriSender.damage.text = "";
            etriSender.lastFinalDamage = 0f;

            combinedGestureHoldSlider.value = 0f;

            etriSender.currentSentence = tutorialCombinedSentence;

            // 기존 방식: AudioRecorder가 maxSec 뒤 자동으로 StopRecordingSave() 호출하고 ETRI 전송함
            audioRecorder.maxSec = tutorialRecordSec;
            audioRecorder.sampleRate = 16000;

            Debug.Log("[튜토리얼] 동시 튜토리얼 카운트다운 시작");
            Debug.Log("[튜토리얼] 제시 문장: " + tutorialCombinedSentence);

            yield return StartCoroutine(PlayTutorialCountdown());

            Debug.Log("[튜토리얼] 하트 제스처 대기 중");

            // 하트 제스처 시작될 때까지 대기
            while (!isHoldingHeartGesture)
            {
                yield return null;
            }

            gestureBroken = false;

            Debug.Log("[튜토리얼] 하트 제스처 확인됨. 7초 녹음 시작");

            bool recordingStarted = audioRecorder.StartRecording();

            if (!recordingStarted)
            {
                Debug.LogError("[튜토리얼] 녹음 시작 실패");

                etriSender.output.text = "녹음 시작에 실패했습니다.";
                etriSender.damage.text = "0";

                yield return new WaitForSeconds(2f);
                goto RestartCombinedTutorial;
            }

            float startTime = Time.realtimeSinceStartup;

            // 7초 동안 하트 유지 확인
            // 녹음 자체는 AudioRecorder가 maxSec 뒤 자동 종료/자동 전송함
            while (Time.realtimeSinceStartup - startTime < tutorialRecordSec)
            {
                if (gestureBroken || !isHoldingHeartGesture)
                {
                    Debug.Log("[튜토리얼] 제스처가 끊겨서 녹음 취소. ETRI 전송 안 함.");

                    audioRecorder.CancelRecording();

                    combinedGestureHoldSlider.value = 0f;

                    yield return new WaitForSeconds(0.5f);
                    goto RestartCombinedTutorial;
                }

                combinedGestureHoldSlider.value =
                    Mathf.Clamp01((Time.realtimeSinceStartup - startTime) / tutorialRecordSec);

                yield return null;
            }

            Debug.Log("[튜토리얼] 하트 유지 성공. AudioRecorder 자동 전송 결과 대기");

            float waitStartTime = Time.realtimeSinceStartup;
            float maxWaitTime = tutorialRecordSec + 25f;

            // AudioRecorder가 자동으로 저장/전송한 뒤 ETRISender가 결과를 채울 때까지 대기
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

                if (Time.realtimeSinceStartup - waitStartTime > maxWaitTime)
                {
                    Debug.LogError("[튜토리얼] 동시 인식 결과 대기 시간 초과");

                    audioRecorder.CancelRecording();

                    etriSender.output.text = "음성인식에 실패했습니다. 다시 시도해주세요.";
                    etriSender.damage.text = "0";

                    yield return new WaitForSeconds(2f);
                    goto RestartCombinedTutorial;
                }

                yield return null;
            }

            Debug.Log("[튜토리얼] 동시 인식 결과 출력 완료");
            Debug.Log("[튜토리얼] 점수: " + etriSender.damage.text);
            Debug.Log("[튜토리얼] 인식 텍스트: " + etriSender.output.text);

            PlayTutorialSuccessFeedback();

            completed = true;

        RestartCombinedTutorial:
            yield return null;
        }

        bothHandsGestureDetector.OnBothHandsGestureStarted.RemoveListener(onGestureStarted);
        bothHandsGestureDetector.OnBothHandsGestureEnded.RemoveListener(onGestureEnded);

        combinedGestureHoldSlider.value = 1f;
        yield return new WaitForSeconds(1.0f);
        combinedGestureHoldSlider.gameObject.SetActive(false);

        yield return new WaitForSeconds(6f);

        tutorialPanels[3].SetActive(false);

        Debug.Log("[튜토리얼] 하트 제스처 + 음성인식 동시 튜토리얼 완료");
    }
}