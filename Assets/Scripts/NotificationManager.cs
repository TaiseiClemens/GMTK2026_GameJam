using System.Threading;
using TMPro;
using UnityEngine;

public class NotificationManager : MonoBehaviour
{

    [SerializeField] private GameObject notificationObject;
    [SerializeField] private TextMeshProUGUI notificationText;
    [SerializeField] private float displaytime;

    private float timer; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        notificationObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer < 0)
        {
            notificationText.text = "";
            notificationObject.SetActive(false);
        }
    }

    public void DisplayNotification(string text)
    {
        notificationObject.SetActive(true);
        notificationText.text = text;
        timer = displaytime;
    }
}
