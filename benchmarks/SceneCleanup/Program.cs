using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using BSG.Unity.Wires;
using EFT.Interactive;
using Fika.Headless.Patches.DestroyGraphics;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
var cleanup = typeof(SceneModificationHandler).GetMethod("DestroyRenderers",
    BindingFlags.NonPublic | BindingFlags.Instance).CreateDelegate<Action<GameObject>>(new SceneModificationHandler());

Type[] components = [typeof(WindowBreaker), typeof(AmbientLight), typeof(AreaLight), typeof(HotObject),
    typeof(RoadSplineGenerator), typeof(RoadSolidMarkGenerator), typeof(RoadMarksGenerator),
    typeof(WireGenerator), typeof(WireSplineGenerator)];
string[] names = ["Warehouse_Wall_Concrete_01", "Frame_DoOr_03", "GLAssPanel", "floor", ""];
foreach (string name in names)
{
    foreach (Type component in components.Append(null))
    {
        var obj = new GameObject(name) { Component = component };
        var particle = new ParticleSystem { gameObject = obj };
        var glass = new Material("GlAss_02", true);
        var wall = new Material("Wall", true);
        var plain = new Material("Plain", false);
        var renderer = new Renderer { gameObject = obj, sharedMaterials = [glass, null, wall, plain] };
        obj.Renderers = [renderer];
        obj.Particles = [particle];
        cleanup(obj);
        bool door = name == names[1];
        bool keep = door || name == names[2] || component != null;
        if (renderer.Destroyed == keep || particle.Destroyed == door || particle.Stopped == door ||
            glass.Destroyed || glass.mainTexture == null || !wall.Destroyed || wall.mainTexture != null ||
            !plain.Destroyed || plain.mainTexture == null)
            throw new Exception($"Unexpected cleanup for {name} / {component}");
    }
}
Console.WriteLine("50 functional cases passed");

int passes = args.Length == 0 ? 100 : int.Parse(args[0]);
var root = new GameObject("Root") { Renderers = new Renderer[10000], Particles = [] };
for (int i = 0; i < root.Renderers.Length; i++)
{
    int slot = i % 20;
    var obj = new GameObject(names[slot < 3 ? slot : 0]) { Component = slot == 3 ? components[i / 20 % 9] : null };
    root.Renderers[i] = new Renderer { gameObject = obj, sharedMaterials = [new Material("Concrete_01", true)] };
}
for (int i = 0; i < 10; i++) cleanup(root);
GC.Collect();
using var process = Process.GetCurrentProcess();
var cpu = process.TotalProcessorTime;
long allocated = GC.GetAllocatedBytesForCurrentThread();
long start = Stopwatch.GetTimestamp();
for (int i = 0; i < passes; i++) cleanup(root);
var elapsed = Stopwatch.GetElapsedTime(start);
allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
cpu = process.TotalProcessorTime - cpu;
process.Refresh();
long peak = process.PeakWorkingSet64;
if (root.Renderers.Count(r => r.Destroyed) != 8500) throw new Exception("Renderer count mismatch");
Console.WriteLine($"passes={passes} cpu_ms={cpu.TotalMilliseconds:F1} wall_ms={elapsed.TotalMilliseconds:F1} peak_bytes={peak} allocated_bytes={allocated}");
