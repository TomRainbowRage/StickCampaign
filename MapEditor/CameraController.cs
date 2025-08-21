using System;
using System.Collections;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx;
using HarmonyLib;
using LevelEditor;
using StickCampaign;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using RuntimeGizmos;

namespace BetterNewLevelEditor
{
    class CameraController : MonoBehaviour
    {
        private float speed = 1; // 0.01f,2
        private float zoomAmount = 6;

        private Vector3 panStart;
        private Camera cam;
        private AspectFixFix aspectFix;

        private float lerpTime = 1;
        private Vector2 offsetCamLerp = new Vector2(0, 2);

        private void Start() {
            cam = GetComponent<Camera>();
            aspectFix = GetComponent<AspectFixFix>();
        }

        private void Update() 
        {
            if(!LevelManager.playtesting && !LevelEditorLogic.isMouseInEditor)
            {
                if(Input.GetMouseButtonDown(1)){
                panStart = cam.ScreenToWorldPoint(Input.mousePosition);
                }

                if(Input.GetMouseButton(1)){
                    Vector3 direction = panStart - cam.ScreenToWorldPoint(Input.mousePosition);
                    cam.transform.position += direction * speed;
                }

                if(Input.GetAxis("Mouse ScrollWheel") != 0) {
                    //cam.transform.localPosition += Vector3.forward * Input.GetAxis("Mouse ScrollWheel") * 200;
                    aspectFix.mapSize -= Input.GetAxis("Mouse ScrollWheel") * zoomAmount;

                }
                
            }
            else if(LevelManager.playtesting)
            {
                transform.position = Vector3.Lerp(transform.position, new Vector3(transform.position.x, LevelManager.CharacterHead.position.y + offsetCamLerp.y, LevelManager.CharacterHead.position.z + offsetCamLerp.x), lerpTime * Time.deltaTime);
            }
            

            
        }
    }
}
