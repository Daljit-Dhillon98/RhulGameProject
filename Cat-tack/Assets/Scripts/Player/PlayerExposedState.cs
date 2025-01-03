using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerExposedState : IPlayerState
{
    private AudioSource alert;
    private AudioSource heartbeat;

    public void EnterState(Player player)
    {
        // Get the AudioSource component from the player
        alert = player.transform.Find("PlayerExposedAudioSource").GetComponent<AudioSource>();
        heartbeat = player.transform.Find("HeartBeatAudioSource").GetComponent<AudioSource>();

        // Play the exposed state sound if available
        if (alert != null && alert.clip != null)
        {
            alert.Play();
        }
        if (heartbeat != null && heartbeat.clip != null)
        {
            heartbeat.Play();
        }
    }
    public void ExitState(Player player)
    {
        alert.Stop();
        heartbeat.Stop();
    }
}
