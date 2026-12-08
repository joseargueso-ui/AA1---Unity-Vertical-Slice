using UnityEngine;

//Boton de un panel de la nave, envia su actionId al gestor de eventos.
public class PanelInteractable : Interactable
{
    public string actionId;
    public float cooldown = 1.5f;
    float readyAt;

    public override bool CanInteract() { return Time.time >= readyAt; }

    public override void Interact()
    {
        readyAt = Time.time + cooldown;
        EventManager.Instance.PerformAction(actionId);
        PlayInteractSound();
    }
}