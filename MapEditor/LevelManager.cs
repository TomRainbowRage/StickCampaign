using System;
using System.Collections;
using System.Collections.Generic;
//using System.ComponentModel;
using System.Net;
using System.Text.RegularExpressions;
using BepInEx;
using HarmonyLib;
using InControl;
using LevelEditor;
using RuntimeGizmos;
using StickCampaign;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BetterNewLevelEditor
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance;
        public static ResourceManager resourceManager = null;

        public static GameObject screenshotCam = null;
        public static Transform CharacterHead;
        public static Transform SpawnPoint = null;


        public static bool DestoryStoreObjs = false;
        public static bool playtesting = false;

        public static float SizeBefore = 0;
        public static Vector3 PosBefore = Vector3.zero;

        public static int GlobalID = 0;

        public static Dictionary<GameObject, GameObject> currentlyOutlinedInstance = new Dictionary<GameObject, GameObject>(); // Proper Object, Outline Object

        public static float sizeMultiplier = 1.1f;

        private Material outlineMat;

        public void Awake()
        {
            Instance = this;
            resourceManager = gameObject.AddComponent<ResourceManager>();
        }

        public void Start()
        {
            SceneManager.activeSceneChanged += ChangedActiveScene;
            Harmony harmony = new Harmony("LevelEditor_HARMONY");
            harmony.PatchAll(typeof(HarmonyEditor));
            //OverrideEditorButton();
        }

        public void Update()
        {
            if(Input.GetKeyDown(KeyCode.Escape) && playtesting)
            {
                ExitPlayMode();
            }
        }

        /*
        public void Update()
        {
            if(Input.GetKeyDown(KeyCode.Equals))
            {
                PrivateRevert.RunPrivateFunction(typeof(HealthHandler), FindObjectOfType<HealthHandler>(), "Die", new object[] {});
            }
            else if(Input.GetKeyDown(KeyCode.Minus))
            {
                FindObjectOfType<Controller>().inactive = true;
            }
        }
        */

        public void EnterPlayMode()
        {
            playtesting = true;

            SizeBefore = GameObject.Find("Main Camera").GetComponent<AspectFixFix>().mapSize;
            PosBefore = GameObject.Find("Main Camera").transform.position;

            GameObject.Find("Main Camera").GetComponent<AspectFixFix>().mapSize = 9.4f;
            

            gameObject.GetComponent<UIGUI>().drawGUI = false;
            //GameObject.Find("Main Camera").GetComponent<BetterNewLevelEditor.CameraController>().enabled = false;
            
            GameObject.Find("Main Camera").GetComponent<TransformGizmo>().enabled = false;

            LevelEditorLogic.Instance.enabled = false;

            foreach(EditorSafe editorSafes in FindObjectsOfType<EditorSafe>())
            {
                editorSafes.EnablePlayMode();
            }

            EnterPlayModeCharacter();
        }

        public void ExitPlayMode()
        {
            playtesting = false;

            GameObject.Find("Main Camera").GetComponent<AspectFixFix>().mapSize = SizeBefore;
            GameObject.Find("Main Camera").transform.position = PosBefore;

            gameObject.GetComponent<UIGUI>().drawGUI = true;
            //GameObject.Find("Main Camera").GetComponent<BetterNewLevelEditor.CameraController>().enabled = true;
            
            GameObject.Find("Main Camera").GetComponent<TransformGizmo>().enabled = true;

            LevelEditorLogic.Instance.enabled = true;

            foreach(EditorSafe editorSafes in FindObjectsOfType<EditorSafe>())
            {
                editorSafes.EnableEditorMode();
            }

            ExitPlayModeCharacter();
        }

        private void ExitPlayModeCharacter()
        {
            LevelEditorInputManager.SetNewInputState(true, true);
            foreach(Controller c in FindObjectsOfType<Controller>())
            {
                Destroy(c.gameObject);
            }
        }

        private void EnterPlayModeCharacter()
        {

            Debug.Log("Spawning Players...");

			GameObject characterObject = ResourcesManager.Instance.CharacterObject;
			Vector3 position = new Vector3(0f, SpawnPoint.position.y, SpawnPoint.position.z);

			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(characterObject, position, Quaternion.identity);
            CharacterActions characterActions = CharacterActions.CreateWithAnyBindings();
            characterActions.Device = null;
            gameObject.GetComponent<Controller>().TakeLocalControl(characterActions);

            CharacterHead = gameObject.transform.GetChild(0).GetChild(0);

            GameObject.Find("Main Camera").transform.position = new Vector3(GameObject.Find("Main Camera").transform.position.x, LevelManager.CharacterHead.position.y, LevelManager.CharacterHead.position.z);
            
            //LevelObject newObject = new LevelObject(gameObject, gameObject.name, null, int.MinValue);
            //LevelEditor.LevelManager.Instance.AddNewPlacedLevelObject(newObject, false);
        }


        public void MakeGameObject(GameObject prefab)
        {
            Debug.Log("Object Instantiate = " + prefab.name);
            // offset -40 z
            GameObject instantiated = Instantiate(prefab, null, true);

            instantiated.GetComponent<InstanceMetadata>().id = GlobalID;
            GlobalID += 1;

            instantiated.transform.position = new Vector3(instantiated.transform.position.x, 0, -40);
            instantiated.AddComponent<EditorSafe>().Start_Add();

            

            SaveLoadManager.InstantiatedObjects.Add(instantiated);
        }

        public void MakeOutlineOfObject(GameObject gmOBJ)
        {
            GameObject selection = Instantiate(gmOBJ, gmOBJ.transform.parent);

            currentlyOutlinedInstance.Add(gmOBJ, selection);

            //selection.transform.localPosition = new Vector3(9, gmOBJ.transform.localPosition.y, gmOBJ.transform.localPosition.z); // X = 9
            selection.transform.localRotation = gmOBJ.transform.localRotation;
            selection.transform.localScale = gmOBJ.transform.localScale * sizeMultiplier;

            foreach(Component c in selection.GetComponentsInChildren<Component>(true))
            {
                //Debug.Log("c name " + c.GetType().ToString());
                if(!(c.GetType() == typeof(Transform) || c.GetType() == typeof(MeshFilter) || c.GetType() == typeof(MeshRenderer) || c.GetType() == typeof(SpriteRenderer)))
                {
                    Destroy(c);
                }
            }

            selection.transform.SetParent(gmOBJ.transform);

            selection.transform.localPosition = Vector3.zero;
            selection.transform.position = new Vector3(9, selection.transform.position.y, selection.transform.position.z);

            if(outlineMat == null) { outlineMat = new Material(Shader.Find("Unlit/Color")); outlineMat.color = Color.white; outlineMat.name = "outlineMatNew"; }

            if(selection.GetComponentInChildren<SpriteRenderer>() || selection.GetComponent<SpriteRenderer>())
            {
                //Debug.Log("Has SpriteRenderer");

                foreach(SpriteRenderer spriteRend in selection.GetComponentsInChildren<SpriteRenderer>())
                {
                    for(int i = 0; i < spriteRend.materials.Length; i++)
                    {
                        spriteRend.materials[i] = outlineMat;
                        //Debug.Log("Changed Materials Index " + i + " To Outline Mat " + spriteRend.materials[i]);
                    }

                    spriteRend.color = Color.white;

                    spriteRend.material = outlineMat;
                    spriteRend.sharedMaterial = outlineMat;
                    
                }

                
                for(int i = 0; i < selection.GetComponent<SpriteRenderer>().materials.Length; i++)
                {
                    selection.GetComponent<SpriteRenderer>().materials[i] = outlineMat;
                    //Debug.Log("Changed Materials Index " + i + " To Outline Mat " + selection.GetComponent<SpriteRenderer>().materials[i]);
                }

                selection.GetComponent<SpriteRenderer>().color = Color.white;

                selection.GetComponent<SpriteRenderer>().material = outlineMat;
                selection.GetComponent<SpriteRenderer>().sharedMaterial = outlineMat;
            }
            else if(selection.GetComponentInChildren<MeshRenderer>() || selection.GetComponent<MeshRenderer>())
            {
                //Debug.Log("Has MeshRenderer");

                foreach(MeshRenderer meshRend in selection.GetComponentsInChildren<MeshRenderer>())
                {
                    for(int i = 0; i < meshRend.materials.Length; i++)
                    {
                        meshRend.materials[i] = outlineMat;
                        //Debug.Log("Changed Materials Index " + i + " To Outline Mat " + meshRend.materials[i]);
                    }

                    meshRend.material = outlineMat;
                    meshRend.sharedMaterial = outlineMat;
                }

                for(int i = 0; i < selection.GetComponent<MeshRenderer>().materials.Length; i++)
                {
                    selection.GetComponent<MeshRenderer>().materials[i] = outlineMat;
                    //Debug.Log("Changed Materials Index " + i + " To Outline Mat " + selection.GetComponent<MeshRenderer>().materials[i]);
                }

                selection.GetComponent<MeshRenderer>().material = outlineMat;
                selection.GetComponent<MeshRenderer>().sharedMaterial = outlineMat;


            }





        }
        

        private void ChangedActiveScene(Scene current, Scene next)
        {
            string currentName = next.name;

            switch (currentName)
            {
                case "MainScene":

                //OverrideEditorButton();
                if(this.gameObject.GetComponent<UIGUI>()) { Destroy(this.gameObject.GetComponent<UIGUI>()); }

                break;

                case "LevelEditor":

                //StartCoroutine(SceneSwap());
                foreach(GameObject obj in SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    
                    if(obj.name == "Canvas" || obj.name == "Canvas" || obj.name == "Cameras" || obj.name == "InControl" || obj.name == "Directional Light" || obj.name == "Barriers" || obj.name == "ScreenShakeBase")
                    {
                        continue;
                    }
                    else
                    {
                        Destroy(obj.gameObject);
                    }
                }

                foreach(Camera camOBJ in GameObject.Find("Cameras").GetComponentsInChildren<Camera>(true))
                {
                    if(camOBJ.name == "ScreenshotCamera")
                    {
                        Destroy(camOBJ.gameObject);
                    }
                }

                Destroy(GameObject.Find("Canvas").GetComponent<EnableObjectsOnAwake>());
                foreach(WhiteTextOnHover whitetext in GameObject.Find("Canvas").GetComponentsInChildren<WhiteTextOnHover>(true))
                {
                    Destroy(whitetext);
                }

                for(int i = 0; i < GameObject.Find("Canvas").transform.childCount; i++)
                {
                    GameObject.Find("Canvas").transform.GetChild(i).gameObject.SetActive(false);
                }


                Debug.Log("----------------------------");
                Debug.Log(" ");
                Debug.Log("LOADED LEVEL");
                Debug.Log(" ");
                Debug.Log("----------------------------");
                


                //SceneManager.LoadScene("Castle1", LoadSceneMode.Additive);
                


                
                GameObject screenCamera = GameObject.Find("Main Camera");
                screenCamera.transform.SetParent(GameObject.Find("Cameras").transform);

                screenCamera.transform.SetParent(null);

                Camera cam = screenCamera.GetComponent<Camera>();
                cam.pixelRect = new Rect(0, 0, 1920, 1080);
                cam.rect = new Rect(0, 0, 1, 1);

                TransformGizmo transformGizmo = cam.gameObject.AddComponent<TransformGizmo>();
                transformGizmo.transformType = TransformType.Move;
                transformGizmo.useRaycast = true;
                transformGizmo.selectionMask = ~(1 << 27);

                transformGizmo.boxSize = 0.015f;
                transformGizmo.planeSize = 0.0175f;
                transformGizmo.triangleSize = 0.015f;

                transformGizmo.handleLength = 0.125f;

                transformGizmo.allMoveHandleLengthMultiplier = 0.5f;
                transformGizmo.allRotateHandleLengthMultiplier = 0.7f;
                transformGizmo.allScaleHandleLengthMultiplier = 0.8f;

                transformGizmo.moveSpeedMultiplier = 1;
                transformGizmo.rotateSpeedMultiplier = 0.5f;
                transformGizmo.scaleSpeedMultiplier = 0.5f;

                cam.transform.tag = "MainCamera";

                Destroy(cam.GetComponent<CameraColor>());

                GameObject gCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                gCube.transform.SetParent(screenCamera.transform);
                gCube.transform.localPosition = Vector3.zero;
                        
                screenCamera.transform.position = new Vector3(-10, 0, -40);

                screenCamera.AddComponent<CameraController>();

                Destroy(screenCamera.GetComponent<AspectFix>());
                screenCamera.AddComponent<AspectFixFix>();

                screenshotCam = screenCamera;

                OnInitEditor();

                break;
            }
        }

        public void OnInitEditor()
        {
            //EditorUI.CreateCanvas();
            //EditorUI.CanvasObject = GameObject.Find("Canvas").transform;
            //EditorUI.CanvasObject.gameObject.AddComponent<IMG2Sprite>();
            //EditorUI.CanvasObject.gameObject.AddComponent<EditorUI>().CreateUI();
            this.gameObject.AddComponent<UIGUI>().drawGUI = false;
            this.gameObject.GetComponent<UIGUI>().drawLoadingSceen = true;

            GameObject logicUnit = new GameObject("LogicUnit");
            logicUnit.AddComponent<LevelEditorLogic>();

            BackGround_Better.CreateBackGroundObjects(2.2f, 12, 3, 0.2f, GameObject.Find("Main Camera").GetComponent<Camera>());

            ResourceManager.GetALLWantedAssets(delegate {OnceDoneLoaded(); });

            /*
            GameObject BackGroundObj = new GameObject("BackGround");
            BackGroundObj.transform.position = new Vector3(3.18f, -10, -60);
            BackGroundObj.transform.localRotation = Quaternion.Euler(0, 270, 0);
            */
            //BackGroundObj.transform.localScale = new Vector3(2.2f, 2.2f, 2.2f);

            //BackGroundObj.AddComponent<BackGround_Better>().CreateBackGroundObjects(2.2f, GameObject.Find("ScreenshotCamera").GetComponent<Camera>());
        }

        public void OnceDoneLoaded()
        {
            ObjectTitle objectTitle = new ObjectTitle() { name = "Themes", objectCategories = new List<ObjectCategory>()
            {
                new ObjectCategory() {name = "Woods", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Desert", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Factory", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Castle", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Winter", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Laser", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Western", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Lava", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Xmas", objectItems = new List<ObjectItem>()},
                new ObjectCategory() {name = "Halloween", objectItems = new List<ObjectItem>()},
            }};

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Woods)
            {
                string theme = "Woods";
                //Debug.LogWarning("Load Tex " + keyValue.Value.name + " " + theme);
                objectTitle.objectCategories[0].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Desert)
            {
                string theme = "Desert";
                objectTitle.objectCategories[1].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Factory)
            {
                string theme = "Factory";
                objectTitle.objectCategories[2].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Castle)
            {
                string theme = "Castle";
                objectTitle.objectCategories[3].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Winter)
            {
                string theme = "Winter";
                objectTitle.objectCategories[4].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Laser)
            {
                string theme = "Laser";
                objectTitle.objectCategories[5].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Western)
            {
                string theme = "Western";
                objectTitle.objectCategories[6].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Lava)
            {
                string theme = "Lava";
                objectTitle.objectCategories[7].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Xmas)
            {
                string theme = "Xmas";
                objectTitle.objectCategories[8].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            foreach(KeyValuePair<string, GameObject> keyValue in ResourceManager.Objs_Halloween)
            {
                string theme = "Halloween";
                objectTitle.objectCategories[9].objectItems.Add(new ObjectItem() { name = keyValue.Key, IntantPrefab = keyValue.Value, tex = IMG2Sprite.GetTexture("Object_Thumbnails", keyValue.Value.name + " " + theme, Color.white, false)});
            }

            Debug.Log("Clearing List, Adding new");

            this.gameObject.GetComponent<UIGUI>().objectTitles.Clear();
            this.gameObject.GetComponent<UIGUI>().objectTitles.Add(objectTitle);

            Debug.Log("Starting UIGUI");

            this.gameObject.GetComponent<UIGUI>().Start();

            Debug.Log("DRAW LOADING");

            this.gameObject.GetComponent<UIGUI>().drawLoadingSceen = false;
            this.gameObject.GetComponent<UIGUI>().drawGUI = true;

            SpawnPoint = new GameObject("SpawnPoint").transform;
            SpawnPoint.localPosition = new Vector3(0, 0, -40f);
            SpawnPoint.rotation = Quaternion.Euler(0, 90, 90);
            SpawnPoint.localScale = new Vector3(0.125f, 0.125f, 0.125f);

            SpriteRenderer spriteRenderer = SpawnPoint.gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = Sprite.Create(IMG2Sprite.GetTexture(Color.yellow, 500, 500), new Rect(0, 0, 500, 500), new Vector2(0, 0), 100f); // SHOULD WORK NOW
            spriteRenderer.size = new Vector2(25, 25);

            SpawnPoint.gameObject.AddComponent<EditorSafe>();

            //LoadSampleScene("Castle1");



        }



        public void LoadSampleScene(string sceneName)
        {
            Debug.Log("---------------------------------------Called");

            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);

            StartCoroutine(LoadSampleSceneCoru(sceneName));
        }

        public IEnumerator LoadSampleSceneCoru(string sceneName)
        {
            yield return new WaitForSeconds(5f);
            GameObject MapHolder = SceneManager.GetSceneByName(sceneName).GetRootGameObjects()[0];
            Destroy(MapHolder.GetComponent<MapInfo>());
            Destroy(MapHolder.GetComponentInChildren<BackGround>().gameObject);

            while(MapHolder.transform.childCount > 0)
            {
                MapHolder.transform.GetChild(0).gameObject.AddComponent<EditorSafe>().Start_Add();
                MapHolder.transform.GetChild(0).SetParent(null);
            }
            

            


            /*
            //for(int i = 0; i < MapHolder.transform.childCount; i++)
            Debug.Log("childCount = " + MapHolder.transform.childCount);

            for(int i = 0; i < MapHolder.transform.childCount; i++)
            {
                Transform Child = MapHolder.transform.GetChild(i);
                Debug.Log("Child " + Child.name);
                Child.SetParent(null);
            }

            yield return new WaitForSeconds(1);

            for(int i = 0; i < MapHolder.transform.childCount; i++)
            {
                Transform Child = MapHolder.transform.GetChild(i);
                Child.SetParent(null);
                

                Child.gameObject.AddComponent<EditorSafe>().Start_Add();
            }
            */
        }
    }

    class HarmonyEditor : MonoBehaviour
    {
        [HarmonyPatch(typeof(PauseManager), "GoToLevelEditor")]
        [HarmonyPrefix]
        static bool LevelEditorPrefix()
        {
            GameObject screenCamera = GameObject.Find("ScreenshotCamera");
            DontDestroyOnLoad(screenCamera);

            Debug.Log("----------------------------");
            Debug.Log("OnEDITOR");
            Debug.Log("----------------------------");

            // Runs original
            return true;
        }
    }
}

