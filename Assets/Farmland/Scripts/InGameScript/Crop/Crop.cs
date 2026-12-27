using PrimeTween;
using UnityEngine;

public class Crop : MonoBehaviour
{
    [SerializeField]
    private Transform cropRenderer;

    [SerializeField]
    private ParticleSystem harvestParticle;

    public void ScaleUp()
    {
        Tween.Scale(cropRenderer, Vector3.one, 1f, Ease.OutBack);
    }

    public void GrowImmediately()
    {
        if (cropRenderer == null)
            return;

        Tween.StopAll(cropRenderer);
        cropRenderer.localScale = Vector3.one;
    }

    public void ScaleDown()
    {
        Tween.Scale(cropRenderer, Vector3.zero, 1f, Ease.InBack)
            .OnComplete(DestroyAfterScaleDown);

        harvestParticle.transform.parent = null;
        harvestParticle.gameObject.SetActive(true);
        harvestParticle.Play();
    }

    private void DestroyAfterScaleDown()
    {
        Destroy(gameObject);
    }
}
