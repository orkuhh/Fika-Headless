using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine.Experimental.Rendering;

namespace Fika.Headless.Patches.TextureValidateFormat;

/// <summary>
/// <see href="https://github.com/Unity-Technologies/UnityCsReference/blob/77b37cd9f002e27b45be07d6e3667ee53985ec82/Runtime/Export/Graphics/Texture.cs#L730"/>
/// </summary>
public class ValidateFormatPatch3 : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Texture).GetMethod(nameof(Texture.ValidateFormat),
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.ExactBinding,
            [typeof(GraphicsFormat), typeof(GraphicsFormatUsage)]);
    }

    [PatchPostfix]
    public static void Postfix(ref bool __result)
    {
        __result = true;
    }
}