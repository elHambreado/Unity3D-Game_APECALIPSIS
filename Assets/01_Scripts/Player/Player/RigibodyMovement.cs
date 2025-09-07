using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigibodyMovement : MonoBehaviour, IMovement
{
    Rigidbody rb;
    void Awake() //se ejecuta priemro antes del start
    {
        rb = GetComponent<Rigidbody>();
    }
    public void Move(Vector2 dir, float speed)
    {
        rb.velocity = new Vector3(dir.x, 0, dir.y) * speed;
    }
}
