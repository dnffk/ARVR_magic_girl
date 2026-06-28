using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Hands.Gestures;
using UnityEngine.XR.Hands.Samples.GestureSample;

public class DetectBothHandsGesture : MonoBehaviour
{
    [Header("Hand Tracking References")]
    [SerializeField] private XRHandTrackingEvents leftHandEvents;  // 왼손 트래킹 이벤트
    [SerializeField] private XRHandTrackingEvents rightHandEvents; // 오른손 트래킹 이벤트

    [Header("Gesture Settings")]
    [SerializeField] private XRHandShape[] handShapes;
    [SerializeField] private float gestureDetectionInterval = 0.1f;
    [SerializeField] private float minimumDetectionThreshold = 0.9f;
    [SerializeField] private HandShapeCompletenessCalculator handShapeCompletenessCalculator;

    [Header("Both Hands Gesture Events")]
    public UnityEvent<XRHandShape> OnBothHandsGestureStarted;
    public UnityEvent<XRHandShape> OnBothHandsGestureEnded;

    // 각 손의 마지막 검사 시간
    private float timeOfLastConditionCheckLeft;
    private float timeOfLastConditionCheckRight;

    // 각 손의 현재 제스처 상태
    private XRHandShape currentLeftGesture;
    private XRHandShape currentRightGesture;

    // 현재 양손이 공통으로 유지 중인 제스처
    private XRHandShape currentCombinedGesture;

    void OnEnable()
    {
        if (leftHandEvents != null) leftHandEvents.jointsUpdated.AddListener(OnJointsUpdatedLeft);
        if (rightHandEvents != null) rightHandEvents.jointsUpdated.AddListener(OnJointsUpdatedRight);
    }

    void OnDisable()
    {
        if (leftHandEvents != null) leftHandEvents.jointsUpdated.RemoveListener(OnJointsUpdatedLeft);
        if (rightHandEvents != null) rightHandEvents.jointsUpdated.RemoveListener(OnJointsUpdatedRight);
    }

    // 왼손 업데이트 처리
    void OnJointsUpdatedLeft(XRHandJointsUpdatedEventArgs eventArgs)
    {
        ProcessHandUpdate(eventArgs, ref timeOfLastConditionCheckLeft, ref currentLeftGesture, leftHandEvents);
    }

    // 오른손 업데이트 처리
    void OnJointsUpdatedRight(XRHandJointsUpdatedEventArgs eventArgs)
    {
        ProcessHandUpdate(eventArgs, ref timeOfLastConditionCheckRight, ref currentRightGesture, rightHandEvents);
    }

    // 손의 제스처를 분석하고 상태를 업데이트하는 공통 함수
    void ProcessHandUpdate(
        XRHandJointsUpdatedEventArgs eventArgs,
        ref float timeOfLastCheck,
        ref XRHandShape currentHandGesture,
        XRHandTrackingEvents trackingEvents)
    {
        if (Time.time - timeOfLastCheck < gestureDetectionInterval) return;
        timeOfLastCheck = Time.time;

        // 손 트래킹이 끊기면 해당 손의 제스처 초기화
        if (!trackingEvents.handIsTracked)
        {
            currentHandGesture = null;
            CheckCombinedGesture();
            return;
        }

        XRHandShape bestMatch = null;
        float highestScore = 0f;

        // 가장 일치하는 제스처 찾기
        foreach (var handShape in handShapes)
        {
            handShapeCompletenessCalculator.TryCalculateHandShapeCompletenessScore(
                eventArgs.hand,
                handShape,
                out float completenessScore
            );

            if (completenessScore >= minimumDetectionThreshold && completenessScore > highestScore)
            {
                highestScore = completenessScore;
                bestMatch = handShape;
            }
        }

        // 해당 손의 상태 업데이트 후 양손 상태 확인
        currentHandGesture = bestMatch;
        CheckCombinedGesture();
    }

    // 양손이 동일한 제스처를 취하고 있는지 확인하고 이벤트를 발생시키는 함수
    void CheckCombinedGesture()
    {
        XRHandShape combinedGesture = null;

        // 왼손과 오른손이 동일한 제스처를 취하고 있으며, null(제스처 없음)이 아닐 때
        if (currentLeftGesture != null && currentLeftGesture == currentRightGesture)
        {
            combinedGesture = currentLeftGesture;
        }

        // 양손 제스처 상태에 변화가 생겼을 때만 이벤트 발생
        if (combinedGesture != currentCombinedGesture)
        {
            if (currentCombinedGesture != null)
            {
                OnBothHandsGestureEnded?.Invoke(currentCombinedGesture);
            }

            if (combinedGesture != null)
            {
                OnBothHandsGestureStarted?.Invoke(combinedGesture);
                Debug.Log($"[양손 제스처 인식됨] {combinedGesture.name}");
            }

            currentCombinedGesture = combinedGesture;
        }
    }
}