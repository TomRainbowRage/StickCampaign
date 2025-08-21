using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using BepInEx;
using HarmonyLib;
using InControl;
using LevelEditor;
using RuntimeGizmos;
using StickCampaign;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BetterNewLevelEditor
{
    public class LevelEditorLogic : MonoBehaviour
    {
        public static bool isMouseInEditor = false;

        public static LevelEditorLogic Instance = null;

        public static TransformGizmo transformGizmoInstance = null;
        public static List<GameObject> clipboard = new List<GameObject>();

        //private static bool rectTool;

        public void Awake()
        {
            Instance = this;
        }

        public void Start()
        {
            transformGizmoInstance = LevelManager.screenshotCam.GetComponent<TransformGizmo>();
        }

        public void Update()
        {
            /*
            foreach(KeyValuePair<GameObject, GameObject> gameObjectOutline in LevelManager.currentlyOutlinedInstance)
            {
                gameObjectOutline.Value.transform.localPosition = new Vector3(9, gameObjectOutline.Key.transform.localPosition.y, gameObjectOutline.Key.transform.localPosition.z);
            }
            */

            /*
            if(Input.mousePosition.x < 396 && Input.mousePosition.y > 1040 && isMouseInEditor == false) // 1040 y +
            {
                Debug.Log("RESOURCE BROWSER");
                isMouseInEditor = true;
                LevelManager.screenshotCam.GetComponent<TransformGizmo>().useRaycast = false;
            }
            else if(Input.mousePosition.x > 1386 && Input.mousePosition.y < 425 && UIGUI.showPropertyWindow && isMouseInEditor == false)
            {
                Debug.Log("PROPERTY WINDOW");
                isMouseInEditor = true;
                LevelManager.screenshotCam.GetComponent<TransformGizmo>().useRaycast = false;
            }
            else if(isMouseInEditor == true && Input.mousePosition.x > 396 && Input.mousePosition.y < 1040)
            {
                Debug.Log("OTHER RANDOM PLACE");
                isMouseInEditor = false;
                LevelManager.screenshotCam.GetComponent<TransformGizmo>().useRaycast = true;
            }
            */

            /*

            if(transformGizmoInstance.mainTargetRoot != null && transformGizmoInstance.transformingType == TransformType.CustomRotate)
            {
                if(Input.GetMouseButtonDown(0))
                {

                }
            }

            */

            if(Input.GetKeyDown(KeyCode.Delete))
            {
                if(transformGizmoInstance.mainTargetRoot != null)
                {
                    SaveLoadManager.InstantiatedObjects.Remove(transformGizmoInstance.mainTargetRoot.gameObject);
                    Destroy(transformGizmoInstance.mainTargetRoot.gameObject);
                }
            }

            if(Input.GetKey(transformGizmoInstance.ActionKey))
            {
                if(Input.GetKeyDown(KeyCode.C))
                {
                    // COPY

                    //transformGizmoInstance.ClearTargets();
                    if(clipboard.Count > 0)
                    {
                        foreach(GameObject gmObj in clipboard)
                        {
                            Destroy(gmObj);
                        }
                        
                        clipboard.Clear();
                    }

                    foreach(KeyValuePair<Transform, TargetInfo> keyValue in transformGizmoInstance.targetRoots)
                    {
                        GameObject newObject = Instantiate(keyValue.Key.gameObject, keyValue.Key.position, keyValue.Key.rotation, keyValue.Key.parent);
                        newObject.SetActive(false);

                        //clipboard = newObject;
                        clipboard.Add(newObject);
                        //transformGizmoInstance.AddTarget(newObject.transform);
                    }
                }
                else if(Input.GetKeyDown(KeyCode.V))
                {
                    // PASTE
                    transformGizmoInstance.ClearTargets();

                    foreach(GameObject clipbaordObj in clipboard)
                    {
                        GameObject pastedObject = Instantiate(clipbaordObj, clipbaordObj.transform.position, clipbaordObj.transform.rotation, clipbaordObj.transform.parent);

                        pastedObject.GetComponent<InstanceMetadata>().id = LevelManager.GlobalID;
                        LevelManager.GlobalID += 1;

                        pastedObject.SetActive(true);

                        SaveLoadManager.InstantiatedObjects.Add(pastedObject);

                        transformGizmoInstance.AddTarget(pastedObject.transform);
                    }

                    

                    //clipboard.SetActive(true);
                    //transformGizmoInstance.AddTarget(clipboard.);

                }
            }

            if(Input.mousePosition.x > 396 && Input.mousePosition.y < 1040 && isMouseInEditor == true)
            {
                Debug.Log("OTHER RANDOM PLACE");
                isMouseInEditor = false;
                LevelManager.screenshotCam.GetComponent<TransformGizmo>().useRaycast = true;
            }
            else if((Input.mousePosition.x < 396 || Input.mousePosition.y > 1040 || (Input.mousePosition.x < 396 && Input.mousePosition.y > 1040)) && isMouseInEditor == false)
            {
                Debug.Log("RESOURCE BROWSER");
                isMouseInEditor = true;
                LevelManager.screenshotCam.GetComponent<TransformGizmo>().useRaycast = false;
            }
            else if(Input.mousePosition.x > 1386 && Input.mousePosition.y < 425 && UIGUI.showPropertyWindow && isMouseInEditor == false)
            {
                Debug.Log("PROPERTY WINDOW");
                isMouseInEditor = true;
                LevelManager.screenshotCam.GetComponent<TransformGizmo>().useRaycast = false;
            }
        }

        public static void OnButtonPressed(string name, object[] param = null)
        {
            switch (name)
            {
                case "Play":

                LevelManager.Instance.EnterPlayMode();

                break;
                case "Quit":

                if(LevelManager.DestoryStoreObjs)
                {
                    ResourceManager.DestoryStoredObjs();
                }
                

                Action QuitLevelEditor = delegate()
                {
                    AudioListener.pause = false;
                    //UnityEngine.Object.FindObjectOfType<LevelCreator>().Destruct();
                    PauseManager.isPaused = false;
                    Time.timeScale = 1f;
                    TimeHandler.managerTime = 1f;
                    TimeHandler.pauseTime = 1f;
                    DisableIfPlayed.hasPlayed = true;
                    SceneManager.LoadScene("MainScene");
                };

                QuitLevelEditor();

                break;
                case "Save":

                SaveLoadManager.SaveLevel(FindObjectOfType<UIGUI>().MapName);

                break;
                case "Load":

                SaveLoadManager.LoadLevel(FindObjectOfType<UIGUI>().MapName);

                break;
                case "Transform":

                LevelManager.screenshotCam.GetComponent<TransformGizmo>().transformType = TransformType.Move;

                break;
                case "Rotate":

                LevelManager.screenshotCam.GetComponent<TransformGizmo>().transformType = TransformType.Rotate;

                break;
                case "Scale":

                LevelManager.screenshotCam.GetComponent<TransformGizmo>().transformType = TransformType.Scale;

                break;
                case "Rect":

                LevelManager.screenshotCam.GetComponent<TransformGizmo>().transformType = TransformType.RectTool;

                break;

                case "Object":

                GameObject instantObject = ResourceManager.getDictFromName((string)param[1])[(string)param[0]];
                LevelManager.Instance.MakeGameObject(instantObject);

                break;
                

                
            }
        }
    }
}