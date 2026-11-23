using UnityEngine;
using TMPro;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System;

public class DialougeController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _NPCNameText;
    [SerializeField] private TextMeshProUGUI _NPCDialougeText;

    private Queue<string> _parargraphs = new Queue<string>();

    private bool  _conversationEnded;

    public void DisplayNextParagraph(DialougeText dialougeText)
    {
        //if there is nothing in the queue
        if (_parargraphs.Count == 0)
        {
            if (!_conversationEnded)
            {
                //startConversation
                StartConversation(dialougeText);
            }
            else
            {
                //end the conversation
                EndConversation();
            }
        }
    }

    private void EndConversation()
    {

    }

    private void StartConversation(DialougeText dialougeText)
    {
        //activate gameObject
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        //update the speaker name
        _NPCNameText.text = dialougeText.speakerName;

        //add dialouge text to the queue
        for (int i = 0; i < dialougeText.paragraphs.Length; i++)
        {
            _parargraphs.Enqueue(dialougeText.paragraphs[i]); 
        }
    }
}