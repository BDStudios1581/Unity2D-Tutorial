using UnityEngine;
using TMPro;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System;
using System.Collections;

public class DialougeController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _NPCNameText;
    [SerializeField] private TextMeshProUGUI _NPCDialougeText;
    [SerializeField] private float _typeSpeed = 10f;

    private Queue<string> _parargraphs = new Queue<string>();

    private bool  _conversationEnded;
    private bool _isTyping;

    private string _p;

    private Coroutine _typeDialougeCoroutine;

    private const string HTML_APHA = "<color=#00000000>";
    private const float MAX_TYPE_TIME = 0.1f;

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
            else if (_conversationEnded && !_isTyping)
            {
                //end the conversation
                EndConversation();
                return;
            }
        }

        // if there is something in the queue
        if (!_isTyping)
        {
            _p = _parargraphs.Dequeue();

            _typeDialougeCoroutine = StartCoroutine(TypeDialougeText(_p));
        }

        //conversation is being typed out
        else
        {
            FinishParagraphEarly();
        }

        //update conversationEnded to true
        if (_parargraphs.Count == 0)
        {
            _conversationEnded = true;
        }
    }

    private void EndConversation()
    {
        //clear the queue
        _parargraphs.Clear();

        //return bool to false
        _conversationEnded = false;

        //deactivate gameObject
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }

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
    
    /*
    private IEnumerator TypeDialougeText(string p)
    {
        float elapsedTime = 0f;

        int charIndex = 0;
        charIndex = Mathf.Clamp(charIndex, 0, p.Length);

        while (charIndex < p.Length)
        {
            elapsedTime += Time.deltaTime * _typeSpeed;
            charIndex = Mathf.FloorToInt(elapsedTime);

            _NPCDialougeText.text = p.Substring(0, charIndex);

            yield return null;
        }

        _NPCDialougeText.text = p;
    }
    */

    private IEnumerator TypeDialougeText(string p)
    {
        _isTyping = true;

        _NPCDialougeText.text = "";

        string orignalText = _p;
        string displayedText = "";
        int alphaIndex = 0;

        foreach (char c in p.ToCharArray())
        {
            alphaIndex ++;
            _NPCDialougeText.text = orignalText;

            displayedText = _NPCDialougeText.text.Insert(alphaIndex, HTML_APHA);
            _NPCDialougeText.text = displayedText;

            yield return new WaitForSeconds(MAX_TYPE_TIME / _typeSpeed);
        }

        _isTyping = false;
    }

    private void FinishParagraphEarly()
    {
        //stop the coroutine
        StopCoroutine(_typeDialougeCoroutine);

        //finish displaying text
        _NPCDialougeText.text = _p;

        //update isTyping bool
        _isTyping = false;
    }
}