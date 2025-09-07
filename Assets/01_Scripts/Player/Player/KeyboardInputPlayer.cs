using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardInputPlayer : MonoBehaviour, IPlayerMove
{
    public Vector2 GetMovementInput()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        return new Vector2(x, z);
    }
}
