using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;
using System.IO;
using System.Collections;




public class PrivateRevert : MonoBehaviour
{





    public static FieldInfo GetField(Type classtypetochange, string fieldName)
    {

        return classtypetochange.GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

    }

    public static object GetPrivateVarible(Type classtypetochange, string fieldName, object class_instance)
    {
        FieldInfo field = classtypetochange.GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        //Debug.Log(field);
        //Debug.Log(field.GetValue(class_instance));
        object obj = field.GetValue(class_instance);

        return obj;
    }

    public static void SetPrivateVarible(Type classtypetochange, string fieldName, object changeto, object class_instance)
    {
        FieldInfo field = classtypetochange.GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        //Debug.Log(field);
        //Debug.Log(field.GetValue(container.GetComponent(classtypetochange)));

        field.SetValue(class_instance, changeto); //1 Instance of Script // changeto
    }

    public static object RunPrivateFunction(Type classtypetochange, object class_instance, string methodName, object[] arguments)
    {
        MethodInfo mi = classtypetochange.GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance);//.Invoke(classtypetochange, null);
        //Debug.Log(mi);

        object instance = null;
        if(class_instance != null)
        {
            instance = class_instance;
        }
        else
        {
            instance = Activator.CreateInstance(classtypetochange, null);
        }


        //Debug.Log(instance);
        object o = new object();
        try
        {



            o = mi.Invoke(instance, arguments);


        }
        catch
        {
            Debug.LogError("wrong arguments");
        }

        return o;
    }





}
