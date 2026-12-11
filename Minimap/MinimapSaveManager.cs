using System;
using System.IO;
using MSCLoader;
using UnityEngine;

namespace Minimap;

public static class MinimapSaveManager
{
	public static string modName = typeof(Minimap).Namespace;

	public static string GetSaveFile(Mod mod)
	{
		string text = typeof(Minimap).Namespace;
		string modSettingsFolder = ModLoader.GetModSettingsFolder(mod);
		string path = text + ".json";
		return Path.Combine(modSettingsFolder, path);
	}

	public static bool IsSaveFileExists(Mod mod)
	{
		return File.Exists(GetSaveFile(mod));
	}

	/// <summary>Anchors the small map to the top-right screen corner (default position).</summary>
	public static void ApplyCornerAnchor(bool resetPosition)
	{
		RectTransform component = AssetBundleLoading.MinimapChild1.GetComponent<RectTransform>();
		if (component == null || component.anchorMin != component.anchorMax)
		{
			return;
		}
		component.anchorMin = new Vector2(1f, 1f);
		component.anchorMax = new Vector2(1f, 1f);
		component.pivot = new Vector2(1f, 1f);
		if (resetPosition)
		{
			component.anchoredPosition = new Vector2(-12f, -12f);
		}
	}

	public static void Save(Mod mod)
	{
		if (AssetBundleLoading.MinimapChild1 == null || AssetBundleLoading.MinimapCanvas == null)
		{
			return;
		}
		MinimapSaveData saveDataClass = new MinimapSaveData
		{
			MinimapSmallPosition = AssetBundleLoading.MinimapChild1.GetComponent<RectTransform>().anchoredPosition,
			MinimapSmallToggleState = AssetBundleLoading.MinimapCanvas.activeSelf,
			CornerAnchored = true
		};
		SaveLoad.SerializeSaveFile(mod, saveDataClass, modName + ".json");
		ModConsoleRedirect.ConsolePrint("Save file saved succesfully.", ModConsoleRedirect._colorGreen, bold: false);
	}

	public static void Load(Mod mod)
	{
		if (IsSaveFileExists(mod))
		{
			MinimapSaveData minimapSaveData = null;
			try
			{
				minimapSaveData = SaveLoad.DeserializeSaveFile<MinimapSaveData>(mod, modName + ".json");
			}
			catch (Exception ex)
			{
				// corrupted save file - fall back to defaults instead of breaking the whole load
				ModConsoleRedirect.ConsolePrintError("Save file is corrupted, using defaults: " + ex.Message, bold: false);
			}
			if (minimapSaveData == null)
			{
				ApplyCornerAnchor(resetPosition: true);
				Save(mod);
				return;
			}
			ApplyCornerAnchor(resetPosition: !minimapSaveData.CornerAnchored);
			if (minimapSaveData.CornerAnchored)
			{
				AssetBundleLoading.MinimapChild1.GetComponent<RectTransform>().anchoredPosition = minimapSaveData.MinimapSmallPosition;
			}
			AssetBundleLoading.MinimapCanvas.SetActive(minimapSaveData.MinimapSmallToggleState);
			ModConsoleRedirect.ConsolePrint("Save file loaded succesfully.", ModConsoleRedirect._colorGreen, bold: false);
			if (ModLoader_Settings.debug_ChkBox.GetValue())
			{
				ModConsoleRedirect.ConsolePrint("Mod save file found.\n Loading values from save file.", ModConsoleRedirect._colorYellow, bold: false);
			}
		}
		else
		{
			if (ModLoader_Settings.debug_ChkBox.GetValue())
			{
				ModConsoleRedirect.ConsolePrint("Mod save file not found.\n Creating a default save file.", ModConsoleRedirect._colorYellow, bold: false);
			}
			ApplyCornerAnchor(resetPosition: true);
			Save(mod);
		}
	}

	public static void Remove(Mod mod)
	{
		try
		{
			if (IsSaveFileExists(mod))
			{
				File.Delete(GetSaveFile(mod));
				if (ModLoader_Settings.debug_ChkBox.GetValue())
				{
					ModConsoleRedirect.ConsolePrint("Savefile found and deleted, mod save file reset.", ModConsoleRedirect._colorYellow, bold: false);
				}
			}
			else
			{
				ModConsoleRedirect.ConsolePrintError("Savefile not found, mod is already reset.", bold: false);
			}
		}
		catch (Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError(ex.Message, bold: false);
		}
	}
}
