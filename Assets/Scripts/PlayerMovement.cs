using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Min(0)] public float speed = 5;
    Rigidbody body;
    Vector2 direction;

    void Awake() => body = GetComponent<Rigidbody>();

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) { direction = Vector2.zero; return; }
        direction = new Vector2(
            (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) -
            (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0),
            (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) -
            (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0)).normalized;
    }

    void FixedUpdate()
    {
        Vector2 target = (Vector2) new Vector2(body.position.x, body.position.z)
                         + direction * speed * Time.fixedDeltaTime;
        target.x = Mathf.Clamp(target.x, -8.5f, 8.5f);
        target.y = Mathf.Clamp(target.y, -4.5f, 4.5f);
        body.linearVelocity = (new Vector3(target.x, body.position.y, target.y) - body.position)
                              / Time.fixedDeltaTime;
    }
}
