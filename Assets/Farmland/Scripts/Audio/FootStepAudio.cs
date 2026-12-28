using UnityEngine;

public class FootstepAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private CharacterController controller;

    [SerializeField]
    private AudioSource audioSource;

    [Header("Footstep Sounds")]
    [SerializeField]
    private AudioClip[] footstepClips;

    [Header("Settings")]
    [SerializeField]
    private float minMoveSpeed = 0.05f;

    [SerializeField]
    private float volume = 0.7f;

    private int lastClipIndex = -1;

    private void Update()
    {
        if (controller == null || audioSource == null || !audioSource.isPlaying)
            return;

        if (!controller.isGrounded || Vector3.ProjectOnPlane(controller.velocity, Vector3.up).sqrMagnitude < minMoveSpeed * minMoveSpeed)
        {
            audioSource.Stop();
        }
    }

    public void PlayFootstep()
    {
        if (controller == null || audioSource == null)
            return;

        Vector3 velocity = Vector3.ProjectOnPlane(controller.velocity, Vector3.up);

        if (!controller.isGrounded || velocity.magnitude < minMoveSpeed)
            return;

        if (footstepClips == null || footstepClips.Length == 0)
            return;


        int index = Random.Range(0, footstepClips.Length);

        if (footstepClips.Length > 1 && index == lastClipIndex)
            index = (index + 1) % footstepClips.Length;

        lastClipIndex = index;

        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(footstepClips[index], volume);
    }
}
