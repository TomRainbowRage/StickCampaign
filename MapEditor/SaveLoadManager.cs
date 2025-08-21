using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace BetterNewLevelEditor
{
    public class SaveLoadManager : MonoBehaviour
    {
        public static List<GameObject> InstantiatedObjects = new List<GameObject>(); // LIST OF INSTANCES

        public static List<SerialiseGameObject> serialiseGameObjects = new List<SerialiseGameObject>();
        
        public static void SaveLevel(string name)
        {
            Debug.Log("Saving Level " + name);

            foreach(GameObject instance in InstantiatedObjects)
            {
                InstantiatedObject instantiatedObject = new InstantiatedObject();

                if(instance.GetComponent<InstanceMetadata>())
                {
                    instantiatedObject.hasPrefab = true;
                    instantiatedObject.DictName = instance.GetComponent<InstanceMetadata>().DictName;
                    instantiatedObject.Name = instance.GetComponent<InstanceMetadata>().ItemName;
                    instantiatedObject.Path = new List<int>();
                    instantiatedObject.id = instance.GetComponent<InstanceMetadata>().id;
                }
                else
                {
                    if(!instance.transform.root.GetComponent<InstanceMetadata>()) { Debug.LogError("Unable To Serialise " + instance.name + " As it does not have metadata"); continue; }

                    GameObject instanceRoot = instance.transform.root.gameObject;

                    instantiatedObject.hasPrefab = false;
                    instantiatedObject.DictName = instanceRoot.GetComponent<InstanceMetadata>().DictName;
                    instantiatedObject.Name = instanceRoot.GetComponent<InstanceMetadata>().ItemName;
                    instantiatedObject.Path = new List<int>();
                    instantiatedObject.ChildOfID = instanceRoot.GetComponent<InstanceMetadata>().id;

                    GameObject rootReach = instance;

                    while(rootReach != instanceRoot)
                    {
                        instantiatedObject.Path.Add(rootReach.transform.GetSiblingIndex());
                        rootReach = rootReach.transform.parent.gameObject;
                    }
                    
                }


                SerialiseGameObject serialiseGameObject = new SerialiseGameObject();

                // ROTATE AROUND X, LIKE ACTUALLY I TESTED

                serialiseGameObject.prefab = instantiatedObject;
                serialiseGameObject.localPosition = Vector3Ser.Vector3(instance.transform.localPosition);
                serialiseGameObject.RotateX = instance.transform.localRotation.eulerAngles.x;
                serialiseGameObject.localScale = Vector3Ser.Vector3(instance.transform.localScale);


                serialiseGameObjects.Add(serialiseGameObject);


            }


            string savePath = Path.Combine(Application.streamingAssetsPath, name + ".bin");

            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None);
            formatter.Serialize(stream, serialiseGameObjects);
            stream.Close();
        }

        public static void LoadLevel(string name)
        {
            Debug.Log("Loading Level " + name);

            foreach(EditorSafe editorSafe in FindObjectsOfType<EditorSafe>())
            {
                if(editorSafe.gameObject.name != "SpawnPoint")
                {
                    Destroy(editorSafe.gameObject);
                }
                
            }
            // CLEARING THE SCENE

            string savePath = Path.Combine(Application.streamingAssetsPath, name + ".bin");
            if(!File.Exists(savePath)) { return; }

            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream(savePath, FileMode.Open, FileAccess.Read, FileShare.None);
            serialiseGameObjects = (List<SerialiseGameObject>)formatter.Deserialize(stream);
            stream.Close();

            List<GameObject> loadedObjects = new List<GameObject>();

            foreach(SerialiseGameObject gmObject in serialiseGameObjects)
            {

                if(gmObject.prefab.hasPrefab == true)
                {
                    Dictionary<string, GameObject> dictTheme = ResourceManager.getDictFromName(gmObject.prefab.DictName);

                    GameObject instantiatedObject = Instantiate(dictTheme[gmObject.prefab.Name], null);
                    instantiatedObject.transform.localPosition = new Vector3(gmObject.localPosition.x, gmObject.localPosition.y, gmObject.localPosition.z);
                    instantiatedObject.transform.localRotation = Quaternion.Euler(gmObject.RotateX, instantiatedObject.transform.localRotation.eulerAngles.y, instantiatedObject.transform.localRotation.eulerAngles.z);
                    instantiatedObject.transform.localScale = new Vector3(gmObject.localScale.x, gmObject.localScale.y, gmObject.localScale.z);

                    instantiatedObject.AddComponent<EditorSafe>().Start_Add();

                    instantiatedObject.GetComponent<InstanceMetadata>().id = gmObject.prefab.id;

                    loadedObjects.Add(instantiatedObject);
                }
                else
                {
                    // Not Dealing with small Edit Mode RN


                    // WORKING CODE??
                    /*
                    Dictionary<string, GameObject> dictTheme = ResourceManager.getDictFromName(gmObject.prefab.DictName);

                    GameObject rootObjectInstantiate = null;

                    GameObject instantiateOn = rootObjectInstantiate;

                    foreach(GameObject g in loadedObjects)
                    {
                        if(g.GetComponent<InstanceMetadata>().id == gmObject.prefab.ChildOfID)
                        {
                            rootObjectInstantiate = g;
                        }
                    }

                    if(rootObjectInstantiate == null) { Debug.LogError("Unable To Find parent so not instantiating"); continue; }

                    try
                    {
                        foreach(int i in gmObject.prefab.Path)
                        {
                            instantiateOn = instantiateOn.transform.GetChild(i).gameObject;
                        }
                    }
                    catch
                    {
                        Debug.LogError("Unable to find child to instantiate on");
                        continue;
                    }
                    */

                    

                    


                }
            }
        }



    }

    public class InstanceMetadata : MonoBehaviour
    {
        public string DictName;
        public string ItemName;

        public int id;

    }

    [Serializable]
    public class InstantiatedObject
    {
        //public GameObject Instance;

        public bool hasPrefab; // Determins whether it is defined in dictionary to instantiate

        public string DictName; public string Name; // Path to Prefab OR Path to Root prefab

        public int id;


        public int ChildOfID;
        public List<int> Path = new List<int>(); // Path to Prefab IN root object IE: Child 0 of Child 4

    }

    [Serializable]
    public class SerialiseGameObject
    {
        public InstantiatedObject prefab;

        public Vector3Ser localPosition;
        public float RotateX;
        public Vector3Ser localScale;
    }

    [Serializable]
    public class Vector3Ser
    {
        public float x;
        public float y;
        public float z;

        public static Vector3Ser Vector3(Vector3 vec3)
        {
            return new Vector3Ser() {x = vec3.x, y = vec3.y, z = vec3.z};
        }
    }
}
