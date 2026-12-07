using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Events;
namespace HorrorPrototype.Editor
{
    public static class PrototypeSceneBuilder
    {
        private static TMPro.TMP_FontAsset _font;
        private static Material _wall, _floor, _green, _gold, _wood, _red, _metal;
        public static void Set(Object target, string field, Object value) { var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        public static void SetInt(Object target, string field, int value) { var so = new SerializedObject(target); so.FindProperty(field).intValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        public static void SetString(Object target, string field, string value) { var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static GameObject Empty(string name, Transform parent) { var go = new GameObject(name); go.transform.SetParent(parent, false); return go; }
        private static Material MaterialAsset(string name, Color color)
        {
            string path = "Assets/HorrorPrototype/Materials/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.color = color;
            mat.SetFloat("_Smoothness", 0.15f); AssetDatabase.CreateAsset(mat, path); return mat;
        }
        private static void PrepareAssets()
        {
            System.IO.Directory.CreateDirectory("Assets/HorrorPrototype/Materials");
            System.IO.Directory.CreateDirectory("Assets/HorrorPrototype/Input");
            _font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (_font == null) throw new System.InvalidOperationException("TMP essentials missing.");
            _wall = MaterialAsset("Wall", new Color(0.32f, 0.35f, 0.38f)); _floor = MaterialAsset("Floor", new Color(0.2f, 0.23f, 0.25f));
            _green = MaterialAsset("Practice", new Color(0.15f, 0.85f, 0.45f)); _gold = MaterialAsset("Key", new Color(1f, 0.7f, 0.12f));
            _wood = MaterialAsset("Wood", new Color(0.55f, 0.3f, 0.12f)); _red = MaterialAsset("Danger", new Color(0.7f, 0.06f, 0.08f)); _metal = MaterialAsset("Metal", new Color(0.35f, 0.4f, 0.45f));
        }
        private static UnityEngine.InputSystem.InputActionAsset InputAsset()
        {
            string path = "Assets/HorrorPrototype/Input/Prototype.inputactions";
            var existing = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(path); if (existing != null) return existing;
            var a = ScriptableObject.CreateInstance<UnityEngine.InputSystem.InputActionAsset>(); var map = a.AddActionMap("Gameplay");
            var move = map.AddAction("Move", UnityEngine.InputSystem.InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d"); move.AddBinding("<Gamepad>/leftStick");
            map.AddAction("LookMouse", UnityEngine.InputSystem.InputActionType.Value, "<Mouse>/delta", expectedControlLayout: "Vector2");
            map.AddAction("LookStick", UnityEngine.InputSystem.InputActionType.Value, "<Gamepad>/rightStick", expectedControlLayout: "Vector2");
            map.AddAction("Interact", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/e").AddBinding("<Gamepad>/buttonSouth");
            map.AddAction("Flashlight", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/f").AddBinding("<Gamepad>/buttonWest");
            map.AddAction("Pause", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/escape").AddBinding("<Gamepad>/start");
            map.AddAction("Cancel", UnityEngine.InputSystem.InputActionType.Button, "<Keyboard>/c").AddBinding("<Gamepad>/buttonEast");
            System.IO.File.WriteAllText(path, a.ToJson()); AssetDatabase.ImportAsset(path); return AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(path);
        }
        private static GameObject Block(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localScale = scale; go.GetComponent<Renderer>().sharedMaterial = mat; return go;
        }
        private static TMPro.TextMeshPro Sign(string text, Transform parent, Vector3 pos, float width = 5f)
        {
            var go = Empty("Sign", parent); go.transform.localPosition = pos;
            var t = go.AddComponent<TMPro.TextMeshPro>(); t.font = _font; t.fontSize = 4f; t.text = text; t.alignment = TMPro.TextAlignmentOptions.Center;
            t.rectTransform.sizeDelta = new Vector2(width, 1.2f); return t;
        }
        private static GameObject Rect(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false); var r = (RectTransform)go.transform;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = pos; r.sizeDelta = size; return go;
        }
        private static TMPro.TextMeshProUGUI Text(string name, Transform parent, string value, Vector2 pos, Vector2 size, float fontSize = 30f)
        {
            var go = Rect(name, parent, pos, size); var t = go.AddComponent<TMPro.TextMeshProUGUI>(); t.font = _font; t.fontSize = fontSize; t.text = value;
            t.color = new Color(0.94f, 0.95f, 0.97f); t.alignment = TMPro.TextAlignmentOptions.Center; t.raycastTarget = false; t.enableAutoSizing = false; return t;
        }
        private static GameObject Panel(string name, Transform parent, Vector2 size)
        {
            var go = Rect(name, parent, Vector2.zero, size); go.AddComponent<UnityEngine.UI.Image>().color = new Color(0.035f, 0.045f, 0.06f, 0.98f); return go;
        }
        private static UnityEngine.UI.Button Button(string name, Transform parent, string label, Vector2 pos, Vector2? size = null)
        {
            var go = Rect(name, parent, pos, size ?? new Vector2(420f, 68f)); go.AddComponent<UnityEngine.UI.Image>().color = new Color(0.16f, 0.23f, 0.28f);
            var b = go.AddComponent<UnityEngine.UI.Button>(); var colors = b.colors; colors.highlightedColor = new Color(0.6f, 0.85f, 0.9f); colors.selectedColor = colors.highlightedColor; b.colors = colors;
            Text("Label", go.transform, label, Vector2.zero, (size ?? new Vector2(420f,68f)) - new Vector2(10f, 4f), 28f); return b;
        }
        public static GameObject BuildCurrent(int floor)
        {
            PrepareAssets(); var scene = SceneManager.GetActiveScene();
            foreach (var r in scene.GetRootGameObjects()) if (r.name == "HorrorPrototype") throw new System.InvalidOperationException("Already built. Preserve scene edits; do not rebuild.");
            Camera cam = null;
            foreach (var r in scene.GetRootGameObjects()) { if (cam == null) cam = r.GetComponentInChildren<Camera>(true); foreach (var l in r.GetComponentsInChildren<Light>(true)) { l.intensity = floor == 4 ? 0.015f : floor == 1 ? 1f : 0.2f; l.shadows = LightShadows.None; } }
            if (cam == null) throw new System.InvalidOperationException("Existing scene camera missing.");
            var root = Empty("HorrorPrototype", null); var environment = Empty("Environment", root.transform);
            Block("Floor", environment.transform, new Vector3(0f,-0.15f,10f), new Vector3(16f,0.3f,24f), _floor);
            Block("LeftWall", environment.transform, new Vector3(-8f,1.8f,10f), new Vector3(0.3f,3.6f,24f), _wall);
            Block("RightWall", environment.transform, new Vector3(8f,1.8f,10f), new Vector3(0.3f,3.6f,24f), _wall);
            Block("BackWall", environment.transform, new Vector3(0f,1.8f,-2f), new Vector3(16f,3.6f,0.3f), _wall);
            Block("EndWall", environment.transform, new Vector3(0f,1.8f,22f), new Vector3(16f,3.6f,0.3f), _wall);
            if (floor == 2 || floor == 3 || floor == 4)
            {
                Block("DividerLeft", environment.transform, new Vector3(-4.5f,1.5f,7f), new Vector3(6f,3f,0.3f), _wall);
                Block("DividerRight", environment.transform, new Vector3(4.5f,1.5f,12f), new Vector3(6f,3f,0.3f), _wall);
                Block("Cover", environment.transform, new Vector3(3f,0.7f,6f), new Vector3(1.5f,1.4f,1.5f), _metal);
            }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = floor == 4 ? new Color(0.012f,0.015f,0.02f) : floor == 1 ? new Color(0.3f,0.3f,0.32f) : new Color(0.12f,0.14f,0.17f);
            RenderSettings.skybox = null; DynamicGI.UpdateEnvironment();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.015f,0.02f,0.03f); cam.nearClipPlane = 0.06f; cam.farClipPlane = 80f;
            var cameraData = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); if (cameraData != null) cameraData.renderPostProcessing = false;
            PrototypePlayer player = null; PrototypeLevel level = null;
            if (floor >= 1 && floor <= 4)
            {
                var p = Empty("Player", root.transform); p.transform.position = new Vector3(0f,0.03f,0f); var body = p.AddComponent<CharacterController>(); body.height = 1.8f; body.radius = 0.3f; body.center = new Vector3(0f,0.9f,0f); body.stepOffset = 0.25f;
                cam.transform.SetParent(p.transform, false); cam.transform.localPosition = new Vector3(0f,1.65f,0f); cam.transform.localRotation = Quaternion.identity;
                var lightGo = Empty("Flashlight", cam.transform); var flash = lightGo.AddComponent<Light>(); flash.type = LightType.Spot; flash.intensity = 5f; flash.range = 20f; flash.spotAngle = 55f; flash.innerSpotAngle = 35f; flash.shadows = LightShadows.None; flash.enabled = false;
                player = p.AddComponent<PrototypePlayer>(); Set(player,"_view",cam); Set(player,"_flashlight",flash); Set(player,"_actions",InputAsset());
            }
            else { cam.transform.position = new Vector3(0f,1.65f,0f); cam.transform.rotation = Quaternion.identity; }
            var systems = Empty("Systems",root.transform); var flow = systems.AddComponent<PrototypeFlow>(); Set(flow,"_player",player);
            if (player != null) { level = systems.AddComponent<PrototypeLevel>(); Set(level,"_player",player); Set(level,"_flow",flow); SetInt(level,"_kind",floor-1); SetInt(level,"_requiredItems",floor==1?1:4); }
            BuildUI(root.transform, floor, player, level, flow);
            var objects = Empty("Interactables",root.transform);
            if (floor == 1)
            {
                Token(objects.transform, level, ObjectiveKind.Tutorial, "practice", new Vector3(0f,1f,4f), _green, -1);
                BuildLadder(objects.transform, environment.transform, level, false);
                var exit = Interactive("TutorialExit", objects.transform, new Vector3(3f,1.3f,18f), new Vector3(0.6f,0.7f,0.3f), _green, level, ObjectRole.Elevator, "Use tutorial EXIT"); SetString(exit,"_nextScene","Level2");
                Sign("SAFE TUTORIAL\nFollow the instruction in the HUD",environment.transform,new Vector3(0f,2.5f,5f));
            }
            else if (floor >= 2 && floor <= 4)
            {
                Vector3[] spots = floor==3 ? new[]{new Vector3(5f,1f,4f),new Vector3(-5f,1f,5f),new Vector3(-5f,1f,10f),new Vector3(5f,1f,14f)} : new[]{new Vector3(-5f,1f,4f),new Vector3(5f,1f,5f),new Vector3(5f,1f,10f),new Vector3(-5f,1f,14f)};
                for(int i=0;i<4;i++) Token(objects.transform,level,(ObjectiveKind)(floor-1),"floor"+floor+"-item"+i,spots[i],floor==4?_wood:floor==3?_gold:_green,floor==2?i:-1);
                if (floor==2)
                {
                    var panel = Interactive("PasswordPanel",objects.transform,new Vector3(-3f,1.3f,15.8f),new Vector3(0.9f,1f,0.35f),_metal,level,ObjectRole.Keypad,"Open password keypad");
                    Sign("PASSWORD PANEL",objects.transform,new Vector3(-3f,2.3f,15.55f),3f);
                }
                if (floor<4) BuildElevator(objects.transform,environment.transform,level,floor==2?"Level3":"Level4"); else BuildLadder(objects.transform,environment.transform,level,true);
            }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets(); return root;
        }
        private static PrototypeObject Interactive(string name, Transform parent, Vector3 pos, Vector3 size, Material material, PrototypeLevel level, ObjectRole role, string label)
        {
            var root = Empty(name,parent); root.transform.localPosition = pos; root.AddComponent<BoxCollider>().size = size;
            var visual = Block("Visual_REPLACE_ME",root.transform,Vector3.zero,size,material); visual.GetComponent<Collider>().enabled=false;
            var o = root.AddComponent<PrototypeObject>(); Set(o,"_level",level); SetInt(o,"_role",(int)role); SetInt(o,"_kind",(int)level.Kind); SetString(o,"_label",label); return o;
        }
        private static void Token(Transform parent, PrototypeLevel level, ObjectiveKind kind, string id, Vector3 pos, Material mat, int index)
        {
            var o = Interactive("Collectible_"+id,parent,pos,kind==ObjectiveKind.Wood?new Vector3(0.9f,0.2f,0.3f):Vector3.one*0.55f,mat,level,ObjectRole.Collectible,"Collect "+(kind==ObjectiveKind.Keys?"key":kind==ObjectiveKind.Wood?"wood":"practice cube"));
            SetInt(o,"_kind",(int)kind);SetString(o,"_itemId",id);SetInt(o,"_digitIndex",index);
            Sign(kind==ObjectiveKind.Password?level.ClueLabel(index):kind==ObjectiveKind.Keys?"KEY":kind==ObjectiveKind.Wood?"WOOD":"PRACTICE",o.transform,new Vector3(0f,0.7f,0f),3f);
        }
        private static void BuildElevator(Transform objects, Transform environment, PrototypeLevel level, string next)
        {
            Block("LobbyLeft",environment,new Vector3(-4.8f,1.8f,17.2f),new Vector3(6.4f,3.6f,0.3f),_wall);
            Block("LobbyRight",environment,new Vector3(4.8f,1.8f,17.2f),new Vector3(6.4f,3.6f,0.3f),_wall);
            var cabin = Empty("ElevatorCabin",objects); cabin.transform.position = new Vector3(0f,0f,19.3f); var trigger = cabin.AddComponent<BoxCollider>(); trigger.isTrigger=true; trigger.center=new Vector3(0f,1.4f,0f);trigger.size=new Vector3(3.2f,2.8f,3.8f);
            var left = Block("LeftDoor",objects,new Vector3(-0.8f,1.6f,17.2f),new Vector3(1.6f,3.2f,0.25f),_metal);
            var right = Block("RightDoor",objects,new Vector3(0.8f,1.6f,17.2f),new Vector3(1.6f,3.2f,0.25f),_metal);
            var button = Interactive("ElevatorTravelButton",objects,new Vector3(0f,1.3f,20.8f),new Vector3(0.7f,0.8f,0.3f),_green,level,ObjectRole.Elevator,"Travel to "+next);
            Set(button,"_cabin",trigger);Set(button,"_leftDoor",left.transform);Set(button,"_rightDoor",right.transform);SetString(button,"_nextScene",next);
            Sign("ELEVATOR - SAFE LOBBY\nComplete the objective to open doors",objects,new Vector3(0f,3.1f,16.9f),6f);
        }
        private static void BuildLadder(Transform objects, Transform environment, PrototypeLevel level, bool repair)
        {
            float height=repair?3.2f:1.2f;
            var ladder=Interactive("LadderRepairAndClimb",objects,new Vector3(0f,0.8f,16.8f),new Vector3(1.2f,1.6f,0.25f),_wood,level,ObjectRole.Ladder,repair?"Repair ladder / climb repaired ladder":"Climb practice ladder");
            var bottom=Empty("ClimbBottom",objects);bottom.transform.position=new Vector3(0f,0.03f,16.1f);
            var landing=Empty("ClimbLanding",objects);landing.transform.position=new Vector3(0f,height+0.03f,19.1f);
            Set(ladder,"_bottom",bottom.transform);Set(ladder,"_landing",landing.transform);
            Block("UpperLanding",environment,new Vector3(0f,height-0.15f,19.7f),new Vector3(4f,0.3f,4f),_metal);
            Block("LadderRailL",objects,new Vector3(-0.6f,height/2f,17.25f),new Vector3(0.12f,height,0.15f),_wood);
            Block("LadderRailR",objects,new Vector3(0.6f,height/2f,17.25f),new Vector3(0.12f,height,0.15f),_wood);
            var rungs=Empty("MissingRungs",objects); for(int i=1;i<=6;i++)Block("Rung"+i,rungs.transform,new Vector3(0f,height*i/7f,17.25f),new Vector3(1.2f,0.12f,0.15f),_wood);
            Set(ladder,"_missingRungs",rungs);rungs.SetActive(!repair);
            Sign(repair?"REPAIR LADDER WITH 4 WOOD\nThen interact and hold forward":"PRACTICE LADDER\nInteract, then hold forward",objects,new Vector3(0f,2.5f,16.4f),6f);
        }
        private static void BuildUI(Transform root, int floor, PrototypePlayer player, PrototypeLevel level, PrototypeFlow flow)
        {
            var eventGo=Empty("EventSystem",root);var es=eventGo.AddComponent<UnityEngine.EventSystems.EventSystem>();var input=eventGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();input.AssignDefaultActions();
            var canvasGo=Empty("Canvas",root);var canvas=canvasGo.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920f,1080f);scaler.matchWidthOrHeight=0.5f;canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            var ui=canvasGo.AddComponent<PrototypeUI>();Set(ui,"_flow",flow);Set(ui,"_level",level);Set(ui,"_player",player);Set(ui,"_eventSystem",es);
            if(level==null)
            {
                var menu=Panel("Menu",canvasGo.transform,new Vector2(780f,720f));
                Text("Title",menu.transform,floor==0?"HORROR PROTOTYPE":"YOU WERE CAUGHT",new Vector2(0f,240f),new Vector2(730f,90f),48f);
                Text("Subtitle",menu.transform,floor==0?"Four floors. One way out.\nPrimitive-only college project":"Retry resets the current floor's items and monster.",new Vector2(0f,135f),new Vector2(700f,95f),28f);
                var start=Button("Start",menu.transform,floor==0?"START GAME":"RETRY FLOOR",new Vector2(0f,20f));if(floor==0)UnityEventTools.AddPersistentListener(start.onClick,flow.StartGame);else UnityEventTools.AddPersistentListener(start.onClick,flow.Retry);Set(ui,"_firstMain",start);
                var second=Button("Second",menu.transform,floor==0?"CONTROLS":"MAIN MENU",new Vector2(0f,-75f));if(floor==0)UnityEventTools.AddPersistentListener(second.onClick,ui.OpenControls);else UnityEventTools.AddPersistentListener(second.onClick,flow.MainMenu);
                var quit=Button("Quit",menu.transform,"QUIT",new Vector2(0f,-170f));UnityEventTools.AddPersistentListener(quit.onClick,flow.Quit);
                var controls=Panel("Controls",canvasGo.transform,new Vector2(850f,800f));Set(ui,"_controlsPanel",controls);
                Text("Instructions",controls.transform,"CONTROLS\n\nWASD / left stick: move\nMouse / right stick: look\nE / Cross: interact with looked-at object\nF / Square: flashlight\nEscape / Options: pause\nW / forward: climb; S: descend\nC / Circle: leave ladder\n\nMenus: mouse or d-pad/left stick + Cross\nKeypad: click digits or navigate buttons",new Vector2(0f,60f),new Vector2(800f,630f),30f);
                var back=Button("Back",controls.transform,"BACK",new Vector2(0f,-325f));UnityEventTools.AddPersistentListener(back.onClick,ui.CloseControls);Set(ui,"_firstControls",back);controls.SetActive(false);
            }
            else
            {
                var hud=Rect("HUD",canvasGo.transform,Vector2.zero,Vector2.zero);var hr=(RectTransform)hud.transform;hr.anchorMin=Vector2.zero;hr.anchorMax=Vector2.one;hr.offsetMin=hr.offsetMax=Vector2.zero;Set(ui,"_hud",hud);
                var objective=Text("Objective",hud.transform,"",Vector2.zero,new Vector2(760f,190f),29f);var or=objective.rectTransform;or.anchorMin=or.anchorMax=new Vector2(0f,1f);or.pivot=new Vector2(0f,1f);or.anchoredPosition=new Vector2(35f,-25f);objective.alignment=TMPro.TextAlignmentOptions.TopLeft;Set(ui,"_objectiveText",objective);
                Text("Crosshair",hud.transform,"+",Vector2.zero,new Vector2(30f,30f),30f);
                var prompt=Text("Prompt",hud.transform,"",new Vector2(0f,-390f),new Vector2(1500f,90f),28f);Set(ui,"_promptText",prompt);
                var pause=Panel("Pause",canvasGo.transform,new Vector2(760f,600f));Set(ui,"_pausePanel",pause);Text("Title",pause.transform,"PAUSED",new Vector2(0f,190f),new Vector2(700f,80f),48f);
                var resume=Button("Resume",pause.transform,"RESUME",new Vector2(0f,70f));UnityEventTools.AddPersistentListener(resume.onClick,ui.Resume);Set(ui,"_firstPause",resume);
                var retry=Button("Retry",pause.transform,"RESTART FLOOR",new Vector2(0f,-30f));UnityEventTools.AddPersistentListener(retry.onClick,flow.Retry);
                var main=Button("MainMenu",pause.transform,"MAIN MENU",new Vector2(0f,-130f));UnityEventTools.AddPersistentListener(main.onClick,flow.MainMenu);pause.SetActive(false);
                var keypad=Panel("Keypad",canvasGo.transform,new Vector2(760f,820f));Set(ui,"_keypadPanel",keypad);Text("Title",keypad.transform,"PASSWORD PANEL",new Vector2(0f,340f),new Vector2(700f,70f),44f);
                var code=Text("Entry",keypad.transform,"_ _ _ _",new Vector2(0f,250f),new Vector2(600f,75f),46f);Set(ui,"_codeText",code);
                for(int i=1;i<=9;i++){var b=Button("Digit"+i,keypad.transform,i.ToString(),new Vector2(((i-1)%3-1)*125f,140f-((i-1)/3)*90f),new Vector2(100f,75f));UnityEventTools.AddStringPersistentListener(b.onClick,ui.AppendDigit,i.ToString());if(i==1)Set(ui,"_firstKeypad",b);}
                var clear=Button("Clear",keypad.transform,"Clear",new Vector2(-180f,-140f),new Vector2(200f,75f));UnityEventTools.AddPersistentListener(clear.onClick,ui.ClearCode);
                var zero=Button("Zero",keypad.transform,"0",new Vector2(0f,-140f),new Vector2(100f,75f));UnityEventTools.AddStringPersistentListener(zero.onClick,ui.AppendDigit,"0");
                var backspace=Button("Backspace",keypad.transform,"Backspace",new Vector2(180f,-140f),new Vector2(200f,75f));UnityEventTools.AddPersistentListener(backspace.onClick,ui.Backspace);
                var enter=Button("Enter",keypad.transform,"ENTER",new Vector2(0f,-245f));UnityEventTools.AddPersistentListener(enter.onClick,ui.SubmitCode);
                var close=Button("Close",keypad.transform,"CLOSE",new Vector2(0f,-335f));UnityEventTools.AddPersistentListener(close.onClick,ui.CloseKeypad);keypad.SetActive(false);
                var ending=Panel("Ending",canvasGo.transform,new Vector2(800f,640f));Set(ui,"_endingPanel",ending);Text("Title",ending.transform,"YOU ESCAPED",new Vector2(0f,210f),new Vector2(740f,80f),48f);Text("Subtitle",ending.transform,"All four floors complete.",new Vector2(0f,110f),new Vector2(740f,70f),30f);
                var restart=Button("Restart",ending.transform,"PLAY AGAIN",new Vector2(0f,0f));UnityEventTools.AddPersistentListener(restart.onClick,flow.StartGame);Set(ui,"_firstEnding",restart);
                var endMain=Button("MainMenu",ending.transform,"MAIN MENU",new Vector2(0f,-110f));UnityEventTools.AddPersistentListener(endMain.onClick,flow.MainMenu);ending.SetActive(false);
                var message=Text("Feedback",canvasGo.transform,"",new Vector2(0f,-470f),new Vector2(1500f,65f),29f);message.color=new Color(1f,0.82f,0.35f);Set(ui,"_messageText",message);
            }
            var fade=Rect("TransitionFade",canvasGo.transform,Vector2.zero,Vector2.zero);var fr=(RectTransform)fade.transform;fr.anchorMin=Vector2.zero;fr.anchorMax=Vector2.one;fr.offsetMin=fr.offsetMax=Vector2.zero;fade.AddComponent<UnityEngine.UI.Image>().color=Color.black;var cg=fade.AddComponent<CanvasGroup>();cg.alpha=0f;cg.blocksRaycasts=false;Set(flow,"_fade",cg);
        }
    }
}
