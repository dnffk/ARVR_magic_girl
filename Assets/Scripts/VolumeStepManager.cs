using UnityEngine;

public class VolumeStepManager : MonoBehaviour
{
    [Header("볼륨 큐브 블록들 (왼쪽부터 오른쪽 순서대로 넣으세요!)")]
    public GameObject[] volumeCubes;

    [Header("블록 색상 설정")]
    public Color activeColor = Color.green;     // 켜졌을 때 색상
    public Color inactiveColor = Color.gray;    // 꺼졌을 때 색상

    void Start()
    {
        // 시작 시 중간 볼륨인 3단계로 세팅
        SetVolumeStep(3);
    }

    public void SetVolumeLevel1() { SetVolumeStep(1); }
    public void SetVolumeLevel2() { SetVolumeStep(2); }
    public void SetVolumeLevel3() { SetVolumeStep(3); }
    public void SetVolumeLevel4() { SetVolumeStep(4); }
    public void SetVolumeLevel5() { SetVolumeStep(5); }

    // 실제로 볼륨을 계산하고 색상을 바꾸는 핵심 로직
    private void SetVolumeStep(int step)
    {
        float volumeAmount = step / 5f;
        AudioListener.volume = volumeAmount;
        Debug.Log($"[볼륨 설정] 사용자가 {step}단계 버튼을 눌렀습니다.");

        for (int i = 0; i < volumeCubes.Length; i++)
        {
            if (volumeCubes[i] != null)
            {
                Renderer cubeRenderer = volumeCubes[i].GetComponent<Renderer>();

                if (cubeRenderer != null)
                {
                    // i는 0부터 시작하므로, step이 2라면 i가 0, 1일 때만 켜집니다.
                    if (i < step)
                    {
                        cubeRenderer.material.color = activeColor;
                        Debug.Log($" -> {i + 1}번째 큐브 불 켜짐 🟢");
                    }
                    else
                    {
                        cubeRenderer.material.color = inactiveColor;
                        Debug.Log($" -> {i + 1}번째 큐브 불 꺼짐 ⚪");
                    }
                }
            }
        }
    }
}