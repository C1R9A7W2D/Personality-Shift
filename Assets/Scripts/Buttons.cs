using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Buttons : MonoBehaviour
{
    EventSystem es;
    Button button1;
    Button button2;
    Button button3;

    void Start()
    {
        var b1 = GameObject.Find("Button1");
        button1 = b1.GetComponent<Button>();
        button1.onClick.AddListener(button1Click);

        button2 = GameObject.Find("Button2").GetComponent<Button>();
        button2.onClick.AddListener(button2Click);

        button3 = GameObject.Find("Button3").GetComponent<Button>();
        button3.onClick.AddListener(button3Click);

        es = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        es.firstSelectedGameObject = b1;
        es.sendNavigationEvents = true;
    }

    public void button1Click()
    {
        print("Выбрано улучшение: 1");
        StartCoroutine(QuitAction());
    }
    public void button2Click()
    {
        print("Выбрано улучшение: 2");
        StartCoroutine(QuitAction());
    }
    public void button3Click()
    {
        print("Выбрано улучшение: 3");
        StartCoroutine(QuitAction());
    }

    private IEnumerator QuitAction()
    {
        button1.onClick.RemoveAllListeners();
        button2.onClick.RemoveAllListeners();
        button3.onClick.RemoveAllListeners();

        yield return new WaitForSeconds(5);

        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}