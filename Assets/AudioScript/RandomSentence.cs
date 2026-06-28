using TMPro;
using UnityEngine;

public class RandomSentence : MonoBehaviour
{
    //제시 문장 리스트
    public string[] sentences =
    {
        "어둠의 힘 해방 블랙 오버드라이브",
        "와이파이 절단 인터넷 퍼니시먼트",
        "천연의 정화자 베이킹 소다 파워 얍",
        "노화의 중력 에이징 그래비티",
        "통장 수호 카드값 프로텍션",
        "배달팁의 분노 딜리버리 캐논",
        "혼돈의 회전 세탁기 사이클론",
        "로봇이 아님을 증명하시오 빔",
        "엉덩이의 힘 파워힙레전드",
        "왈왈왈왈왈 왈왈 왈왈왈 냐옹"
    };
    //제시 문장 출력 UI
    public TextMeshProUGUI sentenceOutput;
    string[] colors = {
        "#FF0000", // 빨강
        "#FF7F00", // 주황
        "#FFFF00", // 노랑
        "#00FF00", // 초록
        "#0000FF", // 파랑
        "#8B00FF"  // 보라
    };

    string ApplyRainbow(string text)
    {
        int colorIndex = 0;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        foreach (char c in text)
        {
            if (c == ' ')
            {
                sb.Append(" ");
            }
            else
            {
                sb.Append($"<color={colors[colorIndex]}>{c}</color>");
                colorIndex = (colorIndex + 1) % colors.Length;
            }
        }

        return sb.ToString();
    }
    public string currentSentence { get; private set; }

    private int lastIndex = -1;

    public void SelectRandomSentence()
    {
        //제시할 문장이 없는 경우
        if (sentences == null || sentences.Length == 0)
        {
            currentSentence = "";
            return;
        }

        int index;

        //제시할 문장이 1개만 있는 경우
        if (sentences.Length == 1)
        {
            index = 0;
        }
        //제시할 문장이 여러개 있는 경우
        else
        {
            do
            {
                index = Random.Range(0, sentences.Length);
            }
            while (index == lastIndex);
        }

        lastIndex = index;
        currentSentence = sentences[index];

        //최종 제시할 currenSentence 출력
        if (sentenceOutput != null)
        {
            sentenceOutput.text = ApplyRainbow(currentSentence);
        }
    }
}