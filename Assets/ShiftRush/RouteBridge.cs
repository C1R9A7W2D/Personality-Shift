using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using System.Collections.Generic;

namespace ShiftRush {
public class RouteBridge : MonoBehaviour {
    public Buttons menu;
    public Text title;
    public LevelFinish finish;
    public readonly List<Transform> obstacles=new List<Transform>();
    public readonly Transform[] worlds=new Transform[2];
    public Camera cam;
    void Awake(){
        cam=GetComponent<Camera>();
        MakeMenu();
        GameObject runner=null;
        foreach(var o in gameObject.scene.GetRootGameObjects()){
            if(o.name=="Runner")runner=o;
            if(o.name=="World 1")worlds[0]=o.transform;
            if(o.name=="World 2")worlds[1]=o.transform;
            if(o.name=="Finish")finish=o.AddComponent<LevelFinish>();
        }
        finish.route=this;
        foreach(var world in worlds)foreach(Transform t in world){
            if(t.name!="Panorama" && t.name!="Outline")obstacles.Add(t);
        }
        obstacles.Sort((a,b)=>a.position.x==b.position.x ? string.CompareOrdinal(a.parent.name,b.parent.name) : a.position.x.CompareTo(b.position.x));
        var body=runner.AddComponent<Rigidbody2D>();
        body.bodyType=RigidbodyType2D.Kinematic;
        var player=runner.AddComponent<Player>();
        player.Bind(this);
        menu.player=player;
    }
    GameObject Panel(string n, Transform parent,Vector2 size,float y){
        var o=new GameObject(n,typeof(RectTransform));
        var r=(RectTransform)o.transform;
        r.SetParent(parent,false);r.sizeDelta=size;r.anchoredPosition=new Vector2(0,y);
        return o;
    }
    Text Label(Transform parent,string value,float y){
        var text=Panel("Label",parent,new Vector2(600,60),y).AddComponent<Text>();
        text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize=26;text.alignment=TextAnchor.MiddleCenter;text.text=value;text.raycastTarget=false;
        return text;
    }
    void MakeMenu(){
        if(!FindFirstObjectByType<EventSystem>()){
            var es=new GameObject("EventSystem",typeof(EventSystem));
            es.AddComponent<InputSystemUIInputModule>();
        }
        var ui=new GameObject("Finish Canvas",typeof(Canvas));
        ui.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scale=ui.AddComponent<CanvasScaler>();
        scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1280,720);
        scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        ui.AddComponent<GraphicRaycaster>();
        ui.SetActive(false);
        menu=ui.AddComponent<Buttons>();
        var panel=Panel("Results",ui.transform,new Vector2(650,420),0);
        panel.AddComponent<Image>().color=new Color(.065f,.09f,.18f,.97f);
        title=Label(panel.transform,"Финиш! Выберите улучшение",147);
        for(int i=1;i<=3;i++){
            var o=Panel("Button"+i,panel.transform,new Vector2(460,72),155-100*i);
            var image=o.AddComponent<Image>();image.color=new Color(.08f,.43f,.47f);
            var b=o.AddComponent<Button>();b.targetGraphic=image;
            Label(o.transform,new[]{"Длинный прыжок","Длинный перекат","Щит на одну ошибку"}[i-1],0);
            menu.options[i-1]=b;
        }
        menu.title=title;
    }
}
}
