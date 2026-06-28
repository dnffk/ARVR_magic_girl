using System;
using System.IO;
using UnityEngine;
using TMPro;

#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class AudioRecordResult
{
    public bool success;
    public string filePath;
    public float avgDb;
}

public class AudioRecorder : MonoBehaviour
{
    public int maxSec = 7;//최대 녹음시간
    public int sampleRate = 16000;//16KHz
    public string fileName = "etri_voice";

    private AudioClip audioClip;//Unity 녹음파일 저장용 클립
    private string micName;//마이크 이름
    private float recordingStartTime;

    public ETRISender etriSender;

    private bool isRecording = false;

    void Start()
    {
        RequestMicPermission();//마이크 권한 요청
        RefreshMicDevice();//마이크탐색
    }

    void Update()
    {
        //녹음 중이면 최대 녹음시간 이후 자동 종료
        if (isRecording)
        {
            if (Time.realtimeSinceStartup - recordingStartTime >= maxSec)
            {
                StopRecordingSave();
            }
        }
    }

    //마이크 사용권한 요청
    private void RequestMicPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
            Debug.Log("마이크 권한 요청");
        }
#endif
    }

    private void RefreshMicDevice()
    {
        //첫번째 마이크 사용할거야
        if (Microphone.devices == null || Microphone.devices.Length == 0)
        {
            Debug.LogError("사용 가능한 마이크가 없음");
            micName = null;
            return;
        }

        micName = Microphone.devices[0];
    }

    public bool StartRecording()
    {
        if (string.IsNullOrEmpty(micName))
        {
            RefreshMicDevice();
        }

        if (string.IsNullOrEmpty(micName))
        {
            Debug.LogError("사용 가능한 마이크가 없음");
            return false;
        }

        if (Microphone.IsRecording(micName))
        {
            Microphone.End(micName);
        }

        //녹음 시작
        audioClip = Microphone.Start(
            micName,
            false,
            maxSec+2,
            sampleRate
        );

        recordingStartTime = Time.realtimeSinceStartup;

        isRecording = true;

        return true;
    }

    //녹음 종료
    public AudioRecordResult StopRecordingSave(bool sendToETRI = true)
    {
        if (!isRecording || audioClip == null)
        {
            return new AudioRecordResult
            {
                success = false,
                filePath = "",
                avgDb = -80f
            };
        }

        int recordedSamples = Microphone.GetPosition(micName);

        if (Microphone.IsRecording(micName))
        {
            Microphone.End(micName);
        }

        isRecording = false;

        //뭔지 모르겠지만 fallback 코드를 넣어야 Quest 버그를 잡을 수 있다고 하네요........?
        //나도 잘 모르겠음 이건..
        if (recordedSamples <= 0)
        {
            float elapsed = Time.realtimeSinceStartup - recordingStartTime;
            recordedSamples = Mathf.RoundToInt(elapsed * audioClip.frequency);
            recordedSamples = Mathf.Clamp(recordedSamples, 1, audioClip.samples);
        }

        if (recordedSamples <= 0)
        {
            return new AudioRecordResult
            {
                success = false,
                filePath = "",
                avgDb = -80f
            };
        }

        //왼쪽 오른쪽 값 평균내서 monoSample로 만들기(stereo타입 오디오 변환해주는거)
        float[] monoSamples = GetTrimmedMonoSamples(audioClip, recordedSamples);

        Debug.Log("데시벨 측정됨");
        float avgDb = GetAverageDb(monoSamples);

        //ETRI에 16000Hz로 보내야하는데 퀘스트다 16000Hz로 녹음하지 않았을 경우 16000으로 바꿔주기
        if (audioClip.frequency != sampleRate)
        {
            monoSamples = ResampleLinear(monoSamples, audioClip.frequency, sampleRate);
        }

        //ETRI서버에 보내야하니까 PCM으로 변환
        byte[] pcmBytes = ConvertFloatToPCM16LittleEndian(monoSamples);

        string fileName = $"{this.fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.pcm";

        //퀘스트용 저장 경로
        string dirPath = Path.Combine(Application.persistentDataPath, "AudioSource");

        //파일 없는 경우 생성
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }

        string filePath = Path.Combine(dirPath, fileName);

        File.WriteAllBytes(filePath, pcmBytes);

        AudioRecordResult result = new AudioRecordResult
        {
            success = true,
            filePath = filePath,
            avgDb = avgDb
        };

        if (sendToETRI && etriSender != null)
        {
            etriSender.SendPcmFile(filePath, avgDb);
        }

        return result;
    }

    public void CancelRecording()
    {
        if (isRecording && !string.IsNullOrEmpty(micName))
        {
            if (Microphone.IsRecording(micName))
            {
                Microphone.End(micName);
            }
        }

        isRecording = false;
        audioClip = null;
    }

    private float GetAverageDb(float[] samples)
    {
        if (samples == null || samples.Length == 0)
        {
            return -80f;
        }

        float sum = 0f;

        for (int i = 0; i < samples.Length; i++)
        {
            sum += samples[i] * samples[i];
        }

        float rms = Mathf.Sqrt(sum / samples.Length);

        //log10(0) 방지
        rms = Mathf.Max(rms, 0.000001f);

        float db = 20f * Mathf.Log10(rms);

        return db;
    }

    private float[] GetTrimmedMonoSamples(AudioClip clip, int samplesToKeep)
    {
        int channels = clip.channels;
        samplesToKeep = Mathf.Clamp(samplesToKeep, 1, clip.samples);

        float[] rawData = new float[samplesToKeep * channels];
        clip.GetData(rawData, 0);

        float[] monoData = new float[samplesToKeep];

        for (int i = 0; i < samplesToKeep; i++)
        {
            float sum = 0f;

            for (int ch = 0; ch < channels; ch++)
            {
                sum += rawData[i * channels + ch];
            }

            monoData[i] = sum / channels;
        }

        return monoData;
    }

    private float[] ResampleLinear(float[] inputSamples, int sourceRate, int targetRate)
    {
        if (sourceRate == targetRate)
        {
            return inputSamples;
        }

        int targetLength = Mathf.RoundToInt(inputSamples.Length * ((float)targetRate / sourceRate));
        float[] outputSamples = new float[targetLength];

        float ratio = (float)sourceRate / targetRate;

        for (int i = 0; i < targetLength; i++)
        {
            float sourcePosition = i * ratio;
            int index = Mathf.FloorToInt(sourcePosition);
            float fraction = sourcePosition - index;

            if (index >= inputSamples.Length - 1)
            {
                outputSamples[i] = inputSamples[inputSamples.Length - 1];
            }
            else
            {
                outputSamples[i] = Mathf.Lerp(inputSamples[index], inputSamples[index + 1], fraction);
            }
        }

        return outputSamples;
    }

    private byte[] ConvertFloatToPCM16LittleEndian(float[] samples)
    {
        byte[] pcmBytes = new byte[samples.Length * 2];

        for (int i = 0; i < samples.Length; i++)
        {
            float clamped = Mathf.Clamp(samples[i], -1.0f, 1.0f);
            short pcmSample = (short)(clamped * short.MaxValue);

            pcmBytes[i * 2] = (byte)(pcmSample & 0xff);
            pcmBytes[i * 2 + 1] = (byte)((pcmSample >> 8) & 0xff);
        }

        return pcmBytes;
    }
}