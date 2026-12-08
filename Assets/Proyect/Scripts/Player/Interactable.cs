using UnityEngine;

//Base de todo lo que el Piloto puede usar con [E].
public abstract class Interactable : MonoBehaviour
{
    public string prompt = "Interactuar";
    public virtual bool CanInteract() { return true; }
    public virtual string GetPrompt() { return CanInteract() ? "[E] " + prompt : ""; }
    public abstract void Interact();

    protected void PlayInteractSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.interact);
        }
    }
}