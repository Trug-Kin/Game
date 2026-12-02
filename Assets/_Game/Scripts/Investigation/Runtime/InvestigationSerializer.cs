using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace ConRoi.Investigation
{
    // Only public data fields, no Unity Vector3 computed properties/type metadata.
    // Json.NET's round-trip numeric writer preserves the low bits of trace timestamps.
    public static class InvestigationSerializer
    {
        sealed class FieldsOnly : DefaultContractResolver
        {
            protected override List<MemberInfo> GetSerializableMembers(Type type)
            {
                return type.GetFields(BindingFlags.Instance|BindingFlags.Public)
                    .Where(f=>!Attribute.IsDefined(f,typeof(NonSerializedAttribute))).Cast<MemberInfo>().ToList();
            }
        }
        static readonly JsonSerializerSettings Settings=new JsonSerializerSettings {
            ContractResolver=new FieldsOnly(),ObjectCreationHandling=ObjectCreationHandling.Replace,
            TypeNameHandling=TypeNameHandling.None,MissingMemberHandling=MissingMemberHandling.Error,
            FloatParseHandling=FloatParseHandling.Double,DateParseHandling=DateParseHandling.None,
            FloatFormatHandling=FloatFormatHandling.String,Formatting=Formatting.None,
            Culture=System.Globalization.CultureInfo.InvariantCulture,MaxDepth=96
        };
        public static string Encode(object value)=>JsonConvert.SerializeObject(value,Settings);
        public static InvestigationSession DecodeSession(string json)=>JsonConvert.DeserializeObject<InvestigationSession>(json,Settings);
        public static T Clone<T>(T value)=>JsonConvert.DeserializeObject<T>(Encode(value),Settings);
    }
}
