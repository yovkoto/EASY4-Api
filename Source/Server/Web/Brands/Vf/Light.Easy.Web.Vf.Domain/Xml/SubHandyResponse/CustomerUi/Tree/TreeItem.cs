namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Tree
{
    using System.Collections.Generic;
    using System.Linq;

    public class TreeItem
    {
        public string id { get; set; } = "root";

        public List<TreeItem> children { get; set; }

        public TreeItem() { }

        public string osfKey { get; set; }

        public string BusinessUnitId { get; set; }

        public string Category { get; set; }

        public TreeItem(string id)
        { 
            this.id = id; 
        }

        public bool HasChild(string id)
        {
            if (this.children == null || this.children.Count == 0)
                return false;

            return this.children.Where(x => x.id == id).Count() > 0;
        }

        public static void GetAll(List<TreeItem> target, TreeItem current)
        {
            if (target == null)
                target = new List<TreeItem>();

            if (current != null)
            {
                target.Add(current);

                if (current.children != null)
                {
                    foreach (var c in current.children)
                        GetAll(target, c);
                }
            }
        }

        public static void GetAllIds(List<string> target, TreeItem current)
        {
            if (target == null)
                target = new List<string>();

            if (current != null)
            {
                target.Add(current.id);

                if (current.children != null)
                {
                    foreach (TreeItem c in current.children)
                        GetAllIds(target, c);
                }
            }
        }

        public static void GetAllPaths(List<string> paths,
            string path,
            List<TreeItem> current,
            int level)
        {

            foreach (var ti in current)
            {
                string curPath = path == null ? "" + ti.id : path + "/" + ti.id;

                //sole bether - implemented for cable 
                if (level < 1)
                    curPath = ti.id;

                paths.Add(curPath);

                if (ti.children != null)
                    GetAllPaths(paths, curPath, ti.children, ++level);
            }
        }

        public static TreeItem FindPath(TreeItem source, List<string> path)
        {
            if (source.children == null)
                return null;

            if (path.Count() > 1)
            {
                TreeItem c = source.children.Where(x => x.id == path[0]).FirstOrDefault();
                if (c == null)
                    return null;
                else
                    return FindPath(c, path.Skip(1).ToList());
            }
            else
            {
                TreeItem c = source.children.Where(x => x.id == path[0]).FirstOrDefault();
                if (c == null)
                    return null;
                else
                    return c;
            }
        }

        public static TreeItem Root(TreeItem child) => new TreeItem()
        {
            children = new List<TreeItem>() { child }
        };
    }
}
