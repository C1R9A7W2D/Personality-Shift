using UnityEngine;
using UnityEngine.InputSystem;
namespace ShiftRush {
public class Player:MonoBehaviour {
    RouteBridge route;
    Rigidbody2D rigidbody2d;
    InputAction jumpAction,rollAction,worldSwitchAction,pushAction;
    bool isInWorld1=true,playing,won,shield,showHints=true;
    float x,jumpTime,rollTime,phase,flash,buffer,armTime,blocked;
    int lane=>isInWorld1?0:1;
    int upgrade,errors,queued;
    float checkpoint;
    string notice="Двойная смена";
    Transform[] parts;
    Vector3[] home;
    bool[] cleared;
    const float speed=Layout.End/52f;
    float jumpDuration=>upgrade==1?1.82f:1.65f;
    float height {get{float u=jumpTime/jumpDuration;return 9.6f*u*(1-u);}}
    bool isRolling=>rollTime>0;
    public void Bind(RouteBridge r){
        route=r;
        rigidbody2d=GetComponent<Rigidbody2D>();
        cleared=new bool[r.obstacles.Count];
        parts=new Transform[transform.childCount];home=new Vector3[parts.Length];
        for(int i=0;i<parts.Length;i++){parts[i]=transform.GetChild(i);home[i]=parts[i].localPosition;}
        jumpAction=new InputAction("Jump",InputActionType.Button,"<Keyboard>/space");
        rollAction=new InputAction("Roll",InputActionType.Button,"<Keyboard>/s");
        rollAction.AddBinding("<Keyboard>/downArrow");
        worldSwitchAction=new InputAction("Shift",InputActionType.Button,"<Keyboard>/e");
        pushAction=new InputAction("Push",InputActionType.Button,"<Keyboard>/f");
        jumpAction.Enable();rollAction.Enable();worldSwitchAction.Enable();pushAction.Enable();
        ResetSection();
    }
    void OnDestroy(){jumpAction?.Dispose();rollAction?.Dispose();worldSwitchAction?.Dispose();pushAction?.Dispose();}
    public void Restart(int bonus){
        upgrade=bonus;shield=bonus==3;errors=0;checkpoint=0;won=false;
        ResetSection();notice="Новый забег";
    }
    void ResetSection(){
        x=checkpoint;
        for(int i=0;i<cleared.Length;i++){
            cleared[i]=false;route.obstacles[i].gameObject.SetActive(true);
        }
        ApplyWorld(0);
        rollTime=jumpTime=phase=flash=buffer=armTime=blocked=0;queued=0;playing=false;Pose();
    }
    void ApplyWorld(int target){
        route.worlds[1-target].gameObject.SetActive(false);
        route.worlds[target].gameObject.SetActive(true);
        isInWorld1=target==0;
        route.cam.backgroundColor=isInWorld1?new Color(.86f,.95f,1):new Color(.98f,.8f,.59f);
    }
    void Jump(){jumpTime=jumpDuration;}
    void Roll(){rollTime=upgrade==2?1.43f:1.2f;}
    void Push(){
        armTime=.36f;
        for(int i=0;i<cleared.Length;i++){
            var t=route.obstacles[i];float d=t.position.x-x;
            if(t.name=="Person" && t.parent==route.worlds[lane] && !cleared[i] && d>=0 && d<=2.65f){
                cleared[i]=true;t.gameObject.SetActive(false);return;
            }
        }
    }
    bool Hits(int i,int world){
        var t=route.obstacles[i];
        if(cleared[i] || t.parent!=route.worlds[world])return false;
        float half=Layout.Width(i)*.5f;
        float dx=Mathf.Abs(t.position.x-x);
        if(dx>half+.23f)return false;
        switch(t.name){
            case "Pit":return dx<half && height<.05f;
            case "Table":case "Rubble":return height<1.12f;
            case "Low":return !isRolling;
            case "Person":return dx<.58f;
            default:return true;
        }
    }
    void SwitchWorld(){
        for(int i=0;i<cleared.Length;i++)if(Hits(i,1-lane)){blocked=.38f;return;}
        ApplyWorld(1-lane);flash=.15f;blocked=0;
    }
    void Update(){
        var k=Keyboard.current;
        if(won || k==null)return;
        if(k.hKey.wasPressedThisFrame)showHints=!showHints;
        if(k.rKey.wasPressedThisFrame){Restart(upgrade);return;}
        if(k.pKey.wasPressedThisFrame){playing=!playing;notice="Пауза";return;}
        if(!playing){
            if(k.enterKey.wasPressedThisFrame || jumpAction.WasPressedThisFrame())playing=true;
            return;
        }
        if(worldSwitchAction.WasPressedThisFrame())SwitchWorld();
        if(pushAction.WasPressedThisFrame())Push();
        if(jumpAction.WasPressedThisFrame()){queued=1;buffer=.16f;}
        if(rollAction.WasPressedThisFrame()){queued=2;buffer=.16f;}
        float dt=Mathf.Min(Time.deltaTime,.1f);
        while(playing && dt>0){
            float step=Mathf.Min(dt,1f/120);
            Tick(step);dt-=step;
        }
        Pose();
    }
    void Tick(float dt){
        if(buffer>0 && jumpTime<=0 && !isRolling){
            if(queued==1)Jump();else Roll();
            buffer=0;
        }
        buffer-=dt;flash-=dt;armTime-=dt;blocked-=dt;phase+=dt*15;
        x+=speed*dt;jumpTime=Mathf.Max(0,jumpTime-dt);rollTime=Mathf.Max(0,rollTime-dt);
        if(x>=116)checkpoint=116;else if(x>=58)checkpoint=58;
        for(int i=0;i<cleared.Length;i++){
            if(!Hits(i,lane))continue;
            if(shield){shield=false;cleared[i]=true;flash=.3f;continue;}
            errors++;notice=Hint(route.obstacles[i].name);ResetSection();return;
        }
        if(x>=Layout.End){
            x=Layout.End;playing=false;won=true;
            route.finish.Complete();
        }
    }
    string Hint(string name){
        switch(name){
            case "Pit":case "Rubble":case "Table":return "Пробел   Прыжок";
            case "Person":return "F   Оттолкнуть";
            case "Low":return "S   Перекат";
            default:return "E   Сменить мир";
        }
    }
    float Lead(string name){
        switch(name){
            case "Pit":case "Rubble":case "Table":return .825f;
            case "Low":return .6f;
            case "Person":return .57f;
            case "Wall":case "Chasm":return 1.54f;
            default:return 1.12f;
        }
    }
    void Pose(){
        rigidbody2d.position=new Vector2(x,height);
        float wave=Mathf.Sin(phase),stride=jumpTime>0 ? .6f:wave;
        transform.localScale=new Vector3(-1,isRolling ? .48f:1,1);
        for(int i=0;i<parts.Length;i++){
            var t=parts[i];Vector3 v=home[i];float angle=0;
            if(t.name.StartsWith("Leg")){
                float side=t.name=="LegA"?1:-1;
                angle=side*stride*38;v.x+=side*stride*.14f;v.y+=Mathf.Max(0,side*wave)*.11f;
            }else if(t.name=="Arm"){angle=armTime>0?-85:-stride*55;v.x-=armTime>0 ? .43f:stride*.19f;}
            else if(t.name.StartsWith("Scarf"))v.y+=.08f*Mathf.Sin(phase-i);
            else v.y+=.055f*Mathf.Abs(wave);
            t.localPosition=v;t.localRotation=Quaternion.Euler(0,0,angle);
        }
    }
    void LateUpdate(){
        var cam=route.cam;
        cam.orthographicSize=Mathf.Max(5,6.6f/cam.aspect);
        cam.transform.position=new Vector3(x+cam.aspect*cam.orthographicSize*.47f,2.45f,-20);
    }
    void OnApplicationFocus(bool focus){if(!focus && playing){playing=false;notice="Пауза";}}
    void OnGUI(){
        if(won)return;
        var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
        var style=new GUIStyle(GUI.skin.label){fontSize=21,alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
        style.normal.textColor=Color.white;
        Color navy=new Color(.055f,.085f,.17f,.96f);
        Color accent=isInWorld1?new Color(.24f,.78f,1):new Color(1,.57f,.24f);
        void Bar(float a,float b,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(a,b,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
        void TextAt(float a,float b,float w,string s){GUI.Label(new Rect(a,b,w,46),s,style);}
        if(flash>0)Bar(0,0,1280,720,new Color(1,1,1,flash));
        Bar(0,0,1280,62,navy);Bar(0,62,1280*x/Layout.End,6,accent);
        Bar(23,16,6,30,accent);
        TextAt(33,8,325,isInWorld1?"01    ОФИС":"02    ПОСТАПОКАЛИПСИС");
        TextAt(430,8,390,Mathf.FloorToInt(x/speed)+" / 52 с     •     Ошибки "+errors);
        TextAt(844,8,428,(shield?"Щит    ":"")+"H  Подсказки    P  Пауза    R  Заново");
        Bar(0,636,1280,84,navy);
        style.fontSize=19;
        TextAt(8,655,752,"Пробел   Прыжок      /      S   Перекат      /      E   Мир      /      F   Толчок");
        if(blocked>0)TextAt(760,655,510,"Переход закрыт");
        else if(showHints)for(int i=0;i<cleared.Length;i++){
            var t=route.obstacles[i];float sec=(t.position.x-x)/speed;
            if(cleared[i] || t.parent!=route.worlds[lane] || sec<0 || sec>Lead(t.name)+1.55f)continue;
            string msg=Hint(t.name);float due=sec-Lead(t.name);
            if((t.name=="Low" && isRolling) || (msg.StartsWith("Пробел") && jumpTime>0))continue;
            if(due<.09f)Bar(774,651,482,54,new Color(.03f,.48f,.44f));
            TextAt(760,655,510,msg+(due<.09f?"    •    сейчас":"    /    "+due.ToString("0.0")+" с"));break;
        }
        if(!playing){
            Bar(315,165,650,167,navy);Bar(315,165,650,5,accent);
            style.fontSize=31;TextAt(315,195,650,notice);style.fontSize=21;
            TextAt(315,256,650,"Пробел или Enter    •    Бежать");
        }
        GUI.matrix=old;
    }
}
}
