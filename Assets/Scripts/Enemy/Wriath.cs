using UnityEngine;

public class Wriath : NPC , ITakable
{
    [SerializeField] private DialougeText _dialougeText;
    [SerializeField] private DialougeController _dialougeController;

    public override void Interact()
    {
        Talk(_dialougeText);
    }

    public void Talk(DialougeText dialougeText)
    {
        // start conversation
        _dialougeController.DisplayNextParagraph(dialougeText);
    }
}