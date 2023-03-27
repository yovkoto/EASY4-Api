namespace Light.Easy.Domain.Shared
{
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json.Linq;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Reflection;

    public class AuthorizationObserver
    {
        public static JObject GetInfo()
        {
            var result = new JObject();
            var assembly = Assembly.GetEntryAssembly();
            var classTypes = assembly
                .GetTypes()
                .Where(x => x.IsClass && !x.IsAbstract && x.IsSubclassOf(typeof(ControllerBase)));


            var projObj = new JObject();
            foreach (var classType in classTypes)
            {
                var classObj = new JObject();

                var attributeData = classType
                    .GetCustomAttributesData()
                    .Where(a => a.AttributeType.Name.ToLower().Contains("authorize"));

                var authAttrObj = new JObject();

                foreach (var attData in attributeData)
                {
                    var attArr = new JArray();
                    foreach (var arg in attData.NamedArguments)
                    {
                        attArr.Add(JToken.FromObject(new Dictionary<string, object> { { arg.MemberName, arg.TypedValue.Value } }));
                    }
                    authAttrObj.Add(attData.AttributeType.Name, attArr);
                }

                classObj.Add("authAttributes", authAttrObj);
                var actObj = new JObject();
                var actArr = new JArray();
                foreach (var methodData in classType.GetMethods().Where(m => m.DeclaringType == classType))
                {
                    var jArrMethods = new JArray();

                    attributeData = methodData
                        .GetCustomAttributesData()
                        .Where(a => a.AttributeType.Name.ToLower().Contains("authorize") ||
                                a.AttributeType.Name.ToLower().Contains("security"));

                    var attrObj = new JObject();
                    foreach (var attData in attributeData)
                    {
                        var namedArgArr = new JArray();
                        foreach (var arg in attData.NamedArguments)
                        {
                            namedArgArr.Add(JToken.FromObject(new Dictionary<string, object> { { arg.MemberName, arg.TypedValue.Value } }));
                        }

                        var obj = new JObject(new JProperty("namedArgs", namedArgArr));

                        var ctorArgArr = new JArray();
                        foreach (var arg in attData.ConstructorArguments)
                        {
                            if (arg.Value.GetType() == typeof(ReadOnlyCollection<CustomAttributeTypedArgument>))
                            {
                                foreach (CustomAttributeTypedArgument cataElement in
                                    (ReadOnlyCollection<CustomAttributeTypedArgument>)arg.Value)
                                {
                                    ctorArgArr.Add(cataElement.Value.ToString());
                                }

                            }
                            else
                            {
                                ctorArgArr.Add(arg.Value.ToString());
                            }
                        }
                        obj.Add("ctorArgs", ctorArgArr);
                        attrObj.Add(attData.AttributeType.Name, obj);
                    }
                    if (actObj.ContainsKey(methodData.Name))
                    {
                        actObj.Value<JArray>(methodData.Name).Add(attrObj);
                    }
                    else
                    {
                        actObj.Add(methodData.Name, new JArray(attrObj));

                    }
                }
                classObj.Add("actions", actObj);
                projObj.Add(classType.Name, classObj);
            }

            return new JObject(new JProperty(assembly.GetName().Name, projObj));
        }
    }
}


