using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;
using System.IO;
using System.Text.RegularExpressions;
using BetterNewLevelEditor;

//[ExecuteAlways]
public class UIGUI : MonoBehaviour
{
    public Font RobotoFont = null;
    public Font LiberationFont = null;
    public bool drawGUI = true;
    public bool drawLoadingSceen = true;
    public Transform canvas;

    public List<PropertyDrawer> CurrentPropertyDrawer = new List<PropertyDrawer>();

    public void Start()
    {
        /*
        foreach(TMP_FontAsset fontAsset in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
        {
            
            if(fontAsset.name.Contains("Roboto"))
            {
                RobotoFont = fontAsset.sourceFontFile//fontAsset.fontCreationSettings.fontSourcePath;
            }
            if(fontAsset.name.Contains("Liberation"))
            {
                LiberationFont = fontAsset.sourceFontFile;
            }
            
        }
        */
        /*
        foreach(Font fontAsset in Resources.FindObjectsOfTypeAll<Font>())
        {
            RobotoFont = fontAsset;
            LiberationFont = fontAsset;
        }
        */
        //RobotoFont = new Font(Path.Combine(Application.streamingAssetsPath, @"roboto_font.ttf"));
        //LiberationFont = new Font(Path.Combine(Application.streamingAssetsPath, @"liberation_font.ttf"));

        DrawQueues.Clear();
        //objectTitles.Clear();
        //propertyDrawers.Clear();


        foreach(ObjectTitle objectTitle in objectTitles)
        {
            DrawQueues.Add(new DrawQueue() {type = 0, name = objectTitle.name});

            foreach(ObjectCategory objectCategory in objectTitle.objectCategories)
            {
                DrawQueue catog = new DrawQueue() {type = 1, name = objectCategory.name, enabled = false, objectsAttached = new List<DrawQueue>() };
                DrawQueues.Add(catog);

                foreach(ObjectItem objectItem in objectCategory.objectItems)
                {
                    DrawQueue objectAdd = new DrawQueue() {type = 2, name = objectItem.name, image = objectItem.tex, enabled = false, catogryName = catog.name};
                    catog.objectsAttached.Add(objectAdd);

                    DrawQueues.Add(objectAdd);
                    //catog.objectsAttached.Add(objectItem.name);
                    //catog.catogryName = 
                }
            }
        }

        foreach(PropertyDrawer propDrawer in propertyDrawers)
        {
            if(propDrawer.propertyType == PropertyDrawer.PropertyValue.Float)
            {
                Debug.Log("Changed Prop");
                propDrawer.Value = "0.00";
            }
            else if(propDrawer.propertyType == PropertyDrawer.PropertyValue.Vector3)
            {
                propDrawer.Value = new StrVector3("0.00", "0.00", "0.00");
            }
        }

        
    }

    public void OnSwitch()
    {
        drawGUI = !drawGUI;
        canvas.gameObject.SetActive(!drawGUI);
    }

    public string MapName = "";

    bool transformSel = true;
    bool rotateSel = false;
    bool scaleSel = false;

    float Lastyoffset = 2000;
    float LastPyOffset = 2000;

    public Vector2 RScroll = Vector2.zero;
    public Vector2 PScroll = Vector2.zero;

    void OnGUI()
    {
        if(drawLoadingSceen)
        {
            GUI.DrawTexture(new Rect(0, 0, 1920, 1080), IMG2Sprite.GetTexture(Color.clear));//IMG2Sprite.Hex("262626")));
            DrawProgressBar(0, 0, 250, 20, ResourceManager.progress, 0, IMG2Sprite.Hex("383838"), IMG2Sprite.Hex("666666"));
            DrawText(0, (1080 / 2) + 150, 500, 500, "Please Wait For LevelEditor to Load", 40, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);

        }

        if(!drawGUI)
        {
            return;
        }

        GUI.skin.settings.selectionColor = IMG2Sprite.Hex("9DB5D5");

        // ---------------- NAVBAR ----------------

        DrawBox("Rectangle 2", 152, 1062);

        DrawButtonTex("WhiteRectButton", -321.5001f, 1062.5f, IMG2Sprite.Hex("373537"), IMG2Sprite.Hex("4B4B4B"), IMG2Sprite.Hex("878787"), delegate { LevelEditorLogic.OnButtonPressed("Play"); } );
        DrawText(-321.5001f, 1062.5f, 55, 35, "Play", 25, Color.white, FontStyle.Normal);

        DrawButtonTex("WhiteRectButton", 135.5f, 1062.5f, IMG2Sprite.Hex("373537"), IMG2Sprite.Hex("4B4B4B"), IMG2Sprite.Hex("878787"), delegate { LevelEditorLogic.OnButtonPressed("Quit"); } );
        DrawText(135.5f, 1062.5f, 55, 35, "Quit", 25, Color.white, FontStyle.Normal);

        DrawButtonTex("WhiteRectButton", -47.50004f, 1062.5f, IMG2Sprite.Hex("373537"), IMG2Sprite.Hex("4B4B4B"), IMG2Sprite.Hex("878787"), delegate { LevelEditorLogic.OnButtonPressed("Save"); } );
        DrawText(-47.50004f, 1062.5f, 75, 35, "Save", 25, Color.white, FontStyle.Normal);

        DrawButtonTex("WhiteRectButton", 32.49998f, 1062.5f, IMG2Sprite.Hex("373537"), IMG2Sprite.Hex("4B4B4B"), IMG2Sprite.Hex("878787"), delegate { LevelEditorLogic.OnButtonPressed("Load"); } );
        DrawText(32.49998f, 1062.5f, 75, 35, "Load", 25, Color.white, FontStyle.Normal);

        DrawBox(IMG2Sprite.Hex("373537"), -182.0001f, 1062.5f, 170, 29);
        MapName = DrawInputField(MapName, "Map Name ...", -182.0001f, 1062.5f, 170, 29, FontStyle.Normal, Color.white, 25);

        if(transformSel) DrawBox("WhiteSquareButton", 563.4999f, 1062.5f, IMG2Sprite.Hex("373537")); // transform
        if(rotateSel) DrawBox("WhiteSquareButton", 607.4999f, 1062.5f, IMG2Sprite.Hex("373537")); // rotate
        if(scaleSel) DrawBox("WhiteSquareButton", 651.4999f, 1062.5f, IMG2Sprite.Hex("373537")); // scale

        DrawButtonTex("Transform Gizmo", 563.4999f, 1062.5f, Color.white, Color.white, Color.white, delegate { Debug.Log("Transform Selected"); transformSel = true; rotateSel = false; scaleSel = false; LevelEditorLogic.OnButtonPressed("Transform"); });
        DrawButtonTex("Rotate Gizmo", 607.4999f, 1062.5f, Color.white, Color.white, Color.white, delegate { Debug.Log("Rotate Selected"); transformSel = false; rotateSel = true; scaleSel = false; LevelEditorLogic.OnButtonPressed("Rotate"); });
        DrawButtonTex("Size Gizmo", 651.4999f, 1062.5f, Color.white, Color.white, Color.white, delegate { Debug.Log("Size Selected"); transformSel = false; rotateSel = false; scaleSel = true; LevelEditorLogic.OnButtonPressed("Scale"); });

        // ---------------- Resource Browser ----------------

        DrawBox("Rectangle 1", -762.0001f, 540);
        DrawBox("Rectangle 1 copy", -774f, 494.5f, Color.black);
        DrawBox("Resources Browser", -761.0001f, 1042);

        
        GUIStyle scrollBarStyle = new GUIStyle(GUI.skin.verticalScrollbar);
        scrollBarStyle.fixedWidth = 22.9909f;
        scrollBarStyle.normal.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7");
        scrollBarStyle.active.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7");
        scrollBarStyle.focused.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7");
        scrollBarStyle.hover.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7");

        GUIStyle scrollBarHandle = new GUIStyle(GUI.skin.verticalScrollbarThumb);
        scrollBarHandle.fixedWidth = 22.9909f;
        scrollBarHandle.normal.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7 copy");
        scrollBarHandle.active.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7 copy");
        scrollBarHandle.focused.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7 copy");
        scrollBarHandle.hover.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 7 copy");

        
        GUI.skin.verticalScrollbarDownButton = GUIStyle.none;
        GUI.skin.verticalScrollbarUpButton = GUIStyle.none;
        GUI.skin.verticalScrollbarThumb = scrollBarHandle;

        //scrollBarStyle.

        
        //Debug.Log("LastYOff " + Lastyoffset);

        
        RScroll = GUI.BeginScrollView(ConvertCoords(-774 + (22.9909f / 2), 494.0001f, 372 + 22.9909f, 987.9999f), RScroll, new Rect(0, 0, 372, Lastyoffset), false, true, GUIStyle.none, scrollBarStyle);

        //GUI.Button(new Rect(0, 0, 371.99f, 30.0598f), "Top-left");
        //GUI.Button(new Rect(120, 0, 100, 20), "Top-right");
        //GUI.Button(new Rect(0, 600, 100, 20), "Bottom-left");
        //GUI.Button(new Rect(120, 600, 100, 20), "Bottom-right");
        //GUI.DrawTexture(new Rect(0, 0, 372, Lastyoffset), IMG2Sprite.GetTexture(Color.black));
        
        float yOffset = 0;

        foreach(DrawQueue draw in DrawQueues)
        {
            switch (draw.type)
            {
                case 0:
                
                Texture2D texture2D = IMG2Sprite.GetTexture(IMG2Sprite.Hex("262526"));
                GUI.DrawTexture(new Rect(0, yOffset, 371.99f, 30.0598f), texture2D);

                DrawText(-0.0014893f, yOffset + 5, 371.99f, 21.00f, draw.name, 20, IMG2Sprite.Hex("A1A1A1"), FontStyle.Italic, TextAnchor.MiddleCenter, false, false);

                yOffset += 30.0598f;

                break;

                case 1:

                texture2D = IMG2Sprite.GetTexture("UI_Images", "Rectangle 8");
                GUI.DrawTexture(new Rect(0, yOffset, 372, 25), texture2D);

                DrawText(((texture2D.width / 2) - (339.1722f / 2)) + 10.0861f, yOffset + (texture2D.height / 2) - (25 / 2), 339.1722f, 25f, draw.name, 23, Color.white, FontStyle.Normal, TextAnchor.MiddleLeft, true, false);
                //GUI.Button(new Rect(10.0861f, yOffset + (texture2D.height / 2) - (17 / 2), 339.1722f, 17f), "TEST");

                Texture2D texture2D_2 = null;
                if(draw.enabled) { texture2D_2 = IMG2Sprite.GetTexture("UI_Images", "Triangle 4 ROT"); } else { texture2D_2 = IMG2Sprite.GetTexture("UI_Images", "Triangle 4"); }

                GUI.DrawTexture(new Rect((texture2D.width / 2) - 173.5f - (texture2D_2.width / 2), yOffset + (texture2D.height / 2) - (texture2D_2.height / 2), texture2D_2.width, texture2D_2.height), texture2D_2);

                
                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                if(GUI.Button(new Rect((texture2D.width / 2) - 173.5f - (20 / 2), yOffset + (texture2D.height / 2) - (20 / 2), 20, 20), "", GUIStyle.none))
                {
                    Debug.Log("catogry pressed");
                    draw.enabled = !draw.enabled;

                    

                    foreach(DrawQueue objectsAttach in draw.objectsAttached)
                    {
                        /*
                        foreach(DrawQueue drawQueueFind in DrawQueues)
                        {
                            if(drawQueueFind.name == objectsAttach)
                            {
                                drawQueueFind.enabled = draw.enabled;
                            }
                        }
                        */
                        objectsAttach.enabled = draw.enabled;
                    }

                    
                }
                

                yOffset += 25;
                
                break;

                case 2:

                if(draw.enabled == true)
                {
                    texture2D = IMG2Sprite.GetTexture(IMG2Sprite.Hex("262526"));
                    texture2D_2 = IMG2Sprite.GetTexture(IMG2Sprite.Hex("7B7A7B"));
                    //GUI.DrawTexture(new Rect(0, yOffset, 372, 44), texture2D);
                    buttonStyle = new GUIStyle(GUI.skin.button);
                    buttonStyle.normal.background = texture2D;
                    buttonStyle.hover.background = texture2D_2;
                    buttonStyle.active.background = texture2D;

                    if (GUI.Button(new Rect(0, yOffset, 372, 44), "", buttonStyle))
                    {
                        //Debug.Log("Object pressed " + draw.name);
                        Action RunButtonMethod = delegate()
                        {
                            LevelEditorLogic.OnButtonPressed("Object", new object[] {draw.name, draw.catogryName});
                        };

                        RunButtonMethod();
                    }



                    texture2D_2 = IMG2Sprite.GetTexture("UI_Images", "Ellipse 3");
                    GUI.DrawTexture(new Rect(((372 / 2) - (texture2D_2.width / 2)) - 172.5f, yOffset + (44 / 2) - 5, texture2D_2.width, texture2D_2.height), texture2D_2);

                    Texture2D texture2D_3 = IMG2Sprite.GetTexture(Color.white);
                    if(draw.image != null) { texture2D_3 = draw.image; }
                    GUI.DrawTexture(new Rect(((372 / 2) - (32 / 2)) - 137.0f, yOffset + (44 / 2) - (32 / 2), 32, 32), texture2D_3);

                    DrawText(((372 / 2) - (294.9112f / 2)) + 34.4556f, yOffset - 0.5f, 294.9112f, 44, draw.name, 27, Color.white, FontStyle.Normal, TextAnchor.MiddleLeft, true, false);

                    yOffset += 44;
                }
                
                break;



            }
        }

        Lastyoffset = yOffset;
        

        // End the scroll view that we began above.
        GUI.EndScrollView();


        // ---------------- Property Browser ----------------
        if(!showPropertyWindow)
        {
            return;
        }

        DrawBox("Rectangle 1", 693.6938f, 212.424f, 533.7137f, 424.9931f);
        DrawBox(Color.black, 693.6938f, 174.7936f, 533.7137f, 351.4035f);

        DrawText(693.6938f, 387.5f, 412.4194f, 75.0417f, "Properties", 48, Color.white, FontStyle.Normal, TextAnchor.MiddleCenter);
        //DrawBox("Rectangle 1 copy", -774f, 494.5f);
        //DrawBox("Resources Browser", -761.0001f, 1042);



        PScroll = GUI.BeginScrollView(ConvertCoords(693.6938f, 174.7936f, 533.7137f, 351.4035f), PScroll, new Rect(0, 0, 372, LastPyOffset), false, true, GUIStyle.none, scrollBarStyle);
        
        float PyOffset = 0;
        
        foreach(PropertyDrawer propDraw in propertyDrawers)
        {

            GUI.DrawTexture(new Rect(0, PyOffset, 681.6059f, 44.548f), IMG2Sprite.GetTexture("UI_Images", "Rectangle 8"));
            //DrawText(607.3359f, )
            //GUI.DrawTexture(new Rect(0, PyOffset, (681.6059f / 2), 44.548f), IMG2Sprite.GetTexture(Color.blue));
            DrawText(-98.8104f - 22.9909f, PyOffset, (681.6059f / 2), 44.548f, propDraw.varibleName, 23, Color.white, FontStyle.Normal, TextAnchor.MiddleRight, true, false); 

            float PropXOffset = (681.6059f / 2) + 47f;
            PropXOffset -= 98.8104f + 22.9909f;
            
            

            switch(propDraw.propertyType)
            {
                case PropertyDrawer.PropertyValue.Refrence:

                GUI.DrawTexture(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (22.452f / 2)), 220.288f, 22.452f), IMG2Sprite.GetTexture("UI_Images", "Rectangle 8", IMG2Sprite.Hex("898989")));
                GUI.DrawTexture(new Rect(PropXOffset + ((220.288f / 2) - (9 / 2) - 92.50184f), PyOffset + ((44.548f / 2) - (9 / 2)) - 1, 9, 9), IMG2Sprite.GetTexture("UI_Images", "Ellipse 3"));
                //DrawText()

                string textShow = "";
                TypeValue typeVal = (TypeValue)propDraw.Value;

                if(typeVal.value == null) { textShow = "None (" + typeVal.type.Name + ")"; }
                if(typeVal.value != null) { textShow = typeVal.value.name + " (" + typeVal.type.Name + ")"; }
                //Debug.Log(textShow);

                DrawText(PropXOffset + ((220.288f / 2) - (187.747f / 2)) + 16.2716f, PyOffset + ((44.548f / 2) - (22.452f / 2)), 187.747f, 22.452f, textShow, 17, Color.white, FontStyle.Normal, TextAnchor.MiddleLeft, false, false);
                //GUI.DrawTexture(new Rect(PropXOffset + ((220.288f / 2) - (187.747f / 2)) + 16.2716f, PyOffset + ((44.548f / 2) - (22.452f / 2)), 187.747f, 22.452f), IMG2Sprite.GetTexture(Color.green));


                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);

                buttonStyle.normal.background = IMG2Sprite.GetTexture(new Color(0, 0, 0, 0));
                buttonStyle.focused.background = IMG2Sprite.GetTexture(new Color(0, 0, 0, 0));
                buttonStyle.hover.background = IMG2Sprite.GetTexture(new Color(0, 0, 0, 0));
                buttonStyle.active.background = IMG2Sprite.GetTexture(new Color(0, 0, 0, 0));

                if(GUI.Button(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (22.452f / 2)), 220.288f, 22.452f), "", buttonStyle))
                {
                    Debug.Log("Object Ref Asign");
                }


                

                break;
                case PropertyDrawer.PropertyValue.Vector3:

                GUIStyle textBoxStyle = new GUIStyle(GUI.skin.textField);
                textBoxStyle.normal.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                textBoxStyle.focused.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                textBoxStyle.hover.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                textBoxStyle.active.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                
                textBoxStyle.normal.textColor = Color.white;
                textBoxStyle.focused.textColor = Color.white;
                textBoxStyle.hover.textColor = Color.white;
                textBoxStyle.active.textColor = Color.white;

                textBoxStyle.alignment = TextAnchor.MiddleLeft;
                textBoxStyle.font = LiberationFont;
                textBoxStyle.fontSize = 22;
                textBoxStyle.fontStyle = FontStyle.Normal;
                textBoxStyle.padding = new RectOffset(10, 0, 0, 0);

                if(propDraw.Value == null)
                {
                    propDraw.Value = new StrVector3("", "", "");
                }

                //Vector3 valueVector = (Vector3)propDraw.Value;

                string xString = GUI.TextField(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (30.7715f / 2)), 63.46f, 30.7715f), ((StrVector3)propDraw.Value).x, textBoxStyle);
                if(xString != ((StrVector3)propDraw.Value).x)
                {
                    // CHANGED

                    xString = Regex.Replace(xString, "[^0-9.]", "");
                    
                    Debug.Log("Changed X");
                    propDraw.Value = new StrVector3(xString, ((StrVector3)propDraw.Value).y, ((StrVector3)propDraw.Value).z);

                }

                string yString = GUI.TextField(new Rect(PropXOffset + ((63.46f + 3) * 1), PyOffset + ((44.548f / 2) - (30.7715f / 2)), 63.46f, 30.7715f), ((StrVector3)propDraw.Value).y, textBoxStyle);
                if(yString != ((StrVector3)propDraw.Value).y)
                {
                    // CHANGED

                    yString = Regex.Replace(yString, "[^0-9.]", "");

                    Debug.Log("Changed Y");
                    propDraw.Value = new StrVector3(((StrVector3)propDraw.Value).x, yString, ((StrVector3)propDraw.Value).z);

                }

                string zString = GUI.TextField(new Rect(PropXOffset + ((63.46f + 3) * 2), PyOffset + ((44.548f / 2) - (30.7715f / 2)), 63.46f, 30.7715f), ((StrVector3)propDraw.Value).z, textBoxStyle);
                if(zString != ((StrVector3)propDraw.Value).z)
                {
                    // CHANGED

                    zString = Regex.Replace(zString, "[^0-9.]", "");

                    Debug.Log("Changed Z");
                    propDraw.Value = new StrVector3(((StrVector3)propDraw.Value).x, ((StrVector3)propDraw.Value).y, zString);

                }

                //propDraw.Value = valueVector;

                break;
                case PropertyDrawer.PropertyValue.Bool:
                
                
                buttonStyle = new GUIStyle(GUI.skin.button);
                buttonStyle.normal.background = IMG2Sprite.GetTexture("UI_Images", "WhiteSquareButton", IMG2Sprite.Hex("464646"));
                buttonStyle.hover.background = IMG2Sprite.GetTexture("UI_Images", "WhiteSquareButton", IMG2Sprite.Hex("464646"));
                buttonStyle.active.background = IMG2Sprite.GetTexture("UI_Images", "WhiteSquareButton", IMG2Sprite.Hex("464646"));
                
                if(GUI.Button(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (35 / 2)), 35, 35), "", buttonStyle))
                {
                    propDraw.Value = !(bool)propDraw.Value;
                    Debug.Log("Changed to " + !(bool)propDraw.Value);
                }

                if(!(bool)propDraw.Value)
                {
                    GUI.DrawTexture(new Rect(PropXOffset + ((35 / 2) - (25.0693f / 2)) + 1, PyOffset + ((44.548f / 2) - (35 / 2)) + ((35 / 2) - (25.0693f / 2)) + 0.5f, 25.0693f, 25.0693f), IMG2Sprite.GetTexture("UI_Images", "WhiteSquareButton", IMG2Sprite.Hex("787878")));
                }

                // MAKE BUTTON

                

                //GUI.DrawTexture(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (35 / 2)), 35, 35), IMG2Sprite.GetTexture("UI_Images", "WhiteSquareButton", IMG2Sprite.Hex("464646")));
                //GUI.DrawTexture(new Rect(PropXOffset + ((35 / 2) - (25.0693f / 2)) + 1, PyOffset + ((44.548f / 2) - (35 / 2)) + ((35 / 2) - (25.0693f / 2)) + 0.5f, 25.0693f, 25.0693f), IMG2Sprite.GetTexture("UI_Images", "WhiteSquareButton", IMG2Sprite.Hex("787878")));

                break;
                case PropertyDrawer.PropertyValue.Text:

                if(propDraw.Value == null) { propDraw.Value = ""; }

                textBoxStyle = new GUIStyle(GUI.skin.textField);
                textBoxStyle.normal.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 8", IMG2Sprite.Hex("898989"));
                textBoxStyle.focused.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 8", IMG2Sprite.Hex("898989"));
                textBoxStyle.hover.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 8", IMG2Sprite.Hex("898989"));
                textBoxStyle.active.background = IMG2Sprite.GetTexture("UI_Images", "Rectangle 8", IMG2Sprite.Hex("898989"));
                
                textBoxStyle.normal.textColor = Color.white;
                textBoxStyle.focused.textColor = Color.white;
                textBoxStyle.hover.textColor = Color.white;
                textBoxStyle.active.textColor = Color.white;

                textBoxStyle.alignment = TextAnchor.MiddleLeft;
                textBoxStyle.font = RobotoFont;
                textBoxStyle.fontSize = 17;
                textBoxStyle.fontStyle = FontStyle.Normal;
                textBoxStyle.padding = new RectOffset(10, 0, 0, 0);

                

                string textFieldText = GUI.TextField(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (30 / 2)) + 0.59f, 220.288f, 30f), (string)propDraw.Value, textBoxStyle);
                if(textFieldText != (string)propDraw.Value)
                {
                    Debug.Log("textFeildText Changed");

                    propDraw.Value = textFieldText;
                }

                if(String.IsNullOrEmpty((string)propDraw.Value))
                {
                    if(propDraw.StartValue != null)
                    {
                        DrawText(PropXOffset + 10, PyOffset + ((44.548f / 2) - (30 / 2)) + 0.59f, 220.288f, 30f, (string)propDraw.StartValue, 17, IMG2Sprite.Hex("7E7E7E"), FontStyle.Italic, TextAnchor.MiddleLeft, false, false);
                    }
                    
                }

                //GUI.DrawTexture(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (30 / 2)) + 0.59f, 220.288f, 30f), IMG2Sprite.GetTexture("UI_Images", "Rectangle 8", IMG2Sprite.Hex("898989")));

                break;
                case PropertyDrawer.PropertyValue.Float:

                textBoxStyle = new GUIStyle(GUI.skin.textField);
                textBoxStyle.normal.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                textBoxStyle.focused.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                textBoxStyle.hover.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                textBoxStyle.active.background = IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F"));
                
                textBoxStyle.normal.textColor = Color.white;
                textBoxStyle.focused.textColor = Color.white;
                textBoxStyle.hover.textColor = Color.white;
                textBoxStyle.active.textColor = Color.white;

                textBoxStyle.alignment = TextAnchor.MiddleLeft;
                textBoxStyle.font = LiberationFont;
                textBoxStyle.fontSize = 22;
                textBoxStyle.fontStyle = FontStyle.Normal;
                textBoxStyle.padding = new RectOffset(10, 0, 0, 0);

                string floatValueString = GUI.TextField(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (30.7715f / 2)), 63.46f, 30.7715f), (string)propDraw.Value, textBoxStyle);
                if(floatValueString != (string)propDraw.Value)
                {
                    // CHANGED FLOAT
                    Debug.Log("Changed Float");

                    floatValueString = Regex.Replace(floatValueString, "[^0-9.]", "");

                    propDraw.Value = floatValueString;


                }

                //GUI.DrawTexture(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (30.7715f / 2)), 63.46f, 30.7715f), IMG2Sprite.GetTexture("UI_Images", "WhiteRectButton", IMG2Sprite.Hex("3F3F3F")));

                break;
                /*
                case PropertyDrawer.PropertyValue.Enum:

                //GUIStyle dropDownStyle = GUIStyle(GUI.skin.)

                GUI.DrawTexture(new Rect(PropXOffset, PyOffset + ((44.548f / 2) - (30 / 2)), 220.288f, 30), IMG2Sprite.GetTexture("UI_Images", "Rectangle 8", IMG2Sprite.Hex("898989")));

                break;
                */
            }

            PyOffset += 44.548f;
        }

        LastPyOffset = PyOffset;


        GUI.EndScrollView();
        
    }

    void DrawProgressBar(float x, float y, float width, float height, float progress, float padding, Color BackingColor, Color FillColor)
    {
        // width = 20 // progress = 50  // out WILL BE 10
        float widthProgress = progress * (width / 100);
        GUI.DrawTexture(new Rect((x + (1920 / 2)) - (width / 2), y + (1080 / 2) + (height / 2), width, height), IMG2Sprite.GetTexture(BackingColor));
        GUI.DrawTexture(new Rect((x + (1920 / 2)) - (width / 2), y + (1080 / 2) + (height / 2), widthProgress, height), IMG2Sprite.GetTexture(FillColor));
    }

    void DrawButtonTex(string TextName, float x, float y, Color normalColor, Color highlightColor, Color selectedColor, UnityEngine.Events.UnityAction call = default(UnityEngine.Events.UnityAction))
    {
        y = -y;

        x += 960;
        y += 540;

        Texture2D texture2D = IMG2Sprite.GetTexture("UI_Images", TextName, normalColor);
        Texture2D highlightTexture2D = IMG2Sprite.GetTexture("UI_Images", TextName, highlightColor);
        Texture2D selectedTexture2D = IMG2Sprite.GetTexture("UI_Images", TextName, selectedColor);

        x -= texture2D.width / 2;
        y -= texture2D.height / 2;

        y += 540; // ADD CUS OF EDITOR UI OFFSET

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.normal.background = texture2D;
        buttonStyle.hover.background = highlightTexture2D;
        buttonStyle.active.background = selectedTexture2D;

        
        
        if(GUI.Button(new Rect(x, y, texture2D.width, texture2D.height), "", buttonStyle))
        {
            if(call != default)
            {
                call.Invoke();
            }
            
        }
    }

    void DrawText(float x, float y, float width, float height, string text, int size, Color color, FontStyle fontStyle = FontStyle.Normal, TextAnchor alignment = TextAnchor.MiddleCenter, bool useRoboto = true, bool TransModif = true)
    {
        if(TransModif)
        {
            y = -y;

            x += 960;
            y += 540;
        }
        
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.alignment = alignment;
        if(useRoboto) { labelStyle.font = RobotoFont; } else { labelStyle.font = LiberationFont; }
        labelStyle.fontSize = size;
        labelStyle.fontStyle = fontStyle;

        labelStyle.normal.textColor = color;
        labelStyle.active.textColor = color;
        labelStyle.focused.textColor = color;
        labelStyle.hover.textColor = color;

        if(TransModif)
        {
            x -= width / 2;
            y -= height / 2;

            y += 540;
        }

        GUI.Label(new Rect(x, y, width, height), text, labelStyle);
    }

    string DrawInputField(string text, string placeHolder, float x, float y, float width, float height, FontStyle style, Color color, int fontSize)
    {
        y = -y;

        x += 960;
        y += 540;

        x -= width / 2;
        y -= height / 2;

        y += 540;

        if(String.IsNullOrEmpty(text))
        {
            DrawText(x, y, width, height, placeHolder, fontSize, IMG2Sprite.Hex("7B7A7B"), FontStyle.Italic, TextAnchor.MiddleCenter, true, false);
        }

        GUIStyle InputStyle = new GUIStyle(GUI.skin.textField);
        InputStyle.normal.background = IMG2Sprite.GetTexture(new Color(1, 1, 1, 0));
        InputStyle.active.background = IMG2Sprite.GetTexture(new Color(1, 1, 1, 0));
        InputStyle.hover.background = IMG2Sprite.GetTexture(new Color(1, 1, 1, 0));
        InputStyle.focused.background = IMG2Sprite.GetTexture(new Color(1, 1, 1, 0));

        InputStyle.alignment = TextAnchor.MiddleLeft;
        InputStyle.font = RobotoFont;
        InputStyle.fontSize = fontSize;
        InputStyle.fontStyle = style;
        InputStyle.padding = new RectOffset(10, 0, 0, 0);

        InputStyle.normal.textColor = color;
        InputStyle.active.textColor = color;
        InputStyle.hover.textColor = color;
        InputStyle.focused.textColor = color;

        

        return GUI.TextField(new Rect(x, y, width, height), text, InputStyle);
    }

    void DrawBox(string TextName, float x, float y, Color color = default(Color))
    {
        y = -y;

        x += 960;
        y += 540;

        

        Texture2D texture2D = IMG2Sprite.GetTexture("UI_Images", TextName, color);

        x -= texture2D.width / 2;
        y -= texture2D.height / 2;

        y += 540; // ADD CUS OF EDITOR UI OFFSET



        GUI.DrawTexture(new Rect(x, y, texture2D.width, texture2D.height), texture2D);
    }

    void DrawBox(string TextName, float x, float y, float width, float height, Color color = default(Color))
    {
        y = -y;

        x += 960;
        y += 540;

        Texture2D texture2D = IMG2Sprite.GetTexture("UI_Images", TextName, color);

        x -= width / 2;
        y -= height / 2;

        y += 540; // ADD CUS OF EDITOR UI OFFSET



        GUI.DrawTexture(new Rect(x, y, width, height), texture2D);
    }

    void DrawBox(Color color, float x, float y, float width, float height)
    {
        y = -y;

        x += 960;
        y += 540;

        Texture2D texture2D = IMG2Sprite.GetTexture(color);

        x -= width / 2;
        y -= height / 2;

        y += 540; // ADD CUS OF EDITOR UI OFFSET



        GUI.DrawTexture(new Rect(x, y, width, height), texture2D);
    }

    static Rect ConvertCoords(float x, float y, float width, float height)
    {
        y = -y;

        x += 960;
        y += 540;

        x -= width / 2;
        y -= height / 2;

        y += 540; // ADD CUS OF EDITOR UI OFFSET

        return new Rect(x, y, width, height);
    }


    public static bool showPropertyWindow = false;
    public List<PropertyDrawer> propertyDrawers = new List<PropertyDrawer>()
    {
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Bool, Value = false},
        //new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Enum},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Float},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Refrence, Value = new TypeValue(typeof(GameObject), null)},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Text},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Vector3},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Bool, Value = false},
        //new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Enum},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Float},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Refrence, Value = new TypeValue(typeof(Transform), null)},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Text, StartValue = "Prefix"},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Vector3},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Bool, Value = false},
        //new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Enum},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Float},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Refrence, Value = new TypeValue(typeof(GameObject), null)},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Text},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Vector3},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Bool, Value = false},
        //new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Enum},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Float},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Refrence, Value = new TypeValue(typeof(Transform), null)},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Text},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Vector3},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Bool, Value = false},
        //new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Enum},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Float},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Refrence, Value = new TypeValue(typeof(GameObject), null)},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Text},
        new PropertyDrawer() {varibleName = "Property", propertyType = PropertyDrawer.PropertyValue.Vector3}
        
    };

    public List<ObjectTitle> objectTitles = new List<ObjectTitle>()
    {
        new ObjectTitle()
        {
            name = "Themes",
            objectCategories = new List<ObjectCategory>()
            {
                new ObjectCategory()
                {
                    name = "Woods",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = "Bush"
                        },
                        new ObjectItem()
                        {
                            name = "Tree"
                        },
                        new ObjectItem()
                        {
                            name = "Mushroom"
                        },
                        new ObjectItem()
                        {
                            name = "Fog"
                        },
                        new ObjectItem()
                        {
                            name = "Dirt"
                        },
                        new ObjectItem()
                        {
                            name = "Stones"
                        },
                        new ObjectItem()
                        {
                            name = "Lantern"
                        },
                        new ObjectItem()
                        {
                            name = "Magic stones"
                        },
                        new ObjectItem()
                        {
                            name = "Small Tree"
                        }
                    }
                },
                new ObjectCategory()
                {
                    name = "Desert",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = "Desert Pattern"
                        },
                        new ObjectItem()
                        {
                            name = "Small Crate"
                        },
                        new ObjectItem()
                        {
                            name = "Sand"
                        },
                        new ObjectItem()
                        {
                            name = "Long Crate"
                        },
                        new ObjectItem()
                        {
                            name = "Big Crate"
                        },
                        new ObjectItem()
                        {
                            name = "Sand Particle"
                        }
                    }
                },
                new ObjectCategory()
                {
                    name = "Factory",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Castle",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Winter",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Castle",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Laser",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Western",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Lava",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Xmas",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                new ObjectCategory()
                {
                    name = "Haloween",
                    objectItems = new List<ObjectItem>()
                    {
                        new ObjectItem()
                        {
                            name = ""
                        },
                    }
                },
                
            }
        }
    };

    public List<DrawQueue> DrawQueues = new List<DrawQueue>();
} 

public class DrawQueue
{
    public int type;
    public bool enabled;
    public string name;
    public Texture2D image;

    public List<DrawQueue> objectsAttached; // used if catogry
    public string catogryName; // used if object
}




/*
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
    public Sprite sprite;
    public bool Selected;

    public GameObject instantationObject;
    public GameObject IntantPrefab;
}
*/
/*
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
*/
