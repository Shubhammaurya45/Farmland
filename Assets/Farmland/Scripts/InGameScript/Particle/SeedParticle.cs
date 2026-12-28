using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class SeedParticle : MonoBehaviour
{
    public static Action<Vector3[]> onSeedCollided;

    private readonly List<ParticleCollisionEvent> collisionEvents =
        new List<ParticleCollisionEvent>();

    private ParticleSystem particleSystemComponent;
    private Vector3[] collisionPositions = new Vector3[0];

    private void Awake()
    {
        particleSystemComponent = GetComponent<ParticleSystem>();
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other == null || particleSystemComponent == null)
            return;

        collisionEvents.Clear();

        int collisionAmount = particleSystemComponent.GetCollisionEvents(other, collisionEvents);

        if (collisionAmount == 0)
            return;

        if (collisionPositions.Length != collisionAmount)
            collisionPositions = new Vector3[collisionAmount];

        for (int i = 0; i < collisionAmount; i++)
            collisionPositions[i] = collisionEvents[i].intersection;

        onSeedCollided?.Invoke(collisionPositions);
    }
}
