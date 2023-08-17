namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Reflection;

    public class ExpandoWrapper : DynamicObject
    {
        private readonly object item;
        private readonly Dictionary<string, PropertyInfo> lookup = new Dictionary<string, PropertyInfo>(StringComparer.InvariantCulture);
        private readonly Dictionary<string, PropertyInfo> ignoreCaseLookup = new Dictionary<string, PropertyInfo>(StringComparer.InvariantCultureIgnoreCase);

        private readonly Dictionary<string, Box> lookupExtra = new Dictionary<string, Box>(StringComparer.InvariantCulture);
        private readonly Dictionary<string, Box> ignoreCaseLookupExtra = new Dictionary<string, Box>(StringComparer.InvariantCultureIgnoreCase);

        private class Box
        {
            public Box(object item)
            {
                this.Item = item;
            }

            public object Item { get; }
        }

        public ExpandoWrapper(object item)
        {
            this.item = item;

            var itemType = item.GetType();

            foreach (var propertyInfo in itemType.GetProperties())
            {
                this.lookup.Add(propertyInfo.Name, propertyInfo);

                this.ignoreCaseLookup.Add(propertyInfo.Name, propertyInfo);
            }
        }

        public override bool TryGetMember(GetMemberBinder binder, out object result)
        {
            result = null;

            PropertyInfo lookup;

            if (binder.IgnoreCase)
            {
                this.ignoreCaseLookup.TryGetValue(binder.Name, out lookup);
            }
            else
            {
                this.lookup.TryGetValue(binder.Name, out lookup);
            }

            if (lookup != null)
            {
                result = lookup.GetValue(this.item);
                return true;
            }

            Box box;

            if (binder.IgnoreCase)
            {
                this.ignoreCaseLookupExtra.TryGetValue(binder.Name, out box);
            }
            else
            {
                this.lookupExtra.TryGetValue(binder.Name, out box);
            }

            if (box != null)
            {
                result = box.Item;

                return true;
            }

            return false;
        }

        public override bool TrySetMember(SetMemberBinder binder, object value)
        {
            PropertyInfo lookup;

            if (binder.IgnoreCase)
            {
                this.ignoreCaseLookup.TryGetValue(binder.Name, out lookup);
            }
            else
            {
                this.lookup.TryGetValue(binder.Name, out lookup);
            }

            if (lookup != null)
            {
                lookup.SetValue(this.item, value);
                return true;
            }

            var box = new Box(value);

            this.ignoreCaseLookupExtra[binder.Name] = box;

            this.lookupExtra[binder.Name] = box;

            return true;
        }
    }
}
