using UnityEngine;

public class ChunkWalls : MonoBehaviour
{
    [SerializeField]
    private GameObject frontWall;

    [SerializeField]
    private GameObject backWall;

    [SerializeField]
    private GameObject rightWall;

    [SerializeField]
    private GameObject leftWall;

    public void Configure(int configuration)
    {
        if (frontWall != null)
            frontWall.SetActive((configuration & 1) != 0);

        if (rightWall != null)
            rightWall.SetActive((configuration & 2) != 0);

        if (backWall != null)
            backWall.SetActive((configuration & 4) != 0);

        if (leftWall != null)
            leftWall.SetActive((configuration & 8) != 0);
    }

    private bool IsKthBitSet(int configuration, int k)
    {
        return (configuration & (1 << k)) != 0;
    }
}
