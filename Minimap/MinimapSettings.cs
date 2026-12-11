using System;
using HutongGames.PlayMaker;
using MSCLoader;
using UnityEngine;

namespace Minimap;

public static class MinimapSettings
{
	private static bool IsMapLegendOpen;

	private static FsmBool nightVar;

	private static float nextTimeCheck;

	private static int lastNight = -1;

	private static int lastCompass = -1;

	public static bool CheckIfNight()
	{
		if (nightVar == null)
		{
			if (MSCGameObjectList.Clock == null)
			{
				return false;
			}
			nightVar = MSCGameObjectList.Clock.FsmVariables.GetFsmBool("Night");
		}
		return nightVar != null && nightVar.Value;
	}

	public static float GetPlayerSpeed()
	{
		return (MSCGameObjectList.PlayerSpeed != null) ? MSCGameObjectList.PlayerSpeed.Value : 0f;
	}

	/// <summary>Resets cached values (called on every game load).</summary>
	public static void ResetCache()
	{
		nightVar = null;
		nextTimeCheck = 0f;
		lastNight = -1;
		lastCompass = -1;
		IsMapLegendOpen = false;
	}

	public static void UpdateTimedTextures()
	{
		// day/night changes rarely - checking once per second is enough
		if (Time.unscaledTime < nextTimeCheck)
		{
			return;
		}
		nextTimeCheck = Time.unscaledTime + 1f;
		int num = (CheckIfNight() ? 1 : 0);
		if (num == lastNight)
		{
			return;
		}
		lastNight = num;
		AssetBundleLoading.MinimapPlane.SetActive(num == 0);
		AssetBundleLoading.MinimapPlaneNight.SetActive(num == 1);
	}

	public static void HandleMinimapZoomEffect()
	{
		if (!AssetBundleLoading.MinimapCanvas.activeInHierarchy)
		{
			return;
		}
		float orthographicSize = AssetBundleLoading.MinimapCameraComponent.orthographicSize;
		if (orthographicSize >= 150f && orthographicSize <= 700f)
		{
			float playerSpeed = GetPlayerSpeed();
			if (playerSpeed > 25f)
			{
				AssetBundleLoading.MinimapCameraComponent.orthographicSize = Mathf.Lerp(orthographicSize, 700f, (playerSpeed - 25f) * 0.0001f);
			}
			else
			{
				AssetBundleLoading.MinimapCameraComponent.orthographicSize = Mathf.Lerp(orthographicSize, 150f, (25f - playerSpeed) * 0.0005f);
			}
		}
	}

	public static void HandleKeybindings()
	{
		if (ModLoader_Settings.ToggleMinimapBig_Keybind.GetKeybindDown())
		{
			if (!AssetBundleLoading.BigMapCanvas.activeSelf)
			{
				AssetBundleLoading.BigMapCanvas.SetActive(value: true);
				MinimapCameraZoom.ResetPos();
				FsmVariables.GlobalVariables.FindFsmBool("PlayerInMenu").Value = true;
			}
			else
			{
				AssetBundleLoading.BigMapCanvas.SetActive(value: false);
				MinimapCameraZoom.ResetPos();
				FsmVariables.GlobalVariables.FindFsmBool("PlayerInMenu").Value = false;
			}
		}
		else if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (AssetBundleLoading.BigMapCanvas.activeSelf)
			{
				AssetBundleLoading.BigMapCanvas.SetActive(value: false);
				MinimapCameraZoom.ResetPos();
				FsmVariables.GlobalVariables.FindFsmBool("PlayerInMenu").Value = false;
			}
		}
		else if (ModLoader_Settings.ToggleMinimapSmall_Keybind.GetKeybindDown())
		{
			if (!AssetBundleLoading.MinimapCanvas.activeSelf)
			{
				AssetBundleLoading.MinimapCanvas.SetActive(value: true);
			}
			else
			{
				AssetBundleLoading.MinimapCanvas.SetActive(value: false);
			}
		}
	}

	public static void CloseButtonAction()
	{
		if (AssetBundleLoading.BigMapCanvas.activeSelf)
		{
			AssetBundleLoading.BigMapCanvas.SetActive(value: false);
			MinimapCameraZoom.ResetPos();
			FsmVariables.GlobalVariables.FindFsmBool("PlayerInMenu").Value = false;
		}
	}

	public static void MapLegendButtonAction()
	{
		if (AssetBundleLoading.BigMapCanvas.activeSelf)
		{
			IsMapLegendOpen = !IsMapLegendOpen;
			AssetBundleLoading.MapLegendCanvas.SetActive(IsMapLegendOpen);
		}
	}

	public static void MinimapSmallDirtToggle()
	{
		if (ModLoader.CurrentScene != CurrentScene.Game)
		{
			return;
		}
		try
		{
			if (ModLoader_Settings.dirtSmall_ChkBox.GetValue())
			{
				GameObject[] minimapSmallDirt = AssetBundleLoading.MinimapSmallDirt;
				foreach (GameObject gameObject in minimapSmallDirt)
				{
					gameObject.SetActive(value: true);
					if (ModLoader_Settings.debug_ChkBox.GetValue())
					{
						ModConsoleRedirect.ConsolePrint($"Dirt effect small value: {gameObject.activeSelf}", ModConsoleRedirect._colorYellow, bold: false);
					}
				}
				return;
			}
			GameObject[] minimapSmallDirt2 = AssetBundleLoading.MinimapSmallDirt;
			foreach (GameObject gameObject2 in minimapSmallDirt2)
			{
				gameObject2.SetActive(value: false);
				if (ModLoader_Settings.debug_ChkBox.GetValue())
				{
					ModConsoleRedirect.ConsolePrint($"Dirt effect small value: {gameObject2.activeSelf}", ModConsoleRedirect._colorYellow, bold: false);
				}
			}
		}
		catch (Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError(ex.Message, bold: false);
		}
	}

	public static void ToggleCompass()
	{
		if (ModLoader.CurrentScene != CurrentScene.Game || AssetBundleLoading.Compass == null)
		{
			return;
		}
		int num = (ModLoader_Settings.compassChkBox.GetValue() ? 1 : 0);
		if (num != lastCompass)
		{
			lastCompass = num;
			AssetBundleLoading.Compass.SetActive(num == 1);
		}
	}

	public static void MinimapBigDirtToggle()
	{
		if (ModLoader.CurrentScene != CurrentScene.Game)
		{
			return;
		}
		try
		{
			if (ModLoader_Settings.dirtBig_ChkBox.GetValue())
			{
				GameObject[] minimapBigDirt = AssetBundleLoading.MinimapBigDirt;
				foreach (GameObject gameObject in minimapBigDirt)
				{
					gameObject.SetActive(value: true);
					if (ModLoader_Settings.debug_ChkBox.GetValue())
					{
						ModConsoleRedirect.ConsolePrint($"Dirt effect small value: {gameObject.activeSelf}", ModConsoleRedirect._colorYellow, bold: false);
					}
				}
				return;
			}
			GameObject[] minimapBigDirt2 = AssetBundleLoading.MinimapBigDirt;
			foreach (GameObject gameObject2 in minimapBigDirt2)
			{
				gameObject2.SetActive(value: false);
				if (ModLoader_Settings.debug_ChkBox.GetValue())
				{
					ModConsoleRedirect.ConsolePrint($"Dirt effect big value: {gameObject2.activeSelf}", ModConsoleRedirect._colorYellow, bold: false);
				}
			}
		}
		catch (Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError(ex.Message, bold: false);
		}
	}

	public static void ShowChangeReloadMessage()
	{
		if (ModLoader.CurrentScene == CurrentScene.Game)
		{
			MsgBoxBtn msgBoxBtn = ModUI.CreateMessageBoxBtn("Ok");
			MsgBoxBtn[] buttons = new MsgBoxBtn[1] { msgBoxBtn };
			ModUI.ShowCustomMessage("To apply the changes, please reload the save game.", "Minimap Mod", buttons);
		}
	}
}
