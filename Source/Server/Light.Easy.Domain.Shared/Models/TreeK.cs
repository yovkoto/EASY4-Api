namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models.Base;
    using System.Collections.Generic;
    using System.Linq;

    public class Tree : BaseModel<string>
    { 
        public List<Tree> children { get; set; }

        public Tree() {
            this.id = "root";
        }

        public Tree(string id) {
            this.id = id;

            children = new List<Tree>();
        }
    }

    public class TreeK<T>
    {
        public List<TreeK<T>> children { get; private set; }

        public T value { get; private set; }

        public TreeK<T> parent { get; private set; }

        public TreeK(T value, params TreeK<T>[] children)
        {
            this.value = value;
            this.children = new List<TreeK<T>>(children);
        }

        public TreeK<T> AddChild(T value)
        {
            var node = new TreeK<T>(value) { parent = this };
            this.children.Add(node);
            return node;
        }

        public IEnumerable<TreeK<T>> AddChildren(params T[] values)
        {
            return values.Select(AddChild).ToArray();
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
