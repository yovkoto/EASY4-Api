namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Reflection;

    public class ExpandoWrapper : DynamicObject
    {
        private readonly object _item;
        private readonly Dictionary<string, PropertyInfo> _lookup = new Dictionary<string, PropertyInfo>(StringComparer.InvariantCulture);
        private readonly Dictionary<string, PropertyInfo> _ignoreCaseLookup = new Dictionary<string, PropertyInfo>(StringComparer.InvariantCultureIgnoreCase);

        private readonly Dictionary<string, Box> _lookupExtra = new Dictionary<string, Box>(StringComparer.InvariantCulture);
        private readonly Dictionary<string, Box> _ignoreCaseLookupExtra = new Dictionary<string, Box>(StringComparer.InvariantCultureIgnoreCase);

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
            this._item = item;

            var itemType = item.GetType();

            foreach (var propertyInfo in itemType.GetProperties())
            {
                this._lookup.Add(propertyInfo.Name, propertyInfo);

                this._ignoreCaseLookup.Add(propertyInfo.Name, propertyInfo);
            }
        }

        public override bool TryGetMember(GetMemberBinder binder, out object result)
        {
            result = null;

            PropertyInfo lookup;

            if (binder.IgnoreCase)
            {
                this._ignoreCaseLookup.TryGetValue(binder.Name, out lookup);
            }
            else
            {
                this._lookup.TryGetValue(binder.Name, out lookup);
            }

            if (lookup != null)
            {
                result = lookup.GetValue(this._item);
                return true;
            }

            Box box;

            if (binder.IgnoreCase)
            {
                this._ignoreCaseLookupExtra.TryGetValue(binder.Name, out box);
            }
            else
            {
                this._lookupExtra.TryGetValue(binder.Name, out box);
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
                this._ignoreCaseLookup.TryGetValue(binder.Name, out lookup);
            }
            else
            {
                this._lookup.TryGetValue(binder.Name, out lookup);
            }

            if (lookup != null)
            {
                lookup.SetValue(this._item, value);
                return true;
            }

            var box = new Box(value);

            this._ignoreCaseLookupExtra[binder.Name] = box;

            this._lookupExtra[binder.Name] = box;

            return true;
        }
    }
}
