using UnityEngine;
using UnityEngine.EventSystems;

namespace ShiftRush {
public class LevelFinish : MonoBehaviour
{
    public RouteBridge route;
    private GameObject finishCanvas;
    private void Start(){
        route = GameObject.FindGameObjectsWithTag("MainCamera")[0].GetComponent<RouteBridge>();
        finishCanvas=route.menu.gameObject;
        finishCanvas.SetActive(false);
    }

    public void Complete(){
        finishCanvas=route.menu.gameObject;
        finishCanvas.SetActive(true);
        route.title.text="Финиш! Бонус для нового забега";
        EventSystem.current?.SetSelectedGameObject(route.menu.options[0].gameObject);
    }
}
}
