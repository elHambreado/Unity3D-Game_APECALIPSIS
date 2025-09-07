using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBase : MonoBehaviour
{
    IPlayerMove playerInput;
    IMovement playerMovement;
    public float speed = 3f;
    void Awake()
    {
        playerInput = GetComponent<IPlayerMove>();
        playerMovement = GetComponent<IMovement>();
    }

    void Update()
    {
        playerMovement.Move(playerInput.GetMovementInput(), speed);
    }
}
