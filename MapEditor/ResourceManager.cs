using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using BepInEx;
using HarmonyLib;
using LevelEditor;
using StickCampaign;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using Microsoft.SqlServer.Server;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using UnityEngine.Events;
//using Newtonsoft.Json;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Data;

namespace BetterNewLevelEditor
{
    public class ResourceManager : MonoBehaviour
    {
        //public static IDictionary<string, GameObject> gameObjectsInDONTDESTORY = new Dictionary<string, GameObject>();

        public static Dictionary<string, GameObject> Objs_Woods = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Desert = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Factory = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Castle = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Winter = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Laser = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Western = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Lava = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Xmas = new Dictionary<string, GameObject>();
        public static Dictionary<string, GameObject> Objs_Halloween = new Dictionary<string, GameObject>();


        //public static Dictionary<string, >

        
        //public static Dictionary<string, PointsObject> PolygonBoundsDict = new Dictionary<string, PointsObject>();


        //public static Dictionary<GameObject, Texture2D> GMThumbnail = new Dictionary<GameObject, Texture2D>();

        public static float timeWait = 0.5f;
        public static float progress = 0;

        private static int amountDone = 0;
        private const int amountLevels = 56;

        public static void DestoryStoredObjs()
        {
            if(GameObject.Find("StoreGMS"))
            {
                foreach(Transform t in GameObject.Find("StoreGMS").GetComponentsInChildren<Transform>(true))
                {
                    Destroy(t.gameObject);
                }

                Destroy(GameObject.Find("StoreGMS"));

                progress = 0;
                amountDone = 0;
            }
        }

        public static void GetALLWantedAssets(UnityAction runWhenDone)
        {
            if(!GameObject.Find("StoreGMS") && LevelManager.DestoryStoreObjs)
            {
                Objs_Woods.Clear();
                Objs_Desert.Clear();
                Objs_Factory.Clear();
                Objs_Castle.Clear();
                Objs_Winter.Clear();
                Objs_Laser.Clear();
                Objs_Western.Clear();
                Objs_Lava.Clear();
                Objs_Xmas.Clear();
                Objs_Halloween.Clear();

                LevelManager.resourceManager.StartCoroutine(ResourceManager.GrabAllAssets(runWhenDone));
            }
            else if(GameObject.Find("StoreGMS") && LevelManager.DestoryStoreObjs)
            {
                Objs_Woods.Clear();
                Objs_Desert.Clear();
                Objs_Factory.Clear();
                Objs_Castle.Clear();
                Objs_Winter.Clear();
                Objs_Laser.Clear();
                Objs_Western.Clear();
                Objs_Lava.Clear();
                Objs_Xmas.Clear();
                Objs_Halloween.Clear();

                DestoryStoredObjs();

                LevelManager.resourceManager.StartCoroutine(ResourceManager.GrabAllAssets(runWhenDone));
            }
            else if(!GameObject.Find("StoreGMS") && !LevelManager.DestoryStoreObjs)
            {
                Objs_Woods.Clear();
                Objs_Desert.Clear();
                Objs_Factory.Clear();
                Objs_Castle.Clear();
                Objs_Winter.Clear();
                Objs_Laser.Clear();
                Objs_Western.Clear();
                Objs_Lava.Clear();
                Objs_Xmas.Clear();
                Objs_Halloween.Clear();

                LevelManager.resourceManager.StartCoroutine(ResourceManager.GrabAllAssets(runWhenDone));
            }
            else if(GameObject.Find("StoreGMS") && !LevelManager.DestoryStoreObjs)
            {
                // Just Send Through
                runWhenDone.Invoke();
            }
            
            /*
            Objs_Woods.Clear();
            Objs_Desert.Clear();
            Objs_Factory.Clear();
            Objs_Castle.Clear();
            Objs_Winter.Clear();
            Objs_Laser.Clear();
            Objs_Western.Clear();
            Objs_Lava.Clear();
            Objs_Xmas.Clear();
            Objs_Halloween.Clear();

            if(GameObject.Find("StoreGMS"))
            {
                foreach(Transform t in GameObject.Find("StoreGMS").GetComponentsInChildren<Transform>(true))
                {
                    Destroy(t.gameObject);
                }

                Destroy(GameObject.Find("StoreGMS"));

                progress = 0;
                amountDone = 0;
            }
            */


            

            //SceneManager.LoadScene("Woods1");

            

            

            //SceneManager.LoadScene("")
        }

        public static IEnumerator GrabAllAssets(UnityAction runWhenDone)
        {
            GameObject StoreGMOBJS = null;
            if(GameObject.Find("StoreGMS")) { StoreGMOBJS = GameObject.Find("StoreGMS"); }
            else if(!GameObject.Find("StoreGMS")) { StoreGMOBJS = new GameObject("StoreGMS"); DontDestroyOnLoad(StoreGMOBJS); }
            
            

            LoadSceneThenGetAllObjects("Woods1", Objs_Woods, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Bush (8)", "Bush 1"),
                new KeyValuePair<string, string>("Bush (12)", "Bush 2"),
                new KeyValuePair<string, string>("Tree2", "Tree 1"),
                new KeyValuePair<string, string>("Mushroom2", "Big Mushroom"),
                new KeyValuePair<string, string>("Mushroom1", "Small Mushroom"),
                new KeyValuePair<string, string>("Fog_Particles", "Fog ForeGround"),
                new KeyValuePair<string, string>("Fog_Particles (1)", "Fog BackGround"),
                new KeyValuePair<string, string>("Dirt2", "Dirt"),
                new KeyValuePair<string, string>("Stone3", "Stone 1"),
                new KeyValuePair<string, string>("Stone4", "Stone 2"),
                new KeyValuePair<string, string>("Lantern1", "Lantern"),
                new KeyValuePair<string, string>("Stone1", "Magic Stone"),

                new KeyValuePair<string, string>("Cube (10)", "Platform"),
                new KeyValuePair<string, string>("Cube (18)", "Platform Top")
            });

            //Debug.Log("Waited 4 secs?");
            yield return new WaitForSeconds(timeWait);

            

            LoadSceneThenGetAllObjects("Woods3", Objs_Woods, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Tree1", "Small Tree")
            });

            //Debug.Log("Waited 4 secs?");
            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Desert2", Objs_Desert, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Crate2 (19)", "Crate Small"),
                new KeyValuePair<string, string>("Sand4", "Large Sand"),
                new KeyValuePair<string, string>("Sand1", "Small Sand"),
                new KeyValuePair<string, string>("Sand2", "Medium Sand"),
                new KeyValuePair<string, string>("Wind", "Wind"),
                new KeyValuePair<string, string>("SandParticleBig", "Sand Particles Big"),
                new KeyValuePair<string, string>("SandParticleSmall (1)", "Sand Particles Small"),
                new KeyValuePair<string, string>("Platform_Big1", "Desert Platform"),
                new KeyValuePair<string, string>("Line", "Desert Line Pattern"),
                new KeyValuePair<string, string>("Pattern1", "Desert Pattern")
            });

            //Debug.Log("Waited 4 secs?");
            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Desert6", Objs_Desert, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("CrateLong (1)", "Long Crate"),
                new KeyValuePair<string, string>("Crate2", "Big Crate")
            });

            //Debug.Log("Waited 4 secs?");
            yield return new WaitForSeconds(timeWait);

            

            LoadSceneThenGetAllObjects("factory1", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Cube (2)", "Slow Spinner")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory2", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Cube (2)", "Fast Spinner")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory3", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Cube (2)", "SeeSaw")
            });



            LoadSceneThenGetAllObjects("factory7", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Bomb", "Bomb"),
                new KeyValuePair<string, string>("Spike", "Spike")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory8", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Spawner", "Pusher Spawner")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory9", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Stone", "Flying Stone")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory10", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Stone", "Flying Platform")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory11", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Stone", "Flying Spike Platform"),

                new KeyValuePair<string, string>("Stone (1)", "Platform"),
                new KeyValuePair<string, string>("Stone (6)", "Platform Top")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory11", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Stone (1)", "Platform")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory14", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("LaserBig", "White Laser")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory13", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("TreadMillLong", "Conveyer Long")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("factory12", Objs_Factory, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("TreadMill", "Conveyer")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle1", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Magic Stone (1)", "Magic Stone (COL)"),
                new KeyValuePair<string, string>("Stone1 (1)", "Stone 1"),
                new KeyValuePair<string, string>("Castle_Tree1 (1)", "Tree"),
                new KeyValuePair<string, string>("Castle_Small_Tree (1)", "Small Shrub"),
                new KeyValuePair<string, string>("Castle_Bush1 (1)", "Bush"),
                new KeyValuePair<string, string>("Castle_Brick2 (1)", "Bricks 2"),
                new KeyValuePair<string, string>("Castle_Grass3 (1)", "Grass 3"),
                new KeyValuePair<string, string>("Castle_Grass2 (1)", "Grass 2"),
                new KeyValuePair<string, string>("Castle_Grass1 (1)", "Grass 1"),
                new KeyValuePair<string, string>("Castle_Grass4 (1)", "Grass 4"),
                new KeyValuePair<string, string>("Stump1 (1)", "Stump 1"),
                new KeyValuePair<string, string>("LeafParticleBig", "Leaf Particles Big")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle2", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Castle_Brick1 (1)", "Bricks 1"),
                new KeyValuePair<string, string>("Stone2 (1)", "Stone 2"),
                new KeyValuePair<string, string>("Stone4 (2)", "Stone 4")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle4", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Stone3 (1)", "Stone 3"),
                new KeyValuePair<string, string>("Stone4 (1)", "Pillar_Stone"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle5", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Castle_Platform3 (18)", "Platform 3"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle7", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Castle_Spike 1 (1)", "Spike 1"),
                new KeyValuePair<string, string>("Castle_Bricks3 (1)", "Bricks 3"),
                
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle9", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("RotatingWheel1", "Wheel 1"),
                new KeyValuePair<string, string>("HangChain", "Spike Ball Chain"),
                new KeyValuePair<string, string>("Stone4", "Stone 4 1"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle10", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Castle_Chain1", "Chain 1"), // (DESTORUCTABLE !! ) RB AND CONFIG JOINT THAT STATES WHAT IS CONNECTING
                new KeyValuePair<string, string>("Castle_Chain2", "Chain 2")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Castle14", Objs_Castle, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("ScaryBall", "Big Spike Ball")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Ice1", Objs_Winter, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("IceWorld_Snow1", "Snow 1"),
                new KeyValuePair<string, string>("IceWorld_Snow2", "Snow 2"),
                new KeyValuePair<string, string>("IceWorld_Snow3", "Snow 3"),
                new KeyValuePair<string, string>("IceWorld_Snow4", "Snow 4"),
                new KeyValuePair<string, string>("SnowParticle", "Snow Particles"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Ice16", Objs_Winter, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Iceworld_Tree1", "Tree 1"),
                new KeyValuePair<string, string>("Iceworld_Tree2", "Tree 2"),
                new KeyValuePair<string, string>("Iceworld_Tree4", "Tree 4"),
                new KeyValuePair<string, string>("IceWorld_Ice4", "Ice 4"),

                //new KeyValuePair<string, string>("Cube (1)", "Platform"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas2", Objs_Winter, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Xmas_Ground (1)", "Platform"),
            });


            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Ice14", Objs_Winter, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("IceWorld_Ice5", "Ice 5"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Laser1", Objs_Laser, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("LaserBig", "Laser Big"),
                new KeyValuePair<string, string>("LW_Ground1 copy (4)", "Rubble 1"),
                new KeyValuePair<string, string>("LW_Ground3 copy (1)", "Rubble 3"),
                new KeyValuePair<string, string>("LW_Ground4 copy (1)", "Rubble 4"),

                new KeyValuePair<string, string>("Cube (10)", "Platform"),
                new KeyValuePair<string, string>("Cube (16)", "Platform Top"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Laser8", Objs_Laser, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("LaserBlink (1)", "Laser Blink"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Western 1", Objs_Western, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Western_House1", "House 1"),
                new KeyValuePair<string, string>("Western_House2", "House 2"),
                new KeyValuePair<string, string>("Explosive_Barrel", "Exploding Barrel"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Western 2", Objs_Western, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Western_Windmill2", "WindMill")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Western 3", Objs_Western, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Western_House3", "House 3"),
                new KeyValuePair<string, string>("Spike", "Spike"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Western 5", Objs_Western, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Western_Grass1 (1)", "Grass 1"),
                new KeyValuePair<string, string>("Western_Grass2 (2)", "Grass 2"),
                new KeyValuePair<string, string>("Western_Grass4 (1)", "Grass 4"),
                new KeyValuePair<string, string>("Western_Stone1 (1)", "Stone 1"),
                new KeyValuePair<string, string>("Western_Stone2 (1)", "Stone 2"),

                new KeyValuePair<string, string>("Cube (4)", "Platform Top"),
                new KeyValuePair<string, string>("Cube (5)", "Platform"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Western 6", Objs_Western, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("SnakeBarrel (1)", "Snake Barrel"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Western 7", Objs_Western, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Western_WoodPole1", "Wood Pole 1"),
                new KeyValuePair<string, string>("Western_Barrel4", "Barrel Prop"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Western 11", Objs_Western, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("CrateWestern (1)", "Crate"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Lava2", Objs_Lava, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Lava_Grass1", "Grass 1"),
                new KeyValuePair<string, string>("Lava_Grass5", "Grass 5"),
                new KeyValuePair<string, string>("Lava_Grass6 (1)", "Grass 6"),
                new KeyValuePair<string, string>("Lava_Stone2", "Stone 2"),
                new KeyValuePair<string, string>("Lava_Stone6", "Stone 6"),
                new KeyValuePair<string, string>("Bush (10)", "Bush"),
                new KeyValuePair<string, string>("Lava", "Lava"),
                new KeyValuePair<string, string>("PArticles", "Lava Particles"),
                new KeyValuePair<string, string>("Lava_Pillar", "Lava Pillar")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Lava6", Objs_Lava, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Lava_Grass6 (1)", "Grass 6"),
                new KeyValuePair<string, string>("Lava_Stone1", "Stone 1"),
                new KeyValuePair<string, string>("Lava_Stone4", "Stone 4"),
                new KeyValuePair<string, string>("Lava_Stone5", "Stone 5"),
                new KeyValuePair<string, string>("Lava_PillarHead1", "Pillar Head"),
                new KeyValuePair<string, string>("LavaFlow", "Lava Stream"),
                new KeyValuePair<string, string>("Lava_Pillar", "Large Pillar"),
                new KeyValuePair<string, string>("Lava_Pillar4", "Pillar Part"),
                new KeyValuePair<string, string>("Lava_Pillar4 (1)", "Pillar Part BackGround"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Lava4", Objs_Lava, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Lava_Pillar (4)", "Falling Pillar")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Lava7", Objs_Lava, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Lava_Bush2 (2)", "Bush 2"),
                new KeyValuePair<string, string>("Castle_Chain1", "Chain 1"),
                new KeyValuePair<string, string>("Castle_Chain2 (1)", "Chain 2"),
                new KeyValuePair<string, string>("WeaponPlatform", "Weapon Platform"),

                new KeyValuePair<string, string>("Cube (5)", "Platform"),
                new KeyValuePair<string, string>("Lava Platform2 (5)", "Platform Top"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Lava11", Objs_Lava, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("LavaRockPhysics", "Lava Rock Physics"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas1", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("IceWorld_Snow3 (11)", "Snow 3"),
                new KeyValuePair<string, string>("Xmas_Tree2", "Tree 2"),
                new KeyValuePair<string, string>("Xmas_Polka", "Candy Cane"),
                new KeyValuePair<string, string>("Xmas_Snowman3", "Snowman 3"),
                new KeyValuePair<string, string>("Xmas_Snowman5", "Snowman 5")
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas2", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Xmas_FallPlatform (3)", "Fall Platform"),
                new KeyValuePair<string, string>("Xmas_Snowman2", "Snowman 2"),

                new KeyValuePair<string, string>("Xmas_Ground (1)", "Platform"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas5", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Xmas_FallPlatform (18)", "Side Fall Platform"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas6", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("RotatingWheel1 (1)", "Wheel"),
                new KeyValuePair<string, string>("HangChain (2)", "Spike Ball Chain"),
                new KeyValuePair<string, string>("Castle_Chain2 (1)", "Chain2"),
                new KeyValuePair<string, string>("Castle_Chain1", "Chain1"),
                new KeyValuePair<string, string>("Sphere", "Spike Ball"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas7", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Xmas_Snowman1", "Snowman 1"),
                new KeyValuePair<string, string>("Castle_Chain2", "Chain 2"),
                new KeyValuePair<string, string>("Castle_Chain1", "Chain 1"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas8", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Xmas_Tree1", "Tree 1"),
                new KeyValuePair<string, string>("Xmas_Tree3", "Tree 3"),
                new KeyValuePair<string, string>("Crate2 (25)", "Crate"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas9", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Xmas_TEST_FallPlatform (14)", "Long Fall Platform"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Xmas14", Objs_Xmas, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Xmas_Stone1", "Stone 1"),
                new KeyValuePair<string, string>("Xmas_Spike1 (4)", "Spike 1"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Halloween2", Objs_Halloween, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Halloween_Grass1 (3)", "Grass 1"),
                new KeyValuePair<string, string>("Halloween_Grass3 (5)", "Grass 3"),
                new KeyValuePair<string, string>("Halloween Bush (3)", "Bush"),
                new KeyValuePair<string, string>("TreeSmall (1)", "Tree Small"),
                new KeyValuePair<string, string>("Couldron Overgroup (1)", "Cauldron"),
                new KeyValuePair<string, string>("GhostPlatform Left", "Ghost Platform 1"),
                new KeyValuePair<string, string>("GhostPlatform Right", "Ghost Platform 2"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("HalloweenBoss1", Objs_Halloween, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Thorn2", "Thorn"),
                new KeyValuePair<string, string>("Fence (3)", "Fence 1"),
                new KeyValuePair<string, string>("Fence2 (2)", "Fence 2"),
                new KeyValuePair<string, string>("Halloween_Grass2", "Grass 2"),
                new KeyValuePair<string, string>("Halloween Bush 1", "Bush 1"),
                new KeyValuePair<string, string>("TreeGrumpy", "Grumpy Tree"),
                new KeyValuePair<string, string>("CandlestickSmall (1)", "Candlestick 1"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Halloween3", Objs_Halloween, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("TreeWavey", "Tree Wavy"),
                new KeyValuePair<string, string>("TreeRound ", "Tree Round"),
                new KeyValuePair<string, string>("CandlestickSmall", "Candlestick 2"),
                new KeyValuePair<string, string>("Candlestick", "Candlestick 3"),

                new KeyValuePair<string, string>("Lava Platform3 (5)", "Platform Top"),
                new KeyValuePair<string, string>("Cube (3)", "Platform"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("Halloween9", Objs_Halloween, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Gravestone (1)", "Gravestone"),
                new KeyValuePair<string, string>("Coffin With Candles", "Alter"),
                new KeyValuePair<string, string>("Gun63", "Spicle Spear"),
            });

            yield return new WaitForSeconds(timeWait);

            LoadSceneThenGetAllObjects("HalloweenBoss4", Objs_Halloween, StoreGMOBJS, new List<KeyValuePair<string, string>>() {
                new KeyValuePair<string, string>("Particle System (5)", "Dance Tile")
            });

            yield return new WaitForSeconds(timeWait);

            // ReOrganise List

            
            Objs_Woods = sortMacroDictionary(Objs_Woods);
            Objs_Desert = sortMacroDictionary(Objs_Desert);
            Objs_Factory = sortMacroDictionary(Objs_Factory);
            Objs_Castle = sortMacroDictionary(Objs_Castle);
            Objs_Winter = sortMacroDictionary(Objs_Winter);
            Objs_Laser = sortMacroDictionary(Objs_Laser);
            Objs_Western = sortMacroDictionary(Objs_Western);
            Objs_Lava = sortMacroDictionary(Objs_Lava);
            Objs_Xmas = sortMacroDictionary(Objs_Xmas);
            Objs_Halloween = sortMacroDictionary(Objs_Halloween);

            runWhenDone.Invoke();

            //MakeAndTakeAllScreenShots();
            //LevelManager.resourceManager.StartCoroutine(MakeAndTakeAllScreenShots());


            yield break;
        }

        public static void TakeThumbnailScreenshots()
        {
            LevelManager.resourceManager.StartCoroutine(MakeAndTakeAllScreenShots());
        }

        public static IEnumerator MakeAndTakeAllScreenShots()
        {
            //FindObjectOfType<Controller>().allowMouse = false;
            //PrivateRevert.SetPrivateVarible(typeof(Controller), "allowMouse", false, FindObjectOfType<Controller>());

            yield return new WaitForSeconds(2);

            ChatManager.isTyping = true;

            foreach(Camera cam in FindObjectsOfType<Camera>())
            {
                if(cam.gameObject.name != "ScreenshotCamera")
                {
                    cam.enabled = false;
                }
                else
                {
                    cam.enabled = true;
                }
            }

            GameObject ScreenShotCam = GameObject.Find("ScreenshotCamera");
            ScreenShotCam.transform.position = new Vector3(-10, 0, 100);

            /*

            GameObject planeBackground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            planeBackground.name = "planeBackground";
            planeBackground.transform.position = new Vector3(10, 0, 100);
            planeBackground.transform.rotation = Quaternion.Euler(0, 0, 90);
            planeBackground.transform.localScale = new Vector3(2, 1, 3.56f);

            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.0755f, 0, 0.0377f, 1);

            */

            //planeBackground.GetComponent<MeshRenderer>().material = mat;

            //ScreenCapture.CaptureScreenshotAsTexture();

            GameObject ObjectDontDestroy = GameObject.Find("StoreGMS");

            

            

            for(int i = 0; i < ObjectDontDestroy.transform.childCount; i++)
            {
                Debug.Log("TakeScreenShot " + i + "/" + ObjectDontDestroy.transform.childCount);

                Transform t = ObjectDontDestroy.transform.GetChild(i);
                t.gameObject.SetActive(true);
                t.position = new Vector3(t.position.x, 0, 100);

                yield return new WaitForSeconds(0.2f);

                Application.CaptureScreenshot(Path.Combine(Application.streamingAssetsPath, t.gameObject.name + " " + getThemeFromGMOBJ(t.gameObject) + ".png"));

                //yield return new WaitForEndOfFrame();
                yield return new WaitForSeconds(0.2f);

                t.position = new Vector3(t.position.x, 0, 0);
                t.gameObject.SetActive(false);
            }

            yield return new WaitForEndOfFrame();

            //Destroy(planeBackground);

            foreach(Camera cam in FindObjectsOfType<Camera>())
            {
                if(cam.gameObject.name != "ScreenshotCamera")
                {
                    cam.enabled = true;
                }
                else
                {
                    cam.enabled = false;
                }
            }

            //PrivateRevert.SetPrivateVarible(typeof(Controller), "allowMouse", true, FindObjectOfType<Controller>());
            ChatManager.isTyping = false;
            

            
        }

        public static Dictionary<string, GameObject> getDictFromName(string catogry)
        {
            if(catogry == "Castle")
            {
                return Objs_Castle;
            }
            else if(catogry == "Desert")
            {
                return Objs_Desert;
            }
            else if(catogry == "Factory")
            {
                return Objs_Factory;
            }
            else if(catogry == "Halloween")
            {
                return Objs_Halloween;
            }
            else if(catogry == "Laser")
            {
                return Objs_Laser;
            }
            else if(catogry == "Lava")
            {
                return Objs_Lava;
            }
            else if(catogry == "Western")
            {
                return Objs_Western;
            }
            else if(catogry == "Winter")
            {
                return Objs_Winter;
            }
            else if(catogry == "Woods")
            {
                return Objs_Woods;
            }
            else if(catogry == "Xmas")
            {
                return Objs_Xmas;
            }
            else
            {
                return null;
            }
        }

        public static string getThemeFromGMOBJ(GameObject goOBJ)
        {
            if(Objs_Castle.ContainsValue(goOBJ))
            {
                return "Castle";
            }
            else if(Objs_Desert.ContainsValue(goOBJ))
            {
                return "Desert";
            }
            else if(Objs_Factory.ContainsValue(goOBJ))
            {
                return "Factory";
            }
            else if(Objs_Halloween.ContainsValue(goOBJ))
            {
                return "Halloween";
            }
            else if(Objs_Laser.ContainsValue(goOBJ))
            {
                return "Laser";
            }
            else if(Objs_Lava.ContainsValue(goOBJ))
            {
                return "Lava";
            }
            else if(Objs_Western.ContainsValue(goOBJ))
            {
                return "Western";
            }
            else if(Objs_Winter.ContainsValue(goOBJ))
            {
                return "Winter";
            }
            else if(Objs_Woods.ContainsValue(goOBJ))
            {
                return "Woods";
            }
            else if(Objs_Xmas.ContainsValue(goOBJ))
            {
                return "Xmas";
            }
            else
            {
                return "NULL";
            }
        }

        

        public static void LoadSceneThenGetAllObjects(string sceneName, Dictionary<string, GameObject> addToDict, GameObject rootNODESTORY, List<KeyValuePair<string, string>> nameToOBJ)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
            Debug.Log("Called Load Scene");

            amountDone += 1;
            progress = (int)Math.Round((double)(100 * amountDone) / amountLevels);

            LevelManager.resourceManager.StartCoroutine(AddGMOBJSFromScene(sceneName, addToDict, rootNODESTORY, nameToOBJ));
        }


        public static IEnumerator AddGMOBJSFromScene(string sceneName, Dictionary<string, GameObject> addToDict, GameObject rootNODESTORY, List<KeyValuePair<string, string>> nameToOBJ)
        {
            /*
            List<int> sceneIndexes = new List<int>();

            for(int i = 0; i < SceneManager.sceneCount; i++)
            {
                sceneIndexes.Add(SceneManager.GetSceneAt(i).buildIndex);
            }
            */

            while (!SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                yield return null;
            }

            Debug.Log("Loaded Scene");

            List<GameObject> gameObjectsScene = AllGMObjsFromScene(sceneName);

            List<string> names = new List<string>();
            foreach(KeyValuePair<string, string> nameOBJ in nameToOBJ)
            {
                names.Add(nameOBJ.Key); // proper name, rename name
            }


            foreach(GameObject gmOBJ in gameObjectsScene)
            {
                if(names.Contains(gmOBJ.name))
                {
                    string wantedName = nameToOBJ[names.IndexOf(gmOBJ.name)].Value;

                    
                    //if(!addToDict.ContainsValue(gmOBJ))
                    if(!addToDict.ContainsKey(wantedName))
                    {
                        gmOBJ.name = wantedName;
                        //Debug.Log("Set Name");
                        gmOBJ.transform.SetParent(null);
                        //Debug.Log("SETPARENT NULL");
                        DontDestroyOnLoad(gmOBJ);
                        //Debug.Log("DONT DESTORY");
                        gmOBJ.transform.SetParent(rootNODESTORY.transform);

                        gmOBJ.SetActive(false);

                        
                        //Debug.Log("SetParent");

                        //Debug.Log("Name = " + gmOBJ.name);

                        addToDict.Add(gmOBJ.name, gmOBJ);

                        InstanceMetadata metadata = gmOBJ.AddComponent<InstanceMetadata>();
                        metadata.DictName = getThemeFromGMOBJ(gmOBJ);
                        metadata.ItemName = wantedName;

                        //Debug.Log("Add Object ");
                        Debug.Log("Added Object : " + gmOBJ.name);
                    }
                    else
                    {
                        Debug.LogWarning("Found Same Key : " + wantedName + " in " + sceneName);
                    }
                    
                }
            }

            yield return new WaitForEndOfFrame();

            SceneManager.UnloadSceneAsync(sceneName);

            //yield return new WaitForSeconds(4);
        }

        public static List<GameObject> AllGMObjsFromScene(string sceneName)
        {
            List<GameObject> returnsObjs = new List<GameObject>();

            GameObject[] gmObjs = SceneManager.GetSceneByName(sceneName).GetRootGameObjects();
            foreach(GameObject obj in gmObjs)
            {
                foreach(Transform t in obj.GetComponentsInChildren<Transform>(true))
                {
                    returnsObjs.Add(t.gameObject);
                }
            }

            return returnsObjs;
        }

        /*
        public static List<List<List<List<float>>>> objects = new List<List<List<List<float>>>>();
        public static List<string> spriteNames = new List<string>();

        
        public static void SetPointsPolygonCollider(string SpriteNameARG, PolygonCollider2D collider)
        {
            if(PolygonBoundsDict.Count == 0)
            {
                
                IFormatter formatter = new BinaryFormatter();
                Stream stream = new FileStream(Path.Combine(Application.streamingAssetsPath, "savedPoints.bin"), FileMode.Open, FileAccess.Read, FileShare.None);
                objects = (List<List<List<List<float>>>>)formatter.Deserialize(stream);
                stream.Close();

                formatter = new BinaryFormatter();
                Stream stream2 = new FileStream(Path.Combine(Application.streamingAssetsPath, "spriteNames.bin"), FileMode.Open, FileAccess.Read, FileShare.None);
                spriteNames = (List<string>)formatter.Deserialize(stream2);
                stream.Close();

                Debug.Log("Length = " + objects.Count);

                int i = 0;
                foreach(string SpriteName in spriteNames)
                {
                    PointsObject pointsObject = new PointsObject() {name = SpriteName, paths = new List<PathPoints>()};


                    int pathI = 0;
                    foreach(List<List<float>> Path in objects[i])
                    {
                        pointsObject.paths.Add(new PathPoints());
                        //Vector2 vector2 = new Vector2(Path[0], Path[1]);
                        foreach(List<float> Point in Path)
                        {
                            Vector2 vector2 = new Vector2(Point[0], Point[1]);

                            pointsObject.paths[pathI].points.Add(vector2);

                        }

                        pathI++;
                    }


                    PolygonBoundsDict.Add(SpriteName, pointsObject);

                    i++;
                }

                Debug.Log("Dict Length = " +PolygonBoundsDict.Count);
                Debug.Log("Random Point " + PolygonBoundsDict["Barrel1"].paths[0].points[0]);


            }



            
            collider.enabled = false;

            int iGET = 0;
            foreach(PathPoints pathPoints in PolygonBoundsDict[SpriteNameARG].paths)
            {

                collider.SetPath(iGET, pathPoints.points.ToArray());

                iGET++;
            }

            collider.enabled = true;
            
        }

        */

        /*

        // WORKS BUT GOOFY AS

        public static Sprite FixSpriteForReadPixels(Sprite original)
        {
            Texture2D textureReadable = IMG2Sprite.GetTexture("Original_Assets", original.name, Color.white, false, true);
            Debug.Log("tex read = " + textureReadable.name);

            Sprite returnValue = Sprite.Create(textureReadable, new Rect(0, 0, textureReadable.width, textureReadable.height), new Vector2(0.5f,0.5f), 100);
            returnValue.name = original.name;

            return returnValue;
            
        }

        */

        private static Dictionary<string, GameObject> sortMacroDictionary(Dictionary<string, GameObject> source)
        {
            return source.Keys.OrderBy(k => k).ToDictionary(k => k, k => source[k]);    
        }

        public static string ReplaceWithDashes(string name)
        {
            string returnValue = "";

            foreach(char c in name)
            {
                if(c == ' ')
                {
                    returnValue += '-';
                }
                else
                {
                    returnValue += c;
                }
            }

            return returnValue;
        }
    }

    public class IMG2Sprite : MonoBehaviour
    {
        // This script loads a PNG or JPEG image from disk and returns it as a Sprite
        // Drop it on any GameObject/Camera in your scene (singleton implementation)
        //
        // Usage from any other script:
        // MySprite = IMG2Sprite.instance.LoadNewSprite(FilePath, [PixelsPerUnit (optional)])
    
        private static IMG2Sprite _instance;
    
        public static IMG2Sprite instance
        {
            get    
            {
                //If _instance hasn't been set yet, we grab it from the scene!
                //This will only happen the first time this reference is used.
    
                if(_instance == null)
                    _instance = GameObject.FindObjectOfType<IMG2Sprite>();
                return _instance;
            }
        }

        //public IDictionary<string, Texture2D> tintedCache = new Directory<string, Texture2D>();
        public static IDictionary<KeyValuePair<string, Color>, Texture2D> tintedCache = new Dictionary<KeyValuePair<string, Color>, Texture2D>()
        {

        };

        public static IDictionary<string, Texture2D> texCache = new Dictionary<string, Texture2D>()
        {

        };

        public static IDictionary<string, Color> HexColorCache = new Dictionary<string, Color>()
        {

        };

        public static IDictionary<Color, Texture2D> ColorCache = new Dictionary<Color, Texture2D>()
        {

        };



        public static Texture2D GetTexture(string folder, string name, Color tint = default(Color), bool replaceDashes = true, bool debug = false)
        {
            string imageName = "";
            if(replaceDashes) { imageName = ReplaceWithDashes(name); }
            else { imageName = name; }

            //Debug.Log(Path.Combine(Application.streamingAssetsPath, @"UI_Images\" + imageName + ".png"));
            //Debug.Log("Exists? " + File.Exists(Path.Combine(Application.streamingAssetsPath, @"UI_Images\" + imageName + ".png")));

            


            if(tint == default)
            {
                // NO TINT
                if(texCache.ContainsKey(imageName))
                {
                    return texCache[imageName];
                }
                else
                {
                    string FilePath = Path.Combine(Application.streamingAssetsPath, folder + @"\" + imageName + ".png");

                    Debug.LogWarning("Load Tex From " + FilePath);

                    Texture2D Tex2D;
                    byte[] FileData;
            
                    if (File.Exists(FilePath))
                    {
                        Debug.LogWarning("Exists " + FilePath);

                        FileData = File.ReadAllBytes(FilePath);
                        Tex2D = new Texture2D(2, 2);           // Create new "empty" texture
                        if (Tex2D.LoadImage(FileData))           // Load the imagedata into the texture (size is set automatically)
                        {
                            texCache.Add(imageName, Tex2D);
                            return Tex2D;                       // If data = readable -> return texture
                        }                    
                    }  
                    return null;                     // Return null if load failed
                }
            }
            else
            {
                // TINT
                if(tintedCache.ContainsKey(new KeyValuePair<string, Color>(imageName, tint)))
                {
                    return tintedCache[new KeyValuePair<string, Color>(imageName, tint)];
                }
                else
                {
                    string FilePath = Path.Combine(Application.streamingAssetsPath, folder + @"\" + imageName + ".png");

                    //Debug.LogWarning("Load Tex From " + FilePath);

                    Texture2D Tex2D;
                    byte[] FileData;
            
                    if (File.Exists(FilePath))
                    {
                        //Debug.LogWarning("Exists");

                        FileData = File.ReadAllBytes(FilePath);
                        Tex2D = new Texture2D(2, 2);           // Create new "empty" texture
                        if (Tex2D.LoadImage(FileData))           // Load the imagedata into the texture (size is set automatically)
                        {
                            //texCache.Add(imageName, Tex2D);
                            for(int i = 0; i < Tex2D.width; i++)
                            {
                                for(int j = 0; j < Tex2D.height; j++)
                                {
                                    Color tintedColor = Tex2D.GetPixel(i, j) * tint;
                                    
                                    Tex2D.SetPixel(i, j, tintedColor);
                                        
                                }
                                
                            }

                            Tex2D.Apply();

                            tintedCache.Add(new KeyValuePair<string, Color>(imageName, tint), Tex2D);
                            return Tex2D;                       // If data = readable -> return texture
                        }                    
                    }  
                    return null;                     // Return null if load failed
                }
            }
        }

        public static Texture2D GetTexture(Color color, int sizeX = 2, int sizeY = 2)
        {
            if(ColorCache.ContainsKey(color))
            {
                return ColorCache[color];
            }
            else
            {
                Texture2D Tex2D = new Texture2D(sizeX, sizeY);
                for(int i = 0; i < Tex2D.width; i++)
                {
                    for(int j = 0; j < Tex2D.height; j++)
                    {
                        Tex2D.SetPixel(i, j, color);
                            
                    }
                    
                }

                Tex2D.Apply();

                ColorCache.Add(color, Tex2D);
                return Tex2D;
            }
        }
        /*

        public static Texture2D LoadTexture(string folder, string name)
        {
    
            // Load a PNG or JPG file from disk to a Texture2D
            // Returns null if load fails

            string imageName = ReplaceWithDashes(name);

            //Debug.Log(Path.Combine(Application.streamingAssetsPath, @"UI_Images\" + imageName + ".png"));
            //Debug.Log("Exists? " + File.Exists(Path.Combine(Application.streamingAssetsPath, @"UI_Images\" + imageName + ".png")));

            string FilePath = Path.Combine(Application.streamingAssetsPath, folder + @"\" + imageName + ".png");
    
            Texture2D Tex2D;
            byte[] FileData;
    
            if (File.Exists(FilePath))
            {
                FileData = File.ReadAllBytes(FilePath);
                Tex2D = new Texture2D(2, 2);           // Create new "empty" texture
                if (Tex2D.LoadImage(FileData))           // Load the imagedata into the texture (size is set automatically)
                    return Tex2D;                 // If data = readable -> return texture
            }  
            return null;                     // Return null if load failed
        }
        */

        public static Color Hex(string hex)
        {
            if(HexColorCache.ContainsKey(hex))
            {
                return HexColorCache[hex];
            }
            else
            {
                


                int RGBint = Convert.ToInt32(hex, 16);
                byte Red = (byte)((RGBint >> 16) & 255);
                byte Green = (byte)((RGBint >> 8) & 255);
                byte Blue = (byte)(RGBint & 255);
                //UnityEngine.Color.FromRgb(Red, Green, Blue);
                //Debug.Log("COLOR { " + Red + " " + Green + " " + Blue + " }");

                Color color = new Color(Red / 255.0F, Green / 255.0F, Blue / 255.0F);

                Debug.Log("HEX " + hex + "  R:" + color.r + " G:" + color.g + " B:" + color.b + " A:" + color.a);

                HexColorCache.Add(hex, color);
                return color;
            }
            
        }

        public static string ReplaceWithDashes(string name)
        {
            string returnValue = "";

            foreach(char c in name)
            {
                if(c == ' ')
                {
                    returnValue += '-';
                }
                else
                {
                    returnValue += c;
                }
            }

            return returnValue;
        }
    }

    [System.Serializable]
    public class PointsObject
    {
        public string name;
        public List<PathPoints> paths = new List<PathPoints>();
    }

    [System.Serializable]
    public class PathPoints
    {
        public List<Vector2> points = new List<Vector2>();
    }


    public class ObjectTitle
    {
        public string name;
        public List<ObjectCategory> objectCategories;

        public GameObject instantationObject;
    }
    public class ObjectCategory
    {
        public string name;
        public bool expanded;
        public List<ObjectItem> objectItems; 

        public GameObject instantationObject;
    }
    public class ObjectItem
    {
        public string name;
        public Texture2D tex;
        public bool Selected;

        public GameObject instantationObject;
        public GameObject IntantPrefab;
    }
    
    public class PropertyDrawer
    {
        public string varibleName;
        public PropertyValue propertyType;
        public object Value;
        public object StartValue; // ADD

        public bool enabled = false;

        public enum PropertyValue
        {
            Refrence,
            Vector3,
            Bool,
            Text,
            Float,
            Enum
        }
    }

    public class StrVector3
    {
        public StrVector3(string x, string y, string z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public string x;
        public string y;
        public string z;
    }

    public class TypeValue
    {
        //static IDictionary<Type, string> TypeCache = new Dictionary<Type, string>() {};
        public TypeValue(Type type, UnityEngine.Object value)
        {
            this.type = type;
            this.value = value;
            /*
            if(TypeCache.ContainsKey(type))
            {
                this.typeString = TypeCache[type];
            }
            else
            {
                
                string typeSt = type.FullName;

                TypeCache.Add(type, typeSt);
                return Tex2D;

            }
            */
            //Debug.Log(type.FullName);
        }

        public Type type;
        //public string typeString;
        public UnityEngine.Object value;
    }
}