using System.Collections;
using System.Reflection;

// Only the managed cleanup loop is under test. No Unity runtime or game files.
namespace BSG.Unity.Wires { public class WireGenerator; public class WireSplineGenerator; }
namespace EFT.Interactive { public class WindowBreaker; }
public class AmbientLight;
public class AreaLight;
public class HotObject;
public class RoadSplineGenerator;
public class RoadSolidMarkGenerator;
public class RoadMarksGenerator;

namespace SPT.Reflection.Patching
{
    public abstract class ModulePatch { protected abstract MethodBase GetTargetMethod(); }
    public class PatchPostfix : Attribute;
}
namespace HarmonyLib
{
    public static class AccessTools
    {
        public static MethodBase Method(Type t, string name, Type[] args) => throw new NotSupportedException();
    }
}
namespace UnityEngine.SceneManagement
{
    public enum LoadSceneMode { Single }
    public class SceneManager
    {
        public static void LoadSceneAsync() => throw new NotSupportedException();
        public static Scene GetSceneByName(string name) => throw new NotSupportedException();
    }
    public class Scene
    {
        public bool IsValid() => true;
        public GameObject[] GetRootGameObjects() => throw new NotSupportedException();
    }
}
public class AsyncOperation { public bool isDone; }
public static class FikaHeadlessPlugin
{
    public static class FikaHeadlessLogger { public static void LogDebug(string message) { } }
}
public class MonoBehaviour
{
    public GameObject gameObject;
    public void StartCoroutine(IEnumerator routine) => throw new NotSupportedException();
    public void Destroy(Item item) => item.Destroyed = true;
}
public class Item { public bool Destroyed; }
public class GameObject(string name) : Item
{
    public string name = name;
    public Type Component;
    public Renderer[] Renderers;
    public ParticleSystem[] Particles;
    public T AddComponent<T>() => throw new NotSupportedException();
    public T[] GetComponentsInChildren<T>(bool inactive) =>
        typeof(T) == typeof(Renderer) ? (T[])(object)Renderers : (T[])(object)Particles;
    public object GetComponent(Type type) => Component == type ? this : null;
}
public class Renderer : Item
{
    public GameObject gameObject;
    public Material[] sharedMaterials;
}
public class ParticleSystem : Item
{
    public GameObject gameObject;
    public bool Stopped;
    public void Stop() => Stopped = true;
}
public class Material(string name, bool textured) : Item
{
    public string name = name;
    public object mainTexture = new();
    public bool HasProperty(string property) => textured && property == "_MainTex";
}
