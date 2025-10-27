using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Countdown : MonoBehaviour
{
    public int seconds = 10;
    private int initSeconds;
    
    [Header("What happens after countdown?")]
    public UnityEvent onCountdown;

    [SerializeField] private TextMeshProUGUI text;

    private void Start()
    {
        initSeconds = seconds;    
    }

    // Can be invoked by Unity button.
    public void StartCount()
    {
        if (text == null)
        {
            throw new System.Exception("The text you are trying to visualize the countdown on is NULL!");
        }

        if (seconds <= 0)
        {
            Debug.LogError("The timer will not visualize or work, because the user-defined seconds are less than zero!");
        }

        StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        int elapsed = 0;
        while (elapsed <= seconds)
        {
            text.text = "";
            text.text = seconds.ToString();
            seconds--;
            yield return new WaitForSeconds(1);
        }

        onCountdown.Invoke();
        text.text = "";
        seconds = initSeconds;

        gameObject.SetActive(false);
    }
}
