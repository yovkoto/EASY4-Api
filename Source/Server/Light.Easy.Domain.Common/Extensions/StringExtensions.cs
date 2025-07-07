namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Runtime.Serialization;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.Text;
    using System.Text.RegularExpressions;
    using Newtonsoft.Json;

    public static class StringExtensions
    {
        private static Random random = new Random();

        public static string DecodeBase64(this string input)
        {
            byte[] data = Convert.FromBase64String(input);

            return System.Text.Encoding.UTF8.GetString(data);
        }

        public static bool MatchesPattern(this string value, string pattern)
        {
            string regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*") + "$";

            return Regex.IsMatch(value, regexPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }


        public static string SafeUtf8BOM(this string xml)
        {
            string temp = xml;

            string byteOrderMarkUtf8 = Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble());

            if (temp.StartsWith(byteOrderMarkUtf8))
            {
                temp = temp.Remove(0, byteOrderMarkUtf8.Length);
            }

            return temp;
        }

        public static string StripHTML(this string htmlString, int maxLength = int.MaxValue, bool newLineBlanks = false)
        {
            if (string.IsNullOrEmpty(htmlString))
            {
                return htmlString;
            }

            if (newLineBlanks)
            {
                htmlString = htmlString.Replace("<br/>", " ").Replace("<BR/>", " ");
            }

            string pattern = @"<(.|\n)*?>";

            string s = Regex.Replace(htmlString, pattern, string.Empty);

            if (s.Length >= maxLength)
            {
                s = s.Substring(0, maxLength - 1);
            }

            return s;
        }

        public static string RandomString(int length = 16)
        {
            const string chars = "abcdef0123456789";

            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string SetCharAt(this string input, int pos, char replacement)
        {
            StringBuilder next = new StringBuilder(input);

            next[pos] = replacement;

            return next.ToString();
        }

        public static bool ContainsAny(this List<string> haystack, List<string> needles)
        {
            foreach (string needle in needles)
            {
                if (haystack.Contains(needle))
                {
                    return true;
                }
            }

            return false;
        }

        public static string CheckLeadingZero(this string target)
        {
            if (target != null && !target.StartsWith("0"))
            {
                target = "0" + target;
            }

            return target;
        }

        public static string RandomNumericString(int length = 6)
        {
            const string chars = "0123456789";

            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static bool IsNumeric(this object value)
        {
            if (value == null)
            {
                return false;
            }

            double d = 0;

            return double.TryParse(value.ToString(), out d);
        }

        public static string ToNummericString(this string value)
        {
            Regex rgx = new Regex("[^0-9]");
            return rgx.Replace(value, string.Empty);
        }

        public static bool IsDate(this object value)
        {
            if (value == null)
                return false;

            DateTime d = new DateTime();

            return DateTime.TryParse(value.ToString(), out d);
        }

        public static string FromGerman(this object s)
        {
            try
            {
                var ss = s.ToString();
                var sa = ss.Split('.');

                return sa[2] + "-" + sa[1] + "-" + sa[0];
            }
            catch { }

            return s == null ? string.Empty : s.ToString();
        }

        public static string PreventLength(this string s, int len)
        {
            if (s != null && s.Length > len)
                s = s.Substring(0, len);

            return s;
        }

        private const string HTML_TAG_PATTERN = "<.*?>";

        public static string StripHTML(string inputString)
        {
            return Regex.Replace(
              inputString, HTML_TAG_PATTERN, string.Empty, RegexOptions.None, TimeSpan.FromSeconds(10));
        }
    }

    public static class ReflectionExtensions
    {
        public static string GetDesignModeValue<T>(this Expression<Func<T>> propertyExpression)
        {
            var propName = (propertyExpression.Body as MemberExpression).Member.Name;

            var value = string.Format("<{0}>", propName);

            return value;
        }

        public static object GetDeepPropertyValue(this object obj, string propertyName)
        {
            foreach (var prop in propertyName.Split('.').Select(s => obj.GetType().GetProperty(s)))
            {
                obj = prop.GetValue(obj, null);
            }

            return obj;
        }

        public static object GetProperty(this object objectToCheck, string propertyName)
        {
            if (objectToCheck == null)
                return false;

            var type = objectToCheck.GetType();

            return type.GetProperty(propertyName).GetValue(objectToCheck, null);
        }

        public static bool HasProperty(this object objectToCheck, string propertyName)
        {
            if (objectToCheck == null)
                return false;

            var type = objectToCheck.GetType();

            return type.GetProperty(propertyName) != null;
        }

        public static Dictionary<string, object> ToDictionary(this object o)
        {
            return o.GetType()
                 .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                      .ToDictionary(prop => prop.Name, prop => prop.GetValue(o, null));
        }

        public static bool IsList(this object o)
        {
            if (o == null)
            {
                return false;
            }

            return o is IList &&
                   o.GetType().IsGenericType &&
                   o.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(List<>));
        }

        public static bool IsDictionary(this object o)
        {
            if (o == null)
            {
                return false;
            }

            return o is IDictionary &&
                   o.GetType().IsGenericType &&
                   o.GetType().GetGenericTypeDefinition().IsAssignableFrom(typeof(Dictionary<,>));
        }

        /// <summary>
        /// Will check the object if all of his properties are null
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public static bool AreAllNull(this object o)
        {
            return !o.GetType()
                    .GetProperties()
                    .Select(x => x.GetValue(o))
                    .Any(x => x != null);
        }

        public static T CloneJson<T>(this T obj)
        {
            string data = JsonConvert.SerializeObject(obj);

            return JsonConvert.DeserializeObject<T>(data);
        }
    }

    /// <summary>
    /// Reference Article http://www.codeproject.com/KB/tips/SerializedObjectCloner.aspx
    /// Provides a method for performing a deep copy of an object.
    /// Binary Serialization is used to perform the copy.
    /// </summary>
    public static class ObjectExtensions
    {
        public static T CastObject<T>(this object input)
        {
            return (T)input;
        }

        public static T ConvertObject<T>(this object input)
        {
            return (T)Convert.ChangeType(input, typeof(T));
        }

        public static object CastJson(this object input, Type target)
        {
            var cache = JsonConvert.SerializeObject(input);
            return JsonConvert.DeserializeObject(cache, target);
        }

        public static Dictionary<string, object?> ToDictionaryOfProps(this object source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            return source
                .GetType()
                .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                .Where(prop => prop.CanRead)
                .ToDictionary(
                    prop => prop.Name,
                    prop => prop.GetValue(source, null)
                );
        }

        /// <summary>
        /// Will return the name of the current class and method.
        /// </summary>
        /// <typeparam name="T">The object <see cref="T"/>.</typeparam>
        /// <param name="ob">The object <see cref="T"/>.</param>
        /// <returns>String {class}:{method}.</returns>
        public static string GetCurrentMethod<T>(this T ob)
            where T : class
            => $"{ob.GetType().Name}:{System.Reflection.MethodBase.GetCurrentMethod().Name}";

        public static T Clone<T>(this T source)
        {
            var serialized = JsonConvert.SerializeObject(source);

            return JsonConvert.DeserializeObject<T>(serialized);
        }

        /// <summary>
        /// Perform a deep Copy of the object.
        /// </summary>
        /// <typeparam name="T">The type of object being copied.</typeparam>
        /// <param name="source">The object instance to copy.</param>
        /// <returns>The copied object.</returns>
        public static T CloneBinary<T>(this T source)
        {
            // if (!typeof(T).IsSerializable)
            // {
            //     throw new ArgumentException("The type must be serializable.", "source");
            // }

            // Don't serialize a null object, simply return the default for that object
            if (ReferenceEquals(source, null))
            {
                return default(T);
            }

            string serialized = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(serialized);

            // IFormatter formatter = new BinaryFormatter();
            // Stream stream = new MemoryStream();
            // using (stream)
            // {
            //     formatter.Serialize(stream, source);
            //     stream.Seek(0, SeekOrigin.Begin);
            //     return (T)formatter.Deserialize(stream);
            // }
        }

        public static T Trim<T>(this T source)
        {
            System.Diagnostics.Trace.WriteLine("Trim start:  " + DateTime.Now.ToString());

            Type targetType = source.GetType();

            IList<PropertyInfo> props = new List<PropertyInfo>(targetType.GetProperties());

            foreach (var p in props)
            {
                System.Diagnostics.Trace.WriteLine("Trim property: " + p.Name + ":" + p.PropertyType);
                if (p.PropertyType == typeof(string))
                {
                    var value = p.GetValue(source, null);

                    if (value == null)
                    {
                        continue;
                    }

                    string sValue = value == null ? null : value.ToString().Trim();

                    try
                    {
                        p.SetValue(
                            source,
                            value == null ? null : Convert.ChangeType(sValue, p.PropertyType),
                            null);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.WriteLine(ex);
                    }
                }
                else if (p.PropertyType.IsClass)
                {
                    // var ic = p as IConvertible;

                    // if (ic == null) continue;
                    var value = p.GetValue(source, null);

                    if (value == null)
                    {
                        continue;
                    }

                    try
                    {
                        value = value.Trim();

                        p.SetValue(
                            source,
                            value == null ? null : Convert.ChangeType(value, p.PropertyType),
                            null);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.WriteLine(ex);
                    }
                }
            }

            System.Diagnostics.Trace.WriteLine("Trim end: " + DateTime.Now.ToString());

            return source;
        }

        public static Dictionary<string, string> ToDictionaryOfStrings<T>(this T source)
        {
            Type targetType = source.GetType();

            var res = new Dictionary<string, string>();

            IList<PropertyInfo> props = new List<PropertyInfo>(targetType.GetProperties());

            foreach (var p in props)
            {
                try
                {
                    var value = p.GetValue(source, null);

                    if (p.PropertyType == typeof(string)
                        || p.PropertyType == typeof(int)
                        || p.PropertyType == typeof(int)
                        || p.PropertyType == typeof(long)
                        || p.PropertyType == typeof(bool)
                        || p.PropertyType == typeof(DateTime))
                    {
                        res.Add(p.Name, value == null ? null : value.ToString());
                    }
                }
                catch
                {
                }
            }

            return res;
        }

        public static object ToInstance(this object item, string strFullyQualifiedName)
        {
            Type t = Type.GetType(strFullyQualifiedName);

            if (item.GetType() == typeof(Newtonsoft.Json.Linq.JObject))
            {
                return (item as Newtonsoft.Json.Linq.JObject).ToObject(t);
            }

            return Convert.ChangeType(item, t);
        }
    }
}
