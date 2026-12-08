using UnityEngine;
using UnityEngine.InputSystem;

//Primera persona estandar: WASD mover, Shift correr, el raton siempre gira la camara.
//La posicion queda limitada a las paredes de la sala, asi la camara nunca sale de ella.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public static bool InputBlocked;

    public Camera playerCamera;
    public float walkSpeed = 4.5f, sprintSpeed = 7f, gravity = -20f;
    public float eyeHeight = 1.6f;
    public Vector2 roomHalfSize = new Vector2(11.9f, 7.4f);
    public float wallMargin = 0.6f;

    CharacterController cc;
    float pitch, vy;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        InputBlocked = false;

        
        var camT = playerCamera.transform;
        if (camT.parent != transform) camT.SetParent(transform, false);
        camT.localPosition = new Vector3(0f, eyeHeight, 0f);
        camT.localRotation = Quaternion.identity;
    }

    void Update()
    {
        Cursor.lockState = InputBlocked ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = InputBlocked;
        if (InputBlocked) return;

        var mouse = Mouse.current;
        var kb = Keyboard.current;
        if (mouse == null || kb == null) return;

        //Mirar
        float sens = PlayerPrefs.GetFloat("mouseSens", 0.1f);
        Vector2 d = mouse.delta.ReadValue() * sens;
        transform.Rotate(0f, d.x, 0f);
        pitch = Mathf.Clamp(pitch - d.y, -85f, 85f);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        //Moverse
        Vector2 m = new Vector2(
            (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f),
            (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f));
        m = Vector2.ClampMagnitude(m, 1f);
        Vector3 dir = transform.right * m.x + transform.forward * m.y;
        float speed = kb.leftShiftKey.isPressed ? sprintSpeed : walkSpeed;
        vy = cc.isGrounded ? -2f : vy + gravity * Time.deltaTime;
        cc.Move((dir * speed + Vector3.up * vy) * Time.deltaTime);

        KeepInsideRoom();
    }

    //aunque falle un collider el jugador no pasa de las paredes.
    void KeepInsideRoom()
    {
        Vector3 p = transform.position;
        float lx = Mathf.Max(0f, roomHalfSize.x - wallMargin);
        float lz = Mathf.Max(0f, roomHalfSize.y - wallMargin);
        Vector3 c = new Vector3(Mathf.Clamp(p.x, -lx, lx), p.y, Mathf.Clamp(p.z, -lz, lz));
        if (c == p) return;
        cc.enabled = false;          //hay que apagarlo para poder mover el transform
        transform.position = c;
        cc.enabled = true;
    }
}