using System.Collections.Generic;
using UnityEngine;

public class SweatHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private SweatPuddle sweatPuddlePrefab;

    private HashSet<Collider> collidersInPuddles = new HashSet<Collider>();

    [Header("Puddle Values")]
    [SerializeField] private float puddleSpawnTime = 5.0f;
    [SerializeField] private LayerMask groundLayer;

    private float elapsedTime = 0.0f;

    private void Update()
    {
        if (!ShouldSpawnPuddle()) return;

        SpawnPuddle();
    }

    private void SpawnPuddle()
    {
        if (!Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, Mathf.Infinity, groundLayer))
            return;

        Vector3 spawnPosition = hit.point;

        SweatPuddle puddle = Object.Instantiate(sweatPuddlePrefab, spawnPosition, Quaternion.identity).GetComponent<SweatPuddle>();
        puddle.Init(this);
    }

    private bool ShouldSpawnPuddle()
    {
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= puddleSpawnTime)
        {
            elapsedTime = 0.0f;
            return true;
        }
        return false;
    }

    public void ColliderEnteredPuddle(Collider col)
    {
        bool wasEmpty = collidersInPuddles.Count == 0;

        collidersInPuddles.Add(col);

        if (wasEmpty)
        {
            playerMovement.OnEnterSweat();
        }
    }

    public void ColliderExitedPuddle(Collider col)
    {
        collidersInPuddles.Remove(col);

        if (collidersInPuddles.Count == 0)
        {
            playerMovement.OnExitSweat();
        }
    }


}
