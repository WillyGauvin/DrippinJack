using System.Collections.Generic;
using UnityEngine;

public class SweatHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private SweatPuddle sweatPuddlePrefab;

    private HashSet<SweatPuddle> playerInPuddles = new HashSet<SweatPuddle>();

    [Header("Puddle Values")]
    [SerializeField] private float puddleSpawnTime = 5.0f;
    [SerializeField] private LayerMask groundLayer;

    private float elapsedTime = 0.0f;

    private void Update()
    {
        Shader.SetGlobalVector("_PlayerPosition", transform.position);

        if (!ShouldSpawnPuddle()) return;

        SpawnPuddle();
    }

    private void SpawnPuddle()
    {
        if (!Physics.Raycast(transform.position + Vector3.up * 2, Vector3.down, out RaycastHit hit, Mathf.Infinity, groundLayer))
            return;

        Vector3 spawnPosition = hit.point;

        SweatPuddle puddle = Object.Instantiate(sweatPuddlePrefab, spawnPosition, Quaternion.identity).GetComponent<SweatPuddle>();
        puddle.Init(this);
    }

    private bool ShouldSpawnPuddle()
    {
        if (!playerMovement.isActiveAndEnabled)
        {
            elapsedTime = 0.0f;
            return false;
        }
        elapsedTime += Time.deltaTime;

        if (elapsedTime >= puddleSpawnTime)
        {
            elapsedTime = 0.0f;
            return true;
        }
        return false;
    }

    public void PlayerEnteredPuddle(SweatPuddle puddle)
    {
        bool wasEmpty = playerInPuddles.Count == 0;

        playerInPuddles.Add(puddle);

        if (wasEmpty)
        {
            playerMovement.OnEnterSweat();
        }
    }

    public void PlayerExitedPuddle(SweatPuddle puddle)
    {
        playerInPuddles.Remove(puddle);

        if (playerInPuddles.Count == 0)
        {
            playerMovement.OnExitSweat();
        }
    }




}
