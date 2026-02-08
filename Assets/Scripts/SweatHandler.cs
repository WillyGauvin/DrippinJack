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

        TrySpawnPuddle();
    }



    private void TrySpawnPuddle()
    {
        //If we are in ragdoll
        if (!playerMovement.isActiveAndEnabled)
        {
            elapsedTime = 0.0f;
            return;
        }

        //If there is no ground
        if (!Physics.Raycast(transform.position + Vector3.up * 2, Vector3.down, out RaycastHit hit, Mathf.Infinity, groundLayer))
            return;

        //If the ground is tagged "NoSweat" i.e stairs
        if (hit.collider.tag == "NoSweat")
        {
            elapsedTime = 0.0f;
            return;
        }

        elapsedTime += Time.deltaTime;

        if (elapsedTime >= puddleSpawnTime)
        {
            elapsedTime = 0.0f;
            SpawnPuddle(hit.point);
        }
    }
    private void SpawnPuddle(Vector3 position)
    {
        SweatPuddle puddle = Object.Instantiate(sweatPuddlePrefab, position, Quaternion.identity).GetComponent<SweatPuddle>();
        puddle.Init(this);
        AudioManager.Instance.PlayAt(AudioEvents.Instance.environment_sweatPuddle, puddle.gameObject.transform.position);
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
