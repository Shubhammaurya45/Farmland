using UnityEngine;
using UnityEngine.UI;

public class PlayerTreeShakeAbility : MonoBehaviour
{
    [Header("Reference")]
    private Tree currentTree;
    private CharacterController characterController;
    private PlayerMovement playerMovement;
    private PlayerAnimator playerAnimator;

    [Header("Setting")]
    [SerializeField]
    private float distanceToTree = 1f;

    [Range(0f, 1f)]
    [SerializeField]
    private float shakeThreshold;
    private bool isActive = false;
    private Vector2 previousMousePosition;

    private TreeShakeButtonInput shakeButton;

    private bool isShaking;

    [SerializeField]
    private float shakeInterval = 0.15f;
    private float shakeTimer;

    private void OnEnable()
    {
        TreeManager.enteredInTreeZone += InTreeZoneCallBack;
        TreeManager.exitTreeMode += ExitTreeModeCallBack;
    }

    private void OnDisable()
    {
        TreeManager.enteredInTreeZone -= InTreeZoneCallBack;
        TreeManager.exitTreeMode -= ExitTreeModeCallBack;
    }

    private void Start()
    {
        characterController = GetComponent<PlayerMovement>().CharacterController;
        playerMovement = GetComponent<PlayerMovement>();
        playerAnimator = GetComponent<PlayerAnimator>();
        shakeButton = UIManager.Instance.ShakeButtonUI;
    }

    private void Update()
    {
        if (isActive)
            ManageTreeShake();
    }

    private void InTreeZoneCallBack(Tree tree)
    {
        if (playerMovement != null)
            playerMovement.enabled = false;

        UIManager.Instance.ShowShakeButtonContainer();
        currentTree = tree;
        MoveTowardsTree();
        FaceTree();
        isActive = true;
    }

    private void ExitTreeModeCallBack()
    {
        if (playerMovement != null)
            playerMovement.enabled = true;

        currentTree = null;
        isActive = false;
        shakeButton.IsPressed = false;

        playerAnimator.StopShakeTreeAnimation();
        UIManager.Instance.HideShakeUIContainer();
    }

    private void MoveTowardsTree()
    {
        if (currentTree == null)
            return;

        Vector3 treePosition = currentTree.transform.position;

        Vector3 fromTreeToPlayer = transform.position - treePosition;
        fromTreeToPlayer.y = 0f;

        if (fromTreeToPlayer.sqrMagnitude < 0.001f)
            fromTreeToPlayer = -transform.forward;

        Vector3 targetPosition = treePosition + fromTreeToPlayer.normalized * distanceToTree;

        Vector3 moveDelta = targetPosition - transform.position;
        moveDelta.y = 0f;

        characterController.Move(moveDelta);
    }

    private void FaceTree()
    {
        if (currentTree == null)
            return;

        Vector3 lookDirection = currentTree.transform.position - transform.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    private void ManageTreeShake()
    {
        if (currentTree == null || shakeButton == null)
            return;

        if (shakeButton.IsPressed)
        {
            if (!isShaking)
            {
                isShaking = true;

                playerAnimator.PlayShakeTreeAnimation();
            }

            shakeTimer += Time.deltaTime;

            if (shakeTimer >= shakeInterval)
            {
                shakeTimer = 0f;
                Shake();
            }
        }
        else
        {
            if (isShaking)
            {
                currentTree.StopShake();
                playerAnimator.StopShakeTreeAnimation();
                isShaking = false;

                shakeTimer = 0f;
            }
        }
    }

    private void Shake()
    {
        currentTree.Shake();
    }
}
