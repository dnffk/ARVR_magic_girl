using System;
using System.IO;
using System.Text;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;
using KoreanTyper;

public class ETRISender : MonoBehaviour
{
    private string accessKey = "ce0b2b68-8274-4f0f-a4dc-b9a49f6af013"; 
    private string apiUrl = "http://epretx.etri.re.kr:8000/api/WiseASR_Recognition"; 
    private string languageCode = "korean";

    //점수 계산용
    public TextScore textScore;

    //음성인식된 텍스트 출력용
    public TextMeshProUGUI output;
    public float typingSpeed = 0.03f;
    private Coroutine typingCoroutine;

    //녹음된 음성파일 출력용
    public AudioSource voiceAudioSource;

    public float playbackVolume = 1.0f;
    private const int pcmSampleRate = 16000;

    //최종 데미지
    public TextMeshProUGUI damage;
    public float lastFinalDamage = 0f;
    public string currentSentence;

    public void SendPcmFile(string filePath, float avgDb)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError("파일이 없음: " + filePath);
            return;
        }

        //지정한 경로의 파일 읽기
        byte[] audioBytes = File.ReadAllBytes(filePath);
        string base64Audio = Convert.ToBase64String(audioBytes);

        StartCoroutine(SendToETRI(base64Audio, avgDb, filePath));
    }

    //ETRI API 전송
    private IEnumerator SendToETRI(string base64Audio, float avgDb, string filePath)
    {
        ETRIRequestBody requestBody = new ETRIRequestBody
        {
            request_id = "reserved field",
            argument = new ETRIArgument
            {
                language_code = languageCode,//음성 인식 코드
                audio = base64Audio//음성파일 base64 encoded string
            }
        };

        string json = JsonUtility.ToJson(requestBody);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json; charset=UTF-8");
        request.SetRequestHeader("Authorization", accessKey);

        yield return request.SendWebRequest();
        Debug.Log("[ETRI] 요청 완료");
        Debug.Log("[ETRI] result = " + request.result);
        Debug.Log("[ETRI] error = " + request.error);
        Debug.Log("[ETRI] response = " + request.downloadHandler.text);

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json_change = request.downloadHandler.text;

            SttResponse response = JsonUtility.FromJson<SttResponse>(json_change);

            if (response != null && response.return_object != null)
            {
                //인식된 문장
                string recognizedText = response.return_object.recognized;

                if (textScore != null)
                {
                    //제시된 문장 가져오기
                    string referenceText = currentSentence;
                    //TextScore 스크립트로 점수 계산
                    float textScoreValue = textScore.ScorePercent(referenceText, recognizedText);

                    //여기서 최종 점수에 반영하고 싶으면 이렇게 하면 됨
                    //문장 정확도 80%, 음량 20%
                    float volumeScore = Mathf.InverseLerp(-45f, -12f, avgDb) * 100f;
                    volumeScore = Mathf.Clamp(volumeScore, 0f, 100f);

                    Debug.Log("문장 정확도: " + textScoreValue);
                    Debug.Log("데시벨: " + volumeScore);

                    Debug.Log("[ETRI DEBUG] referenceText = " + referenceText);
                    Debug.Log("[ETRI DEBUG] recognizedText = " + recognizedText);
                    Debug.Log("[ETRI DEBUG] avgDb = " + avgDb);
                    Debug.Log("[ETRI DEBUG] textScoreValue = " + textScoreValue);
                    Debug.Log("[ETRI DEBUG] volumeScore = " + volumeScore);

                    float finalScore = textScoreValue * 0.8f + volumeScore * 0.2f;
                    lastFinalDamage = finalScore;
                    damage.text = "" + Mathf.RoundToInt(finalScore) + "점";
                    Debug.Log("최종 데미지: " + Mathf.RoundToInt(finalScore));

                    StartTypingRecognizedText(recognizedText);

                    PlayPcmFile(filePath);
                }
                else
                {
                    output.text = recognizedText;
                }
            }
        }
        else
        {
            Debug.LogError("에러: " + request.error);
            output.text = request.error;
        }
    }

    private void StartTypingRecognizedText(string recognizedText)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeRecognizedText(recognizedText));
    }

    private void PlayPcmFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
        {
            return;
        }

        if (voiceAudioSource == null)
        {
            voiceAudioSource = GetComponent<AudioSource>();

            if (voiceAudioSource == null)
            {
                voiceAudioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        byte[] pcmBytes = File.ReadAllBytes(filePath);

        int sampleCount = pcmBytes.Length / 2;
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            short pcmSample = BitConverter.ToInt16(pcmBytes, i * 2);
            samples[i] = pcmSample / 32768f;
        }

        AudioClip clip = AudioClip.Create(
            "RecordedVoice",
            sampleCount,
            1,
            pcmSampleRate,
            false
        );

        clip.SetData(samples, 0);

        voiceAudioSource.clip = clip;
        voiceAudioSource.volume = playbackVolume;

        voiceAudioSource.spatialBlend = 0f;

        SetupEchoEffect();

        voiceAudioSource.Play();
    }

    private void SetupEchoEffect()
    {
        AudioEchoFilter echo = voiceAudioSource.GetComponent<AudioEchoFilter>();

        if (echo == null)
        {
            echo = voiceAudioSource.gameObject.AddComponent<AudioEchoFilter>();
        }

        echo.delay = 180f;
        echo.decayRatio = 0.35f;
        echo.wetMix = 0.35f;
        echo.dryMix = 1.0f;
    }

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

    private IEnumerator TypeRecognizedText(string recognizedText, float score = -1f)
    {
        output.richText = true;
        output.text = "";

        if (string.IsNullOrEmpty(recognizedText))
        {
            output.text = "";
            yield break;
        }

        int typingLength = recognizedText.GetTypingLength();

        for (int i = 0; i <= typingLength; i++)
        {
            string visibleText = recognizedText.Typing(i);

            //KoreanTyper에는 순수 텍스트만 넣고 출력 직전에만 컬러 태그 붙이기
            output.text = ApplyRainbow(visibleText);

            yield return new WaitForSeconds(typingSpeed);
        }

        //마지막에는 완성된 문장을 다시 한 번 출력
        output.text = ApplyRainbow(recognizedText);
    }

    [Serializable]
    public class ETRIRequestBody
    {
        public string request_id;
        public ETRIArgument argument;
    }

    [Serializable]
    public class ETRIArgument
    {
        public string language_code;
        public string audio;
    }

    [Serializable]
    public class SttResponse
    {
        public string request_id;
        public int result;
        public string return_type;
        public ReturnObject return_object;
    }

    [Serializable]
    public class ReturnObject
    {
        public string recognized;
    }

}