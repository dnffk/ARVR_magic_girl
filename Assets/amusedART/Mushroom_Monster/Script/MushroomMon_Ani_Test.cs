using UnityEngine;

public class MushroomMon_Ani_Test : MonoBehaviour
{
    public const string IDLE = "Idle";
    public const string RUN = "Run";
    public const string ATTACK = "Attack";
    public const string DAMAGE = "Damage";
    public const string DEATH = "Death";

    private Animation anim;

    void Awake()
    {
        anim = GetComponent<Animation>();

        if (anim == null)
        {
            Debug.LogError("[MushroomMon_Ani_Test] Animation 컴포넌트가 없습니다.");
            return;
        }

        if (anim[IDLE] != null)
            anim[IDLE].wrapMode = WrapMode.Loop;

        if (anim[RUN] != null)
            anim[RUN].wrapMode = WrapMode.Loop;

        if (anim[ATTACK] != null)
            anim[ATTACK].wrapMode = WrapMode.Once;

        if (anim[DAMAGE] != null)
            anim[DAMAGE].wrapMode = WrapMode.Once;

        if (anim[DEATH] != null)
            anim[DEATH].wrapMode = WrapMode.ClampForever;
    }

    public void IdleAni()
    {
        PlayAni(IDLE, true);
    }

    public void RunAni()
    {
        PlayAni(RUN, true);
    }

    public void AttackAni()
    {
        PlayAni(ATTACK, true);
    }

    public void DamageAni()
    {
        PlayAni(DAMAGE, true);
    }

    public void DeathAni()
    {
        PlayAni(DEATH, true);
    }

    private void PlayAni(string clipName, bool rewind)
    {
        if (anim == null)
            return;

        if (anim[clipName] == null)
        {
            Debug.LogError("[MushroomMon_Ani_Test] Animation 클립 없음: " + clipName);
            return;
        }

        if (rewind)
        {
            anim[clipName].time = 0f;
            anim[clipName].enabled = true;
        }

        anim.CrossFade(clipName);
    }
}