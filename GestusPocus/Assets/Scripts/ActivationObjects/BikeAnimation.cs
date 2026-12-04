using UnityEngine;

public class BikeAnimation : MonoBehaviour, LinkedObject
{
    public Vector3 endPosition;
    public bool keepCurrentHeight;

    [Header("Managers")]
    public AudioManager audioManager;
    public PlayerMovement player;

    public void ActivateSpell(){
        audioManager.PlayOne(audioManager.soundDoor);
        Debug.Log("Activated");
        Vector3 destination = endPosition;
        if (keepCurrentHeight)
            destination.y = player.transform.position.y;

        player.Animate(7, destination);
    }
}
