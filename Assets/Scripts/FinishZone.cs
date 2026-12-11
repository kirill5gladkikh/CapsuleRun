using UnityEngine;

public class FinishZone : MonoBehaviour
{
    // When the player enters the gold tile, tell the player script to end the game.
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.ReachFinish();
        }
    }
}
