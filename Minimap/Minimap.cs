using System;
using System.IO;
using MSCLoader;
using UnityEngine;

namespace Minimap;

public class Minimap : Mod
{
	private static string savepath;

	private static bool loaded;

	private static SettingsKeybind toggleMinimap;

	private static SettingsKeybind toggleBigMap;

	public override string ID => "Minimap";

	public override string Name => "Minimap";

	public override string Author => "RedJohn260";

	public override string Version => "1.2.0";

	public override string Description => "A minimap mod. 1.2.0: optimized, WreckMP-safe, Low-End PC mode.";

	public override void ModSetup()
	{
		SetupFunction(Setup.OnMenuLoad, Mod_OnMenuLoad);
		SetupFunction(Setup.OnNewGame, Mod_OnNewGame);
		SetupFunction(Setup.OnLoad, Mod_OnLoad);
		SetupFunction(Setup.OnSave, Mod_OnSave);
		SetupFunction(Setup.Update, Mod_Update);
		SetupFunction(Setup.ModSettings, Mod_Settings);
	}

	private void Mod_Settings()
	{
		Settings.AddHeader("Toggle Map Icons", ModLoader_Settings._settingHeaderColor, false);
		ModLoader_Settings.bus_ChkBox = Settings.AddCheckBox("bus_ChkBox", " Show Bus Icon", value: true, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.busstation_ChkBox = Settings.AddCheckBox("busstation_ChkBox", " Show Bus Stations Icons", value: true, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.greencar_ChkBox = Settings.AddCheckBox("greencar_ChkBox", " Show Green Car Icon", value: true, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.playervh_ChkBox = Settings.AddCheckBox("playervh_ChkBox", " Show Player Vehicle Icons", value: true, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.train_ChkBox = Settings.AddCheckBox("train_ChkBox", " Show Train Icon", value: true, MinimapSettings.ShowChangeReloadMessage);
		Settings.AddHeader("Toggle Job Icons", ModLoader_Settings._settingHeaderColor, false);
		ModLoader_Settings.BaleJob_ChkBox = Settings.AddCheckBox("BaleJob_ChkBox", " Show Bales Job Icon", value: false, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.jokkeold_ChkBox = Settings.AddCheckBox("jokkeold_ChkBox", " Show Drunk Guy Old Place Icon", value: true, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.jokkenew_ChkBox = Settings.AddCheckBox("jokkenew_ChkBox", " Show Drunk Guy New Place Icon", value: false, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.junkcar_ChkBox = Settings.AddCheckBox("junkcar_ChkBox", " Show Junk Car Icons", value: false, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.Sewage_ChkBox = Settings.AddCheckBox("Sewage_ChkBox", " Show Sewage Jobs Icons", value: true, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.Strawberry_ChkBox = Settings.AddCheckBox("Strawberry_ChkBox", " Show Strawberry Job Icon", value: true, MinimapSettings.ShowChangeReloadMessage);
		ModLoader_Settings.WoodGuy_ChkBox = Settings.AddCheckBox("WoodGuy_ChkBox", " Show Wood Delivery Job Icon", value: true, MinimapSettings.ShowChangeReloadMessage);
		Settings.AddHeader("Toggle Dirt Effect Overlay", ModLoader_Settings._settingHeaderColor, false);
		ModLoader_Settings.dirtSmall_ChkBox = Settings.AddCheckBox("dirtSmall_ChkBox", " Toggle Dirt Minimap", value: false, MinimapSettings.MinimapSmallDirtToggle);
		ModLoader_Settings.dirtBig_ChkBox = Settings.AddCheckBox("dirtBig_ChkBox", " Toggle Dirt Big Map", value: false, MinimapSettings.MinimapBigDirtToggle);
		Settings.AddHeader("Miscellaneous Settings", ModLoader_Settings._settingHeaderColor, false);
		ModLoader_Settings.lockMinimapChkBox = Settings.AddCheckBox("lockMinimapChkBox", " Lock Minimap To North");
		ModLoader_Settings.compassChkBox = Settings.AddCheckBox("compassChkBox", " Toggle Minimap Compass", value: true, MinimapSettings.ToggleCompass);
		Settings.AddHeader("Performance", ModLoader_Settings._settingHeaderColor, false);
		ModLoader_Settings.lowEnd_ChkBox = Settings.AddCheckBox("lowEnd_ChkBox", " Low-End PC mode (map renders at lower rate/resolution, big FPS gain)", value: false, MinimapSettings.ShowChangeReloadMessage);
		Settings.AddHeader("Reset Settings", ModLoader_Settings._settingHeaderColor, false);
		Settings.AddText("This button deletes mod save file.");
		Settings.AddText("Warrnig: Mod save file can't be recovered.");
		Settings.AddText("Use it to reset Mod");
		Settings.AddButton("Minimap Reset", SaveRemoveButton);
		Settings.AddHeader("Debug Settings", ModLoader_Settings._settingHeaderColor, false);
		ModLoader_Settings.debug_ChkBox = Settings.AddCheckBox("debug_ChkBox", " Show console debug output");
		Keybind.AddHeader("Toggle Minimap");
		ModLoader_Settings.ToggleMinimapSmall_Keybind = Keybind.Add("EnableMinimapKey2", "Enable/Disable Minimap (default Ctrl+Tab)", KeyCode.Tab, KeyCode.LeftControl);
		Keybind.AddHeader("Toggle Big Map");
		ModLoader_Settings.ToggleMinimapBig_Keybind = Keybind.Add("ShowMapKey2", "ShowMap (default Ctrl+Shift)", KeyCode.LeftShift, KeyCode.LeftControl);
	}

	private void Mod_OnMenuLoad()
	{
		string name = Name;
		string modSettingsFolder = ModLoader.GetModSettingsFolder(this);
		string path = name + ".json";
		savepath = Path.Combine(modSettingsFolder, path);
		loaded = false;
		MSCGameObjectList.Better_Graphics = ModLoader.IsModPresent("Better_Graphics");
		MSCGameObjectList.Better_MSC = ModLoader.IsModPresent("BetterMSC");
	}

	private void Mod_OnNewGame()
	{
		MinimapSaveManager.Remove(this);
	}

	private void Mod_OnLoad()
	{
		loaded = false;
		try
		{
			MinimapPerformance.Refresh();
			MinimapSettings.ResetCache();
			MinimapControllerSmall.mapObjects.Clear();
			MinimapControllerBig.mapObjects.Clear();
			AssetBundleLoading.LoadAssetBundle();
			if (ModLoader_Settings.debug_ChkBox.GetValue())
			{
				ModConsoleRedirect.ConsolePrint(MSCGameObjectList.Better_Graphics ? "Mod Better_Graphics is present." : "Mod Better_Graphics is not present.", ModConsoleRedirect._colorYellow, bold: false);
				ModConsoleRedirect.ConsolePrint(MSCGameObjectList.Better_MSC ? "Mod BetterMSC is present." : "Mod BetterMSC is not present.", ModConsoleRedirect._colorYellow, bold: false);
				if (MinimapPerformance.LowEnd)
				{
					ModConsoleRedirect.ConsolePrint("Low-End PC mode is ON.", ModConsoleRedirect._colorYellow, bold: false);
				}
			}
			MSCGameObjectList.MSCFindGameObjects();
			MinimapSetupScripts.AddScripts();
			MinimapSaveManager.Load(this);
			MinimapSettings.MinimapSmallDirtToggle();
			MinimapSettings.MinimapBigDirtToggle();
			loaded = true;
			ModConsoleRedirect.ConsolePrint("Loaded succesfully.", ModConsoleRedirect._colorGreen, bold: false);
		}
		catch (Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError("Load failed: " + ex.Message, bold: false);
			if (ModLoader_Settings.debug_ChkBox.GetValue())
			{
				ModConsoleRedirect.ConsolePrintError(ex.StackTrace, bold: false);
			}
		}
		try
		{
			MinimapDebug.CheckGameObjectPaths();
		}
		catch (Exception ex2)
		{
			ModConsoleRedirect.ConsolePrintError(ex2.Message, bold: false);
		}
		try
		{
			AssetBundleLoading.UnloadAssetBundle();
		}
		catch (Exception ex3)
		{
			ModConsoleRedirect.ConsolePrintError(ex3.Message, bold: false);
		}
	}

	private void Mod_OnSave()
	{
		if (!loaded)
		{
			return;
		}
		try
		{
			MinimapSaveManager.Save(this);
		}
		catch (Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError(ex.Message, bold: false);
		}
	}

	private void Mod_Update()
	{
		// if the load failed, do not spam NullReferenceException every frame
		if (!loaded)
		{
			return;
		}
		MinimapSettings.UpdateTimedTextures();
		MinimapSettings.HandleMinimapZoomEffect();
		MinimapSettings.HandleKeybindings();
		MinimapSettings.ToggleCompass();
	}

	private static void SaveRemoveButton()
	{
		try
		{
			if (File.Exists(savepath))
			{
				File.Delete(savepath);
				ModConsoleRedirect.ConsolePrint("Savefile found and deleted, mod save file reset.", ModConsoleRedirect._colorYellow, bold: false);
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
