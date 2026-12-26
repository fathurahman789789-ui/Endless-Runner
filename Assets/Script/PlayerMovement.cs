using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float forwardSpeed = 8f;
    public float sideSpeed = 6f;
    public float laneLimit = 3.5f;

    void Update()
    {
        float horizontal = 0f;
        Keyboard kb = Keyboard.current;

        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) horizontal -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) horizontal += 1f;
        }

        Vector3 pos = transform.position;
        pos.z += forwardSpeed * Time.deltaTime;
        pos.x += horizontal * sideSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -laneLimit, laneLimit);
        transform.position = pos;
    }
}