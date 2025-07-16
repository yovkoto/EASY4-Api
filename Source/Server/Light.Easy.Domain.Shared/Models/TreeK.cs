namespace Light.Easy.Domain.Shared.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Shared.Models.Base;

    public class Tree : BaseModel<string>
    {
        public static readonly string Root = "root";

        public Tree(string id = null)
        {
            if (id == null)
            {
                id = Root;
            }

            this.Id = id;
        }

        public List<Tree> Children { get; set; } = new List<Tree>();

        public string Key { get; set; }

        public string OsfKey { get; set; }

        public Tree HasItem(string id, List<Tree> items = null)
        {
            if (items == null)
            {
                items = new List<Tree>() { this };
            }

            foreach (var i in items)
            {
                if (i.Id == id)
                {
                    return i;
                }

                if (i.Children != null && i.Children.Count > 0)
                {
                    var ii = this.HasItem(id, i.Children);

                    if (ii != null)
                    {
                        return this.HasItem(id, ii.Children);
                    }
                }
            }

            return null;
        }

        public virtual Tree ToSingle(Tree item) => new Tree() { Children = new List<Tree>() { item } };

        public virtual Tree ToSingle() => new Tree() { Children = new List<Tree>() { this } };

        public bool HasChild(string id)
        {
            if (this.Children == null)
            {
                return false;
            }

            return this.Children.Where(x => x.Id == id).Count() > 0;
        }

        public static Tree FindPath(Tree source, List<string> path)
        {
            if (source.Children == null)
            {
                return null;
            }

            if (path.Count() > 1)
            {
                var c = source.Children.Where(x => x.Id == path[0]).FirstOrDefault();
                if (c == null)
                {
                    return null;
                }
                else
                {
                    return FindPath(c, path.Skip(1).ToList());
                }
            }
            else
            {
                var c = source.Children.Where(x => x.Id == path[0]).FirstOrDefault();
                if (c == null)
                {
                    return null;
                }
                else
                {
                    return c;
                }
            }
        }

        public static void GetAllPaths(
            List<string> paths,
            string path,
            List<Tree> current,
            int level)
        {
            foreach (var ti in current)
            {
                string curPath = path == null ? string.Empty + ti.Id : path + "/" + ti.Id;

                // sole bether - implemented for cable
                if (level < 1)
                {
                    curPath = ti.Id;
                }

                paths.Add(curPath);

                if (ti.Children != null)
                {
                    GetAllPaths(paths, curPath, ti.Children, ++level);
                }
            }
        }

        public static List<string> GetIds(Tree source)
        {
            List<string> res = new List<string>();

            void Add(List<string> target, Tree item)
            {
                target.Add(item.Id);

                if (item.Children != null)
                {
                    foreach (var c in item.Children)
                    {
                        Add(target, c);
                    }
                }
            }

            Add(res, source);

            return res.Where(x => x != Root).Distinct().ToList();
        }

        public static Dictionary<string, string> GetIdsWithOsf(Tree source)
        {
            var res = new Dictionary<string, string>();

            void Add(Dictionary<string, string> target, Tree item)
            {
                if (item.Id != Tree.Root)
                {
                    target.Add(item.Id, item.OsfKey);
                }

                if (item.Children != null)
                {
                    foreach (var c in item.Children)
                    {
                        Add(target, c);
                    }
                }
            }

            Add(res, source);

            return res;
        }
    }

    public class TreeK<T>
    {
        public List<TreeK<T>> children { get; private set; }

        public T value { get; private set; }

        public TreeK<T> parent { get; private set; }

        public TreeK(T value, params TreeK<T>[] childs)
        {
            this.value = value;
            this.children = new List<TreeK<T>>(childs);
        }

        public TreeK<T> AddChild(T value)
        {
            var node = new TreeK<T>(value) { parent = this };
            this.children.Add(node);
            return node;
        }

        public IEnumerable<TreeK<T>> AddChildren(params T[] values)
        {
            return values.Select(this.AddChild).ToArray();
        }

        public bool RemoveChild(TreeK<T> node)
        {
            return this.children.Remove(node);
        }

        public IEnumerable<T> OrderDFS()
        {
            var result = new List<T>();

            DFS(this, result);

            return result;

            void DFS(TreeK<T> node, List<T> result)
            {
                foreach (var child in node.children)
                {
                    DFS(child, result);
                }

                result.Add(node.value);
            }
        }

        public IEnumerable<T> OrderBFS()
        {
            var queue = new Queue<TreeK<T>>();
            var result = new List<T>();

            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                result.Add(current.value);

                foreach (var child in current.children)
                {
                    queue.Enqueue(child);
                }
            }

            return result;
        }
    }
}
