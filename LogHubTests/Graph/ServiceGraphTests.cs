using LogHub.Graph;

namespace LogHubTests.Graph;

[TestFixture]
public class ServiceGraphTests
{
    /// <summary>Эталонный граф: A → B, C; B → D; C → D.</summary>
    private static ServiceGraph Reference() => new ServiceGraph()
        .AddService("A", "B", "C")
        .AddService("B", "D")
        .AddService("C", "D");

    [Test]
    public void DepthFirst_ReferenceGraph_ReturnsPreorder()
    {
        Assert.That(Reference().DepthFirst("A"), Is.EqualTo(new[] { "A", "B", "D", "C" }));
    }

    [Test]
    public void BreadthFirst_ReferenceGraph_ReturnsLevelOrder()
    {
        Assert.That(Reference().BreadthFirst("A"), Is.EqualTo(new[] { "A", "B", "C", "D" }));
    }

    [Test]
    public void ManualAndYieldIterators_ProduceSameSequence()
    {
        ServiceGraph graph = Reference();

        Assert.That(graph.DepthFirstYield("A"), Is.EqualTo(graph.DepthFirst("A").ToArray()));
    }

    [Test]
    public void NestedForeach_OverSameGraph_WorksForBothLoops()
    {
        ServiceGraph graph = Reference();
        List<string> pairs = new();

        foreach (string service in graph.DepthFirst("A"))
        {
            foreach (string dependency in graph.BreadthFirst(service))
            {
                pairs.Add($"{service}→{dependency}");
            }
        }

        Assert.Multiple(() =>
        {
            Assert.That(pairs, Has.Count.EqualTo(9));
            Assert.That(pairs, Does.Contain("A→A"));
            Assert.That(pairs, Does.Contain("D→D"));
        });
    }

    [Test]
    public void DepthFirst_GraphWithCycle_TerminatesAndVisitsEachNodeOnce()
    {
        ServiceGraph graph = new ServiceGraph()
            .AddService("A", "B")
            .AddService("B", "C")
            .AddService("C", "A");

        List<string> visited = graph.DepthFirst("A").ToList();

        Assert.That(visited, Is.EqualTo(new[] { "A", "B", "C" }));
    }

    [Test]
    public void FindCycle_GraphWithLoop_ReturnsPath()
    {
        ServiceGraph graph = new ServiceGraph()
            .AddService("FileLogSink", "SizeRotationPolicy")
            .AddService("SizeRotationPolicy", "FileLogSink");

        Assert.That(graph.FindCycle(), Is.EqualTo(new[] { "FileLogSink", "SizeRotationPolicy", "FileLogSink" }));
    }

    [Test]
    public void FindCycle_GraphWithoutLoop_ReturnsEmpty()
    {
        Assert.That(Reference().FindCycle(), Is.Empty);
    }

    [Test]
    public void Traversal_SingleNodeAndEmptyGraph_BehavePredictably()
    {
        ServiceGraph single = new ServiceGraph().AddService("Only");
        ServiceGraph empty = new ServiceGraph();

        Assert.Multiple(() =>
        {
            Assert.That(single.DepthFirst("Only"), Is.EqualTo(new[] { "Only" }));
            Assert.That(single.BreadthFirst("Only"), Is.EqualTo(new[] { "Only" }));
            Assert.That(empty.DepthFirst("Missing"), Is.Empty);
            Assert.That(empty.BreadthFirst("Missing"), Is.Empty);
            Assert.That(empty.DepthFirstYield("Missing"), Is.Empty);
            Assert.That(empty.FindCycle(), Is.Empty);
        });
    }

    [Test]
    public void ManualIterator_Reset_AllowsSecondPass()
    {
        ServiceGraph graph = Reference();
        using IEnumerator<string> enumerator = graph.DepthFirst("A").GetEnumerator();

        List<string> first = new();
        while (enumerator.MoveNext())
        {
            first.Add(enumerator.Current);
        }

        enumerator.Reset();
        List<string> second = new();
        while (enumerator.MoveNext())
        {
            second.Add(enumerator.Current);
        }

        Assert.That(second, Is.EqualTo(first));
    }

    [Test]
    public void DemoGraph_ContainsRealServicesAndConfigCycle()
    {
        ServiceGraph graph = ServiceGraphDemo.BuildWithCycle();

        Assert.Multiple(() =>
        {
            Assert.That(graph.Services, Does.Contain("LogPipeline"));
            Assert.That(graph.DepthFirst("Program").Count(), Is.EqualTo(graph.Services.Count));
            Assert.That(graph.FindCycle(), Is.Not.Empty);
        });
    }
}
