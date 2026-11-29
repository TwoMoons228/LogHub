namespace LogHub.Graph;

/// <summary>
/// Граф зависимостей сервисов: узел — сервис, ребро — «зависит от».
/// Обходы вынесены из коллекции: узел не знает, в каком порядке его посетят.
/// </summary>
public sealed class ServiceGraph
{
    private readonly Dictionary<string, List<string>> _dependencies = new(StringComparer.Ordinal);

    public IReadOnlyCollection<string> Services => _dependencies.Keys;

    public ServiceGraph AddService(string name, params string[] dependencies)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(dependencies);

        if (!_dependencies.TryGetValue(name, out List<string>? list))
        {
            list = new List<string>();
            _dependencies[name] = list;
        }

        foreach (string dependency in dependencies)
        {
            if (!list.Contains(dependency))
            {
                list.Add(dependency);
            }

            _dependencies.TryAdd(dependency, new List<string>());
        }

        return this;
    }

    public bool HasService(string name) => _dependencies.ContainsKey(name);

    public IReadOnlyList<string> DependenciesOf(string name) =>
        _dependencies.TryGetValue(name, out List<string>? list) ? list : Array.Empty<string>();

    /// <summary>Обход в глубину ручной реализацией итератора (MoveNext / Current / Reset / Dispose).</summary>
    public IEnumerable<string> DepthFirst(string root) => new DepthFirstEnumerable(this, root);

    /// <summary>Тот же обход через yield return.</summary>
    public IEnumerable<string> DepthFirstYield(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);

        if (!HasService(root))
        {
            yield break;
        }

        HashSet<string> visited = new(StringComparer.Ordinal);
        Stack<string> stack = new();
        stack.Push(root);

        while (stack.Count > 0)
        {
            string node = stack.Pop();
            if (!visited.Add(node))
            {
                continue;
            }

            yield return node;

            IReadOnlyList<string> dependencies = DependenciesOf(node);
            for (int i = dependencies.Count - 1; i >= 0; i--)
            {
                stack.Push(dependencies[i]);
            }
        }
    }

    /// <summary>Обход в ширину. Каждый вызов создаёт своё состояние, поэтому вложенные foreach работают.</summary>
    public IEnumerable<string> BreadthFirst(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);

        if (!HasService(root))
        {
            yield break;
        }

        HashSet<string> visited = new(StringComparer.Ordinal);
        Queue<string> queue = new();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            string node = queue.Dequeue();
            if (!visited.Add(node))
            {
                continue;
            }

            yield return node;

            foreach (string dependency in DependenciesOf(node))
            {
                queue.Enqueue(dependency);
            }
        }
    }

    /// <summary>
    /// Ищет цикл и возвращает путь до него, например ServiceA → ServiceB → ServiceA.
    /// Пустой список — циклов нет.
    /// </summary>
    public IReadOnlyList<string> FindCycle()
    {
        HashSet<string> visited = new(StringComparer.Ordinal);
        HashSet<string> inStack = new(StringComparer.Ordinal);
        List<string> path = new();

        foreach (string service in _dependencies.Keys)
        {
            if (!visited.Contains(service) && Visit(service))
            {
                return path.ToArray();
            }
        }

        return Array.Empty<string>();

        bool Visit(string node)
        {
            visited.Add(node);
            inStack.Add(node);
            path.Add(node);

            foreach (string dependency in DependenciesOf(node))
            {
                if (inStack.Contains(dependency))
                {
                    path.Add(dependency);
                    return true;
                }

                if (!visited.Contains(dependency) && Visit(dependency))
                {
                    return true;
                }
            }

            path.RemoveAt(path.Count - 1);
            inStack.Remove(node);
            return false;
        }
    }

    /// <summary>Перечисляемое поверх ручного итератора: каждый foreach получает свой экземпляр.</summary>
    private sealed class DepthFirstEnumerable : IEnumerable<string>
    {
        private readonly ServiceGraph _graph;
        private readonly string _root;

        public DepthFirstEnumerable(ServiceGraph graph, string root)
        {
            _graph = graph;
            _root = root;
        }

        public IEnumerator<string> GetEnumerator() => new DepthFirstEnumerator(_graph, _root);

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>
    /// Ручная реализация итератора: явно видно состояние обхода, его можно сбросить.
    /// Компилятор разворачивает yield return в такой же вложенный класс с полем состояния.
    /// </summary>
    private sealed class DepthFirstEnumerator : IEnumerator<string>
    {
        private readonly ServiceGraph _graph;
        private readonly string _root;
        private readonly HashSet<string> _visited = new(StringComparer.Ordinal);
        private readonly Stack<string> _stack = new();
        private string? _current;

        public DepthFirstEnumerator(ServiceGraph graph, string root)
        {
            _graph = graph;
            _root = root;
            Reset();
        }

        public string Current => _current ?? throw new InvalidOperationException("MoveNext не вернул элемент.");

        object System.Collections.IEnumerator.Current => Current;

        public bool MoveNext()
        {
            while (_stack.Count > 0)
            {
                string node = _stack.Pop();
                if (!_visited.Add(node))
                {
                    continue;
                }

                IReadOnlyList<string> dependencies = _graph.DependenciesOf(node);
                for (int i = dependencies.Count - 1; i >= 0; i--)
                {
                    _stack.Push(dependencies[i]);
                }

                _current = node;
                return true;
            }

            _current = null;
            return false;
        }

        public void Reset()
        {
            _stack.Clear();
            _visited.Clear();
            if (_graph.HasService(_root))
            {
                _stack.Push(_root);
            }

            _current = null;
        }

        public void Dispose() => _stack.Clear();
    }
}
