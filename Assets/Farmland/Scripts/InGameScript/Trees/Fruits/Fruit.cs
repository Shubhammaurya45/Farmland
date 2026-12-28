using PrimeTween;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    private static readonly int MagnitudeId = Shader.PropertyToID("_Magnitude");
    private static int groundLayer = int.MinValue;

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
    private Material appleMaterial;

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
        if (groundLayer == int.MinValue)
            groundLayer = LayerMask.NameToLayer("Ground");

        if (collision.gameObject.layer == groundLayer)
        {
            AudioManager.Instance.PlayFruitDropSound();
        }
    }

    public void Shake(float shakeMagnitude)
    {
        float realShakeMagnitude = shakeMagnitude * shakeMultiplier;
        GetAppleMaterial().SetFloat(MagnitudeId, realShakeMagnitude);
    }

    public void Release()
    {
        rigidBody.isKinematic = false;
        GetAppleMaterial().SetFloat(MagnitudeId, 0);
    }

    private Material GetAppleMaterial()
    {
        if (appleMaterial == null)
            appleMaterial = appleRenderer.material;

        return appleMaterial;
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
