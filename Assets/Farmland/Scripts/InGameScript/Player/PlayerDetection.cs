using System;
using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    public static Action<Tree> playerEnterTreeZone;
    public static Action<Tree> playerExitTreeZone;

    private Collider chunkTriggerCollider;
    private Chunks chunkTrigger;

    private void OnTriggerStay(Collider other)
    {
        if (other == chunkTriggerCollider)
        {
            if (chunkTrigger != null)
                chunkTrigger.TryToUnlock();

            return;
        }

        if (!other.CompareTag("ChunkTrigger"))
            return;

        chunkTriggerCollider = other;
        chunkTrigger = other.GetComponentInParent<Chunks>();

        if (chunkTrigger != null)
            chunkTrigger.TryToUnlock();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Tree tree))
        {
            TriggerAppleTreeZone(tree);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Tree tree))
        {
            ExitedAppleTreeZone(tree);
        }
    }

    private void TriggerAppleTreeZone(Tree tree)
    {
        playerEnterTreeZone?.Invoke(tree);
    }

    private void ExitedAppleTreeZone(Tree tree)
    {
        playerExitTreeZone?.Invoke(tree);
    }
}
