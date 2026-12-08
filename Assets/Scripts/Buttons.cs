using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Buttons : MonoBehaviour
{
    EventSystem es;

    void Start()
    {
        var b1 = GameObject.Find("Button1");
        b1.GetComponent<Button>().onClick.AddListener(button1Click);
        GameObject.Find("Button2").GetComponent<Button>()
            .onClick.AddListener(button2Click);
        GameObject.Find("Button3").GetComponent<Button>()
            .onClick.AddListener(button3Click);
        es = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        es.firstSelectedGameObject = b1;
        es.sendNavigationEvents = true;
    }

    public void button1Click()
    {
        print("Выбрано улучшение: 1");
    }
    public void button2Click()
    {
        print("Выбрано улучшение: 2");
    }
    public void button3Click()
    {
        print("Выбрано улучшение: 3");
    }
}