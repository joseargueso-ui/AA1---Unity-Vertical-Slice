using UnityEngine;

//Comida, agua, botiquin, reproductor de musica
public class ItemInteractable : Interactable
{
    public StatType stat;
    public float amount = 35f;
    public int uses = 4;          //si se vuelve negativo es infinito
    public float cooldown = 1f;
    float readyAt;

    public override bool CanInteract() { return uses != 0 && Time.time >= readyAt; }
    public override string GetPrompt()
    {
        if (uses == 0)
        {
            return "(vacio)";
        }
        return Time.time < readyAt ? "" : "[E] " + prompt + (uses > 0 ? " (" + uses + ")" : "");
    }

    public override void Interact()
    {
        StatsManager.Instance.Restore(stat, amount);
        if (uses > 0)
        {
            uses--;
        }
        readyAt = Time.time + cooldown;
        PlayInteractSound();
    }
}