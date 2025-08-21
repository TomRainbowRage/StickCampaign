using BepInEx;
using BetterNewLevelEditor;
using UnityEngine;

namespace StickCampaign
{
    public class MainCampaign : MonoBehaviour
    {


        #region StaticSetup
        internal static MainCampaign Instance { get; private set; }

        internal static void Setup()
        {
            GameObject gameObject = new GameObject("Main Object 2");
            UnityEngine.Object.DontDestroyOnLoad(gameObject);
            //gameObject.hideFlags = (HideFlags)61;
            MainCampaign.Instance = gameObject.AddComponent<MainCampaign>();
        }
        #endregion

        

        public void Start()
        {
            //gameObject.AddComponent<BetterMapEditor>();
            gameObject.AddComponent<BetterNewLevelEditor.LevelManager>();
            
        }

        public void Update()
        {

        }
    }
}
