using System.Collections;
using UnityEngine;

public class RandomHandPrefabShooter : MonoBehaviour
{
    [Header("발사 기준")]
    [SerializeField] private Transform leftHandAnchor;
    [SerializeField] private Transform rightHandAnchor;
    [SerializeField] private Transform target;

    [Header("랜덤 발사 프리팹들")]
    [SerializeField] private GameObject[] projectilePrefabs;

    [Header("발사 설정")]
    [SerializeField] private int fireCount = 30;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float fireInterval = 0.03f;

    [Header("랜덤 퍼짐")]
    [SerializeField] private float positionRandomRange = 0.08f;
    [SerializeField] private float directionRandomRange = 0.15f;

    [Header("손 기준 발사 위치 보정")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0f, 0.08f);

    public void FireRandomBurstFromBothHands()
    {
        StartCoroutine(FireBurstCoroutine());
    }

    private IEnumerator FireBurstCoroutine()
    {
        for (int i = 0; i < fireCount; i++)
        {
            FireOneProjectile(leftHandAnchor);
            FireOneProjectile(rightHandAnchor);

            yield return new WaitForSeconds(fireInterval);
        }
    }

    private void FireOneProjectile(Transform handAnchor)
    {
        GameObject selectedPrefab = SelectRandomPrefab();

        Vector3 baseSpawnPosition =
            handAnchor.position +
            handAnchor.right * spawnOffset.x +
            handAnchor.up * spawnOffset.y +
            handAnchor.forward * spawnOffset.z;

        Vector3 randomPositionOffset =
            Vector3.right * Random.Range(-positionRandomRange, positionRandomRange) +
            Vector3.up * Random.Range(-positionRandomRange, positionRandomRange);

        Vector3 spawnPosition = baseSpawnPosition + randomPositionOffset;

        Vector3 fireDirection = Vector3.forward;
        Debug.Log("fireDirection : " + fireDirection);
        fireDirection +=
            Vector3.right * Random.Range(-directionRandomRange, directionRandomRange);

        fireDirection.Normalize();

        GameObject projectile = Instantiate(
            selectedPrefab,
            spawnPosition,
            Quaternion.LookRotation(fireDirection)
        );

        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Debug.Log("fireball if안에 들어왔음요");
            rb.useGravity = false;
            rb.linearVelocity = fireDirection * projectileSpeed;
        }

        Destroy(projectile, lifeTime);
    }

    private GameObject SelectRandomPrefab()
    {
        int index = Random.Range(0, projectilePrefabs.Length);
        return projectilePrefabs[index];
    }
}