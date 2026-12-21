using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Camera))]
public sealed class RouteShift : MonoBehaviour {
    [SerializeField]
    private GameObject finishCanvasPrefab;
 readonly List<GameObject> slots=new List<GameObject>();
 readonly HashSet<GameObject> moved=new HashSet<GameObject>();
 readonly GameObject[] sky=new GameObject[2];
 Transform player;
 int world,face=1;
 float x,y,vy,save=1.5f,until;
 bool duck,won,ground;
 string hint="";

    void Start(){
  foreach(var obj in gameObject.scene.GetRootGameObjects()){
   if(obj.name.StartsWith("Slot "))slots.Add(obj);
   if(obj.name=="Runner") player=obj.transform;
   if(obj.name=="Backdrop0")sky[0]=obj;
   if(obj.name=="Backdrop1")sky[1]=obj;
  }
  ResetPlayer(true);
 }
 string Target(GameObject o,int w){
  string t=o.transform.GetChild(w).name;
  return t=="Person" && moved.Contains(o)?"PS_Air":"PS_"+t;
 }
 void Apply(int w){
  world=w;
  foreach(var o in slots){
   o.tag=Target(o,w);
   for(int i=0;i<2;i++){
    Transform child=o.transform.GetChild(i);
    child.gameObject.SetActive(i==w && !o.CompareTag("PS_Air"));
   }
  }
  sky[0].SetActive(w==0);sky[1].SetActive(w==1);
  GetComponent<Camera>().backgroundColor=w==0?new Color(.47f,.81f,.98f):new Color(1,.68f,.41f);
 }
 void ResetPlayer(bool all){
  if(all){moved.Clear();save=1.5f;won=false;}
  x=save;y=vy=0;duck=false;ground=true;Apply(0);
 }
 void Tell(string s){hint=s;until=Time.time+1.25f;}
 bool Over(float d,string t){
  switch(t){
   case "PS_Air":case "PS_Finish":return false;
   case "PS_Chasm":return d<2.15f;
   case "PS_Pit":return d<.625f;
   case "PS_Crowd":case "PS_Fire":return d<1.38f;
   case "PS_Table":case "PS_Rubble":return d<1.08f;
   case "PS_Person":return d<.62f;
   case "PS_Door":return d<1.01f;
   default:return d<.86f;
  }
 }
 bool Blocks(string t){
  switch(t){
   case "PS_Pit":case "PS_Chasm":return false;
   case "PS_Rubble":case "PS_Table":return y<.999f;
   case "PS_Low":return !duck || y>.001f;
   default:return true;
  }
 }
 void Switch(){
  if(y<0)return;
  foreach(var o in slots){
   string t=Target(o,1-world);
   if(Over(Mathf.Abs(x-o.transform.position.x),t) && Blocks(t)){
    Tell("В другом мире препятствие. Отойди или пригнись.");return;
   }
  }
  Apply(1-world);
 }
 void Push(){
  foreach(var o in slots){
   if(o.CompareTag("PS_Person") && Mathf.Abs(x-o.transform.position.x)<1.55f && y==0){
    moved.Add(o);Apply(world);return;
   }
  }
 }
 void Update(){
#if ENABLE_INPUT_SYSTEM
  var k=Keyboard.current;if(k==null)return;
  bool left=k.aKey.isPressed||k.leftArrowKey.isPressed,right=k.dKey.isPressed||k.rightArrowKey.isPressed;
  bool down=k.sKey.isPressed||k.downArrowKey.isPressed,change=k.eKey.wasPressedThisFrame;
  bool jump=k.spaceKey.wasPressedThisFrame,push=k.fKey.wasPressedThisFrame,reset=k.rKey.wasPressedThisFrame;
#else
  bool left=Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow),right=Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow);
  bool down=Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow),change=Input.GetKeyDown(KeyCode.E);
  bool jump=Input.GetKeyDown(KeyCode.Space),push=Input.GetKeyDown(KeyCode.F),reset=Input.GetKeyDown(KeyCode.R);
#endif
  if(reset)ResetPlayer(true);
  bool inside=false;
  foreach(var o in slots)if(o.CompareTag("PS_Low") && Mathf.Abs(x-o.transform.position.x)<.86f)inside=true;
  duck=inside || (down && y==0);
  if(change)Switch();
  if(push)Push();
  int dir=(right?1:0)-(left?1:0);
  if(dir!=0)face=dir;
  float dt=Mathf.Min(Time.deltaTime,.04f);
  if(jump && ground && !duck)vy=8.6f;
  float nx=Mathf.Clamp(x+dir*(duck?2.8f:5.6f)*dt,.6f,137);
  foreach(var o in slots){
   string t=o.tag;
   if(!Over(Mathf.Abs(nx-o.transform.position.x),t)||!Blocks(t))continue;
   if(t=="PS_Person")Tell("F  •  Оттолкнуть");
   else if(t=="PS_Low")Tell("S  •  Пригнуться");
   else if(t=="PS_Table"||t=="PS_Rubble")Tell("Пробел  •  Прыжок");
   else Tell("E  •  Сменить мир");
   nx=x;break;
  }
  x=nx;
  float floor=0;
  foreach(var o in slots){
   string t=o.tag;
   if(!Over(Mathf.Abs(x-o.transform.position.x),t))continue;
   if(t=="PS_Pit"||t=="PS_Chasm")floor=-10;
   if(t=="PS_Table"||t=="PS_Rubble")floor=1;
  }
  vy-=24*dt;y+=vy*dt;
  ground=y<=floor;
  if(ground){y=floor;vy=0;}
  if(y< -3)ResetPlayer(false);
  if(x>=92)save=92;else if(x>=46)save=46;
        if (!won && x >= 136)
        {
            won = true;
            Instantiate(finishCanvasPrefab);
        }
  player.position=new Vector3(x,y,0);
  player.localScale=new Vector3(-face,duck?.48f:1,1);
  float half=GetComponent<Camera>().aspect*4.5f;
  transform.position=new Vector3(Mathf.Clamp(x+2,half,138-half),2,-20);
 }
 void OnGUI(){
  GUI.Box(new Rect(10,10,Mathf.Min(Screen.width-20,560),30),won?"Финиш!    R — сначала":(world==0?"Наш мир":"Постапокалипсис")+"    |    A/D  ход     E  мир     S  присесть     F  толчок     Пробел  прыжок     R  старт");
  if(!won && until>Time.time)GUI.Box(new Rect(10,44,380,28),hint);
 }
}
