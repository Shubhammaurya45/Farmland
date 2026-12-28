using System.Collections;
using UnityEngine;

public class TransationEffectManager : MonoBehaviour
{
    public static TransationEffectManager Instance;

    [SerializeField]
    private ParticleSystem coinPS;

    [SerializeField]
    private RectTransform coinRectTransform;

    [Header("Setting")]
    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private int coinAmount;

    private Camera mainCamera;
    private ParticleSystem.Particle[] particleBuffer = new ParticleSystem.Particle[0];

    private void Start()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(Instance);

        mainCamera = Camera.main;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void PlayCoinParticles(int amount)
    {
        if (coinPS.isPlaying || amount == 0)
            return;

        ParticleSystem.Burst burst = coinPS.emission.GetBurst(0);
        burst.count = amount;
        coinPS.emission.SetBurst(0, burst);

        ParticleSystem.MainModule main = coinPS.main;
        main.gravityModifier = 2;
        coinPS.Play();

        coinAmount = amount;
        StartCoroutine(PlayCoinParticlesCoroutine());
    }

    private IEnumerator PlayCoinParticlesCoroutine()
    {
        yield return new WaitForSeconds(1);

        ParticleSystem.MainModule main = coinPS.main;
        main.gravityModifier = 0;

        if (particleBuffer.Length < coinAmount)
            particleBuffer = new ParticleSystem.Particle[coinAmount];

        ParticleSystem.Particle[] particles = particleBuffer;

        coinPS.GetParticles(particles);

        Vector3 direction = (coinRectTransform.position - mainCamera.transform.position).normalized;
        Vector3 targetPosition =
            mainCamera.transform.position
            + direction * Vector3.Distance(mainCamera.transform.position, coinPS.transform.position);
        ;

        while (coinPS.isPlaying)
        {
            int aliveCount = coinPS.GetParticles(particles);
            for (int i = 0; i < aliveCount; i++)
            {
                if (particles[i].remainingLifetime <= 0)
                    continue;

                particles[i].position = Vector3.MoveTowards(
                    particles[i].position,
                    targetPosition,
                    moveSpeed * Time.deltaTime
                );

                if (Vector3.Distance(particles[i].position, targetPosition) < 0.01f)
                {
                    particles[i].position += Vector3.up * 1000;
                    CashManager.Instance.AddCoin(1);
                }
            }
            coinPS.SetParticles(particles, aliveCount);
            yield return null;
        }
    }
}
