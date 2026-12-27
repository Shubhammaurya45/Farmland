using PrimeTween;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    private enum FruitState
    {
        Ready,
        Growing,
    }

    [SerializeField]
    private CropData cropData;
    public CropData CropData => cropData;

    [SerializeField]
    private Renderer appleRenderer;

    [SerializeField]
    private Rigidbody rigidBody;

    [SerializeField]
    private float shakeMultiplier;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private FruitState fruitState;

    private void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    private void Start()
    {
        fruitState = FruitState.Ready;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            AudioManager.Instance.PlayFruitDropSound();
        }
    }

    public void Shake(float shakeMagnitude)
    {
        float realShakeMagnitude = shakeMagnitude * shakeMultiplier;
        appleRenderer.material.SetFloat("_Magnitude", realShakeMagnitude);
    }

    public void Release()
    {
        rigidBody.isKinematic = false;
        appleRenderer.material.SetFloat("_Magnitude", 0);
    }

    public bool IsFree() => !rigidBody.isKinematic;

    public bool isFruitReady() => fruitState == FruitState.Ready;

    public void Reset()
    {
        Tween.Delay(
            2f,
            () =>
            {
                if (transform.localScale != Vector3.one)
                    Tween.Scale(transform, Vector3.one, 1f).OnComplete(ForceReset);
                else
                    ForceReset();
            }
        );
    }

    private void ForceReset()
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        rigidBody.isKinematic = true;

        fruitState = FruitState.Growing;

        float randomScaleTime = Random.Range(5, 10);
        if (transform.localScale != Vector3.one)
            Tween.Scale(transform, Vector3.one, randomScaleTime).OnComplete(SetReady);
        else
            Tween.Delay(randomScaleTime, SetReady);
    }

    private void SetReady()
    {
        fruitState = FruitState.Ready;
    }
}
