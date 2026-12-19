using NuclearOption.SavedMission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Bindings;
using static UnityEngine.GraphicsBuffer;

namespace Aeriicat_0_35
{
    //Hello, Aeriicat here. Any additionally methods I need, I will put them in this script.
     static class ReflectionMethods
    {
        public static BindingFlags NonPublicFieldsInInstance = (BindingFlags.Instance | BindingFlags.NonPublic);
        public static FieldInfo GetField(string FieldName, object Target) => Target.GetType().GetField(FieldName, NonPublicFieldsInInstance);
        public static object GetFieldValue(string FieldName, object Target) => GetField(FieldName, Target).GetValue(Target);
        public static void SetFieldValue(string FieldName, object Target, object Value) { GetField(FieldName, Target).SetValue(Target, Value); }


        public static FieldInfo[] GetFields(string FieldName, object Target) => Target.GetType().GetFields(NonPublicFieldsInInstance);

       //If broken, i have removed this: 

    }
}
