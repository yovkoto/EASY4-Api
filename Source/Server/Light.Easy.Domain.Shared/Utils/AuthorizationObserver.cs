namespace Light.Easy.Domain.Shared
{
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Reflection;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json.Linq;

    public class AuthorizationObserver
    {
        private const string AUTHORIZE_ATTRIBUTE_CONTENT = "authorize";
        private const string SECURITY_ATTRIBUTE_CONTENT = "security";
        private const string AUTH_ATTRIBUTES_PROP_NAME = "authAttributes";
        private const string NAMED_ARGS_PROP_NAME = "namedArgs";
        private const string CONSTRUCTOR_ARGS_PROP_NAME = "ctorArgs";
        private const string ACTIONS_PROP_NAME = "actions";

        // Get information about the authorization and security attributes of the controllers in the calling microservice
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
                    .Where(a => a.AttributeType.Name.ToLower().Contains(AUTHORIZE_ATTRIBUTE_CONTENT) ||
                                a.AttributeType.Name.ToLower().Contains(SECURITY_ATTRIBUTE_CONTENT));

                var authAttrObj = new JObject();
                foreach (var attData in attributeData)
                {
                    var namedArgArr = new JArray();
                    foreach (var arg in attData.NamedArguments)
                    {
                        namedArgArr.Add(JToken.FromObject(new Dictionary<string, object> { { arg.MemberName, arg.TypedValue.Value } }));
                    }

                    var obj = new JObject(new JProperty(NAMED_ARGS_PROP_NAME, namedArgArr));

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

                    obj.Add(CONSTRUCTOR_ARGS_PROP_NAME, ctorArgArr);
                    authAttrObj.Add(attData.AttributeType.Name, obj);
                }

                classObj.Add(AUTH_ATTRIBUTES_PROP_NAME, authAttrObj);
                var actObj = new JObject();
                var actArr = new JArray();
                foreach (var methodData in classType.GetMethods().Where(m => m.DeclaringType == classType))
                {
                    var jArrMethods = new JArray();

                    attributeData = methodData
                        .GetCustomAttributesData()
                        .Where(a => a.AttributeType.Name.ToLower().Contains(AUTHORIZE_ATTRIBUTE_CONTENT) ||
                                a.AttributeType.Name.ToLower().Contains(SECURITY_ATTRIBUTE_CONTENT));

                    var attrObj = new JObject();
                    foreach (var attData in attributeData)
                    {
                        var namedArgArr = new JArray();
                        foreach (var arg in attData.NamedArguments)
                        {
                            namedArgArr.Add(JToken.FromObject(new Dictionary<string, object> { { arg.MemberName, arg.TypedValue.Value } }));
                        }

                        var obj = new JObject(new JProperty(NAMED_ARGS_PROP_NAME, namedArgArr));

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

                        obj.Add(CONSTRUCTOR_ARGS_PROP_NAME, ctorArgArr);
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

                classObj.Add(ACTIONS_PROP_NAME, actObj);
                projObj.Add(classType.Name, classObj);
            }

            return new JObject(new JProperty(assembly.GetName().Name, projObj));
        }
    }
}


