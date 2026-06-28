using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Hands.Gestures;

public class RandomGesture : MonoBehaviour
{
    //제시할 제스처 리스트
    [SerializeField] private XRHandShape[] handShapes;

    public Image targetImage;
    public Sprite[] gestureImage;

    [SerializeField] private bool selectNextGestureOnCorrect = true;

    private int lastIndex = -1;

    public XRHandShape currentGesture { get; private set; }

    public void SelectRandomGesture()
    {
        if (handShapes == null || handShapes.Length == 0)
            return;

        int index;

        if (handShapes.Length == 1)
        {
            index = 0;
        }
        else
        {
            do
            {
                index = Random.Range(0, handShapes.Length);
            }
            while (index == lastIndex);
        }

        lastIndex = index;

        //현재 제시된 제스처 저장
        currentGesture = handShapes[index];

        if (targetImage != null && gestureImage != null && gestureImage.Length > index)
        {
            targetImage.sprite = gestureImage[index];
        }

        Debug.Log($"[제스처 제시] {GetGestureName(currentGesture)}");
    }

    public void CheckAnswer(XRHandShape recognizedGesture)
    {
        string targetName = GetGestureName(currentGesture);
        string recognizedName = GetGestureName(recognizedGesture);

        bool isCorrect = IsSameGesture(currentGesture, recognizedGesture);

        Debug.Log(
            $"[제스처 판정] 제시된 제스처: {targetName} / " +
            $"인식된 제스처: {recognizedName} / " +
            $"결과: {(isCorrect ? "정답" : "오답")}"
        );

        if (isCorrect && selectNextGestureOnCorrect)
        {
            SelectRandomGesture();
        }
    }

    private bool IsSameGesture(XRHandShape target, XRHandShape recognized)
    {
        if (target == null || recognized == null)
            return false;

        //같은 XRHandShape Asset이면 true
        return target == recognized;
    }

    private string GetGestureName(XRHandShape gesture)
    {
        return gesture != null ? gesture.name : "None";
    }
}