using UnityEngine;

[RequireComponent(typeof(PlayerAnimator))]
[RequireComponent(typeof(PlayerToolSelector))]
public class PlayerAbility : MonoBehaviour
{
    protected PlayerAnimator playerAnimator;
    protected PlayerToolSelector playerToolSelector;

    protected CropField currentCropField;
    protected PlayerAnimationEvent animationEvents;
    private Collider cropFieldCollider;

    protected virtual void Start()
    {
        playerAnimator = GetComponent<PlayerAnimator>();
        playerToolSelector = GetComponent<PlayerToolSelector>();
        animationEvents = GetComponentInChildren<PlayerAnimationEvent>();

        SubscribeToEvents();
    }

    protected virtual void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    protected virtual void SubscribeToEvents() { }

    protected virtual void UnsubscribeFromEvents() { }

    protected virtual bool CanUseAbility()
    {
        return false;
    }

    protected virtual void PlayAbilityAnimation() { }

    protected virtual void StopAbilityAnimation() { }

    protected void HandleParticleCollision(Vector3[] collisionPositions)
    {
        if (currentCropField == null)
            return;

        if (playerToolSelector.CanSow())
            currentCropField.SeedsCollidedCallBack(collisionPositions);

        if (playerToolSelector.CanWater())
            currentCropField.WaterCollidedCallBack(collisionPositions);
    }

    protected void HandleCropFieldComplete()
    {
        playerToolSelector.DefaultTool();
        StopAbilityAnimation();
    }

    protected CropField ResolveCropField(Collider other)
    {
        if (other == null)
            return null;

        if (other == cropFieldCollider && currentCropField != null)
            return currentCropField;

        if (!other.CompareTag("CropField"))
            return null;

        CropField field = other.GetComponentInParent<CropField>();

        if (field != null)
            cropFieldCollider = other;

        return field;
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        CropField field = ResolveCropField(other);

        if (field == null)
            return;

        currentCropField = field;
        UIManager.Instance.ShowCropToolUI(currentCropField.fieldState);
    }

    protected virtual void OnTriggerStay(Collider other)
    {
        CropField field = ResolveCropField(other);

        if (field == null)
            return;

        currentCropField = field;
        UIManager.Instance.UpdateCropToolUI(currentCropField.fieldState);

        if (CanUseAbility())
            PlayAbilityAnimation();
        else
            StopAbilityAnimation();
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other == cropFieldCollider)
            cropFieldCollider = null;

        if (other == null || !other.CompareTag("CropField"))
            return;

        CropField field = other.GetComponentInParent<CropField>();

        if (field != null && field != currentCropField)
            return;

        StopAbilityAnimation();

        playerToolSelector.DefaultTool();
        UIManager.Instance.HideCropToolUI();
        currentCropField = null;
    }
}
