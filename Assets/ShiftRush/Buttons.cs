using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ShiftRush {
public class Buttons : MonoBehaviour
{
    EventSystem es;
    Button button1;
    Button button2;
    Button button3;

    public Button[] options=new Button[3];
    public Text title;
    void Start()
    {
        button1=options[0];button2=options[1];button3=options[2];
        button1.onClick.AddListener(button1Click);
        button2.onClick.AddListener(button2Click);
        button3.onClick.AddListener(button3Click);
        es=EventSystem.current;
        if(es!=null){
            es.sendNavigationEvents=true;
            es.SetSelectedGameObject(button1.gameObject);
        }
    }

    public void button1Click()
    {
        print(title.text="Выбрано улучшение: 1");
        Choose(1);
    }
    public void button2Click()
    {
        print(title.text="Выбрано улучшение: 2");
        Choose(2);
    }
    public void button3Click()
    {
        print(title.text="Выбрано улучшение: 3");
        Choose(3);
    }

    public Player player;
    void Choose(int upgrade){
        gameObject.SetActive(false);
        player.Restart(upgrade);
    }
}
}
