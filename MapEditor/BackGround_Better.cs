using System;
using System.Collections;
using System.Net;
using System.Text.RegularExpressions;
using BepInEx;
using HarmonyLib;
using LevelEditor;
using StickCampaign;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BetterNewLevelEditor
{
    public class BackGround_Better : MonoBehaviour
    {
        public static void CreateBackGroundObjects(float backgroundScale, int amount, int height,  float parralaxEffect, Camera cam)
        {
            GameObject BackGroundOBJ = new GameObject("BackGround");
            BackGroundOBJ.transform.SetParent(cam.transform);
            BackGroundOBJ.transform.localPosition = Vector3.zero;
            

            GameObject CastleGroundOBJS = new GameObject("Castle_Parra");
            CastleGroundOBJS.transform.SetParent(BackGroundOBJ.transform);
            CastleGroundOBJS.transform.localPosition = Vector3.zero;

            for(int y = 0; y < height; y++)
            {
                for(int x = 0; x < amount; x++)
                {
                    
                    GameObject BackGroundObj = new GameObject("Object_ " + x + " " + y);
                    BackGroundObj.transform.SetParent(CastleGroundOBJS.transform);
                    BackGroundObj.transform.localPosition = new Vector3(0 + ((19.2f * x) * backgroundScale), 0 + ((10.8f * 0) * backgroundScale), 0);
                    BackGroundObj.transform.localRotation = Quaternion.identity;
                    BackGroundObj.transform.localScale = new Vector3(backgroundScale, backgroundScale, backgroundScale);

                    Sprite backGroundSprite = Sprite.Create(IMG2Sprite.GetTexture("BackGrounds", "castle_background"), new Rect(0, 0, 1920, 1080), Vector2.zero);

                    SpriteRenderer spriteRenderer = BackGroundObj.AddComponent<SpriteRenderer>();
                    spriteRenderer.size = new Vector2(19.2f, 10.8f);
                    spriteRenderer.sprite = backGroundSprite;
                    spriteRenderer.color = new Color(0.3308824f, 0.3308824f, 0.3308824f);

                    BackGroundObj.transform.localPosition = new Vector3(BackGroundObj.transform.localPosition.x - (((19.20f * amount) / 2) * backgroundScale), (BackGroundObj.transform.localPosition.y - ((10.80f / 2) * backgroundScale * ((y + 1) * 2))) + (((10.80f * 2.2f) * height) / 2), 20);
                    
                }
            }

            

            //BackGroundOBJ.transform.rotation = Quaternion.Euler(0, 90, 0);
            BackGroundOBJ.transform.localRotation = Quaternion.identity;
            //BackGroundOBJ.transform.localPosition = new Vector3(0 - (((19.20f * 3) / 2) * 2.2f), 0 - ((10.80f / 2) * 2.2f), 20);

            BackGround_Better background_ins = CastleGroundOBJS.AddComponent<BackGround_Better>();
            background_ins.cam = cam.gameObject;
            background_ins.parallaxEffect = parralaxEffect;
            

            //this.gameObject.transform.position = new Vector3(3.18f, this.gameObject.transform.position.y - ((tile_y - 1) * 10), this.gameObject.transform.position.z - (tile_x * 10));
        }

        private float length, startpos;
        public GameObject cam;
        public float parallaxEffect;

        void Start()
        {
            startpos = transform.localPosition.x;
            length = GetComponentInChildren<SpriteRenderer>().bounds.size.z;
        }

        void FixedUpdate()
        {
            //float temp = cam.transform.position.z * (1 - parallaxEffect);

            float distX = cam.transform.position.z * parallaxEffect;
            float distY = 0 - (cam.transform.position.y * parallaxEffect);

            transform.localPosition = new Vector3(startpos + distX, startpos + distY, transform.localPosition.z);

            //if(temp > startpos + length) {startpos -= length;}
            //else if(temp < startpos - length) { startpos += length; }
        }
    }
}
