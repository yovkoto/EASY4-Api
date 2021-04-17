namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using System.Collections.Generic;
    using System.Linq;

    public class Tree<T>
    {
        public List<Tree<T>> children { get; private set; }

        public T value { get; private set; }

        public Tree<T> parent { get; private set; }

        public Tree(T value, params Tree<T>[] children)
        {
            this.value = value;
            this.children = new List<Tree<T>>(children);
        }

        public Tree<T> AddChild(T value)
        {
            var node = new Tree<T>(value) { parent = this };
            this.children.Add(node);
            return node;
        }

        public IEnumerable<Tree<T>> AddChildren(params T[] values)
        {
            return values.Select(AddChild).ToArray();
        }

        public bool RemoveChild(Tree<T> node)
        {
            return this.children.Remove(node);
        }

        public IEnumerable<T> OrderDFS()
        {
            var result = new List<T>();

            DFS(this, result);

            return result;

            void DFS(Tree<T> node, List<T> result)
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
            var queue = new Queue<Tree<T>>();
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
