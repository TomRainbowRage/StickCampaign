using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using BepInEx;
using BetterNewLevelEditor;
using HarmonyLib;
using InControl;
using LevelEditor;
using Poly2Tri;
using RuntimeGizmos;
using StickCampaign;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StickCampaign
{
    public class EditorSafe : MonoBehaviour
    {
        public bool inEditor = true;

        List<Rigidbody> rbs = new List<Rigidbody>();
        List<Collider> AddedColliders = new List<Collider>();
        List<SpriteRenderer> AddedspriteRenderers = new List<SpriteRenderer>();

        public void Start_Add()
        {
            inEditor = true;
            // DO ONCE INSTATIATED IN EDITOR

            foreach(Rigidbody rb in this.gameObject.GetComponentsInChildren<Rigidbody>(true))
            {
                rbs.Add(rb);
                rb.isKinematic = true;
            }

            Collider existingCollider = null;

            foreach(Collider col in this.gameObject.GetComponentsInChildren<Collider>(true))
            {
                if(!col.isTrigger)
                {
                    existingCollider = col;
                }
            }

            if(true)//existingCollider == null)
            {
                // added box collider
                Debug.Log("Added Collider");

                if(this.gameObject.GetComponent<MeshFilter>())
                {
                    if(this.gameObject.GetComponent<Rigidbody>()) { AddedColliders.Add(this.gameObject.AddComponent<BoxCollider>()); }
                    else { AddedColliders.Add(this.gameObject.AddComponent<MeshCollider>()); }
                    // Need to add a visualisation to Wind and Particles
                }
                else if(this.gameObject.GetComponent<SpriteRenderer>())
                {
                    if(this.gameObject.GetComponent<Rigidbody>()) { AddedColliders.Add(this.gameObject.AddComponent<BoxCollider>()); }
                    else
                    {
                        //PolygonCollider2D polyCollider = this.gameObject.AddComponent<PolygonCollider2D>();
                        //ResourceManager.SetPointsPolygonCollider(this.gameObject.GetComponent<SpriteRenderer>().sprite.name, polyCollider);

                        BoxCollider boxCollider = this.gameObject.AddComponent<BoxCollider>();
                        boxCollider.size = new Vector3(boxCollider.size.x / 2, boxCollider.size.y / 2, boxCollider.size.z / 2);
                        AddedColliders.Add(boxCollider);

                        CircleCollider2D sphereCollider = this.gameObject.AddComponent<CircleCollider2D>();
                    }
                }
                else if(this.gameObject.GetComponent<WindZone>() || this.gameObject.GetComponent<ParticleSystem>())
                {
                    Texture2D Icon = null;
                    if(this.gameObject.GetComponent<WindZone>())
                    { Icon = IMG2Sprite.GetTexture("Icons", "Wind"); }
                    else if(this.gameObject.GetComponent<ParticleSystem>())
                    { Icon = IMG2Sprite.GetTexture("Icons", "Particles"); }

                    //this.gameObject.AddComponent<SpriteRenderer>().sprite = Sprite.Create(IMG2Sprite.GetTexture(Color.red, 500, 500), new Rect(0, 0, 500, 500), new Vector2(0, 0), 100f);
                    GameObject SpriteRendChild = new GameObject("spriteRend");
                    SpriteRendChild.transform.SetParent(this.gameObject.transform);
                    SpriteRendChild.transform.localPosition = Vector3.zero;
                    SpriteRendChild.transform.rotation = Quaternion.Euler(0, 90, 90);
                    SpriteRendChild.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);

                    SpriteRenderer spriteRenderer = SpriteRendChild.AddComponent<SpriteRenderer>();
                    spriteRenderer.sprite = Sprite.Create(Icon, new Rect(0, 0, 500, 500), new Vector2(0, 0), 100f);
                    spriteRenderer.size = new Vector2(25, 25);

                    AddedspriteRenderers.Add(spriteRenderer);

                    AddedColliders.Add(SpriteRendChild.AddComponent<BoxCollider>());
                }
                else
                {
                    foreach(MeshFilter meshFilter in this.gameObject.GetComponentsInChildren<MeshFilter>(true))
                    {
                        if(meshFilter.gameObject.GetComponent<Rigidbody>()) { AddedColliders.Add(meshFilter.gameObject.AddComponent<BoxCollider>()); }
                        else { AddedColliders.Add(meshFilter.gameObject.AddComponent<MeshCollider>()); }
                    }

                    foreach(SpriteRenderer spriteRenderer in this.gameObject.GetComponentsInChildren<SpriteRenderer>(true))
                    {
                        if(spriteRenderer.gameObject.GetComponent<Rigidbody>()) { AddedColliders.Add(spriteRenderer.gameObject.AddComponent<BoxCollider>()); }
                        else
                        {
                            //PolygonCollider2D polyCollider = this.gameObject.AddComponent<PolygonCollider2D>();
                            //ResourceManager.SetPointsPolygonCollider(spriteRenderer.sprite.name, polyCollider);

                            BoxCollider boxCollider = spriteRenderer.gameObject.AddComponent<BoxCollider>();
                            boxCollider.size = new Vector3(boxCollider.size.x / 2, boxCollider.size.y / 2, boxCollider.size.z / 2);
                            AddedColliders.Add(boxCollider);

                            CircleCollider2D sphereCollider = this.gameObject.AddComponent<CircleCollider2D>();
                        }
                    }

                    // WHEN SELECTED THEN SELECT THE ROOT GAMEOBJECT
                    // USE TransformGizmo.selectObjectsInObject
                }

                
            }

            this.gameObject.SetActive(true);

        }

        public void EnableEditorMode()
        {
            inEditor = true;
            foreach(Rigidbody rb in rbs)
            {
                rb.isKinematic = true;
            }

            foreach(Collider collider in AddedColliders)
            {
                collider.enabled = true;
            }

            foreach(SpriteRenderer spR in AddedspriteRenderers)
            {
                spR.enabled = true;
            }
        }

        public void EnablePlayMode()
        {
            inEditor = false;
            foreach(Rigidbody rb in rbs)
            {
                rb.isKinematic = false;
            }

            foreach(Collider collider in AddedColliders)
            {
                collider.enabled = false;
            }

            foreach(SpriteRenderer spR in AddedspriteRenderers)
            {
                spR.enabled = false;
            }
        }
    }
}