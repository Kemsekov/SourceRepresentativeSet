using System.Drawing;
using GraphSharp;
using GraphSharp.Graphs;
using MathNet.Numerics.LinearAlgebra.Single;
using SixLabors.ImageSharp;
using SysColor = System.Drawing.Color;

// Create two examples of graphs
// Find all SCC's
// Do scc's condensation
// Find all sources
// Print sources

// number of nodes
var N = 10;

var graph = new Graph();
graph.Do.CreateNodes(N);
graph.Converter.FromConnectionsList(new Dictionary<int, int[]>{
    {1, [ 2, 10 ]},
    {2, [ 3 ]},
    {3, [ 1, 4 ]},
    {4, [ 50 ]},
    {50, [ 6 ]},
    {6, [ 7,8 ]},
    {7, [ 6 ]},
    {8, [ 6 ]},
    {9, [ 7,10 ]},
    {10, [ 8 ]},
});

foreach (var n in graph.Nodes)
{
    n.MapProperties().Color = SysColor.Red;
}

var pos = graph.Do.PlanarRender([1, 2, 3, 6, 9]);

var sources = FindSourceRepresentativeSet(graph);

var colors_shift = Random.Shared.NextInt64();
var colors = new[] { KnownColor.Blue, KnownColor.Violet, KnownColor.Brown };
var ind = 0;
foreach (var n in sources)
{
    System.Console.WriteLine($"Base node {ind}");
    var c = colors[ind++ % colors.Length];
    foreach (var scc_node in n)
    {
        scc_node.MapProperties().Color = SysColor.FromKnownColor(c);
        System.Console.WriteLine($"\t{scc_node.Id}");
    }
}

System.Console.WriteLine("Creating Image...");
using var image = ImageSharpShapeDrawer.CreateImage(graph, drawer =>
{
    drawer.Clear(SysColor.Black);
    drawer.DrawEdgesParallel(graph.Edges, 0.008, color: SysColor.Azure);
    drawer.DrawDirectionsParallel(graph.Edges, 0.01, 0.4, color: SysColor.GreenYellow);
    drawer.DrawNodesParallel(graph.Nodes, 0.02);
    drawer.DrawNodeIds(graph.Nodes, SysColor.White, 0.02);
},
    x => (Vector)(pos[x.Id] * 0.9f + 0.05f),
    outputResolution: 2000
);

System.Console.WriteLine("Saving Image...");
image.SaveAsJpeg("example.jpg");

static IEnumerable<IImmutableNodeSource<INode>> FindSourceRepresentativeSet(Graph graph)
{
    var condensed_graph = graph.Do.CondenseSCC();
    var sources = condensed_graph.Nodes.Where(n => condensed_graph.Edges.IsSource(n.Id)).Select(c=>c.Component.Nodes);
    return sources;
    
}