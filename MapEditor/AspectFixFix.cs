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
    public class AspectFixFix : MonoBehaviour
    {
        // Token: 0x06000A05 RID: 2565 RVA: 0x000074A6 File Offset: 0x000056A6
        private void Start()
        {
            this.cam = base.GetComponent<Camera>();
        }

        // Token: 0x06000A06 RID: 2566 RVA: 0x000074B4 File Offset: 0x000056B4
        public void SetMapSize(float aMapSize)
        {
            this.mapSize = aMapSize;
        }

        // Token: 0x06000A07 RID: 2567 RVA: 0x00042CDC File Offset: 0x00040EDC
        public void UpdateSize()
        {
            float num = 1f;
            if (MapSizeHandler.Instance)
            {
                if (WorkshopStateHandler.IsPlayTestingMode || this.scale)
                {
                    num = MapSizeHandler.Instance.mapSize / 10f;
                }
            }
            else
            {
                this.mapSizeVelocity += (this.mapSize - this.currentMapSize) * this.spring;
                this.mapSizeVelocity *= this.drag;
                this.currentMapSize += this.mapSizeVelocity;
                num = this.currentMapSize / 10f;
            }
            float num2 = Mathf.Max((float)Screen.width / (float)Screen.height, 1.78f);
            this.cam.orthographicSize = num2 * 10f / this.cam.aspect * num;
        }

        // Token: 0x06000A08 RID: 2568 RVA: 0x000074BD File Offset: 0x000056BD
        private void FixedUpdate()
        {
            this.UpdateSize();
        }

        // Token: 0x040008EC RID: 2284
        private Camera cam;

        // Token: 0x040008ED RID: 2285
        public float mapSize = 10f;

        // Token: 0x040008EE RID: 2286
        private float currentMapSize = 20f;

        // Token: 0x040008EF RID: 2287
        private float mapSizeVelocity;

        // Token: 0x040008F0 RID: 2288
        private float drag = 0.5f;

        // Token: 0x040008F1 RID: 2289
        private float spring = 0.4f;

        // Token: 0x040008F2 RID: 2290
        public bool scale;
    }
}
