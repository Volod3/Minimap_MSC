using UnityEngine;

namespace Minimap;

/// <summary>Shared performance settings (Low-End PC mode).</summary>
public static class MinimapPerformance
{
	/// <summary>Low-End PC mode (set on game load from the mod settings).</summary>
	public static bool LowEnd { get; private set; }

	/// <summary>How often the small/big map icons are repositioned in Low-End mode (seconds).</summary>
	public static float IconInterval = 0.08f;

	/// <summary>How often the small map camera is rendered in Low-End mode (seconds).</summary>
	public static float SmallCamInterval = 0.12f;

	/// <summary>How often the big map camera is rendered in Low-End mode (seconds).</summary>
	public static float BigCamInterval = 0.05f;

	/// <summary>Scale of the render texture resolution in Low-End mode.</summary>
	public static float RenderScale = 0.5f;

	public static void Refresh()
	{
		LowEnd = ModLoader_Settings.lowEnd_ChkBox != null && ModLoader_Settings.lowEnd_ChkBox.GetValue();
	}

	/// <summary>Shrinks the camera render texture (and disables MSAA on it). Safe to call when there is no RT.</summary>
	public static void ShrinkRenderTexture(Camera cam)
	{
		if (cam == null || cam.targetTexture == null)
		{
			return;
		}
		try
		{
			RenderTexture targetTexture = cam.targetTexture;
			int num = Mathf.Max(64, (int)((float)targetTexture.width * RenderScale));
			int num2 = Mathf.Max(64, (int)((float)targetTexture.height * RenderScale));
			if (num >= targetTexture.width)
			{
				return;
			}
			targetTexture.Release();
			targetTexture.width = num;
			targetTexture.height = num2;
			targetTexture.antiAliasing = 1;
			targetTexture.Create();
		}
		catch (System.Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError("Low-End: could not shrink render texture: " + ex.Message, bold: false);
		}
	}
}
