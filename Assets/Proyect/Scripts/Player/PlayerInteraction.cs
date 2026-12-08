using System;
using UnityEngine;
using UnityEngine.InputSystem;

//Sistema de interaccion con objetos. Raycast desde la camara + tecla E.
public class PlayerInteraction : MonoBehaviour
{
    public Camera cam;
    public float range = 3f;
    public static event Action<string> PromptChanged;

    string lastPrompt = "";

    void OnDisable() { 
        lastPrompt = "";
        if (PromptChanged != null)
        {
            PromptChanged("");
        }
    }

    void Update()
    {
        Interactable current = null;
        if (cam != null && !PlayerController.InputBlocked && GameManager.Instance != null && GameManager.Instance.IsPlaying)
        {
            RaycastHit hit;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range, ~0, QueryTriggerInteraction.Ignore))
            {
                current = hit.collider.GetComponentInParent<Interactable>();
            }
        }

        string p = current != null ? current.GetPrompt() : "";
        if (p != lastPrompt) 
        { 
            lastPrompt = p; if (PromptChanged != null) PromptChanged(p); 
        }

        var kb = Keyboard.current;
        if (current != null && kb != null && kb.eKey.wasPressedThisFrame && current.CanInteract())
        {
            current.Interact();
        }
    }
}