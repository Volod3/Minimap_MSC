using UnityEngine;

namespace Minimap;

public static class MinimapSetupScripts
{
	public static MinimapControllerSmall MinimapControllerSmall { get; set; }

	public static MinimapControllerBig MinimapControllerBig { get; set; }

	public static MinimapCameraZoom MinimapCameraZoom { get; set; }

	public static MinimapDragWindow MinimapDragWindow { get; set; }

	public static MinimapPlayerFollow MinimapPlayerFollow { get; set; }

	public static MinimapJunkCarStatus MinimapJunkCarStatus { get; set; }

	public static MinimapIconController MinimapIconController { get; set; }

	public static MinimapBalesStatus MinimapBalesStatus { get; set; }

	public static MinimapCompassFollow MinimapCompassFollow { get; set; }

	public static HandCameraController HandCameraController { get; set; }

	public static MinimapCameraManager MinimapCameraManager { get; set; }

	public static void AddScripts()
	{
		MinimapControllerSmall = AssetBundleLoading.MinimapRenderer.AddComponent<MinimapControllerSmall>();
		MinimapControllerBig = AssetBundleLoading.BigMapRenderer.AddComponent<MinimapControllerBig>();
		MinimapCameraZoom = AssetBundleLoading.BigMapCam.AddComponent<MinimapCameraZoom>();
		MinimapDragWindow = AssetBundleLoading.MinimapChild1.AddComponent<MinimapDragWindow>();
		MinimapPlayerFollow = AssetBundleLoading.MinimapCam.AddComponent<MinimapPlayerFollow>();
		MinimapJunkCarStatus = AssetBundleLoading.MinimapMod.AddComponent<MinimapJunkCarStatus>();
		MinimapBalesStatus = AssetBundleLoading.MinimapMod.AddComponent<MinimapBalesStatus>();
		MinimapControllerSmall.mapCamera = AssetBundleLoading.MinimapCameraComponent;
		MinimapControllerSmall.playerPos = MSCGameObjectList.PLAYER.transform;
		MinimapControllerBig.mapCamera = AssetBundleLoading.BigMapCameraComponent;
		MinimapControllerBig.playerPos = MSCGameObjectList.PLAYER.transform;
		MinimapCameraZoom.BigCam = AssetBundleLoading.BigMapCameraComponent;
		MinimapCameraZoom.map = AssetBundleLoading.BigMapCanvas;
		MinimapDragWindow.backgroundImage = AssetBundleLoading.MinimapChild1Image;
		MinimapDragWindow.canvas = AssetBundleLoading.MinimapCanvas.GetComponent<Canvas>();
		MinimapDragWindow.dragTransform = AssetBundleLoading.MinimapChild1.GetComponent<RectTransform>();
		MinimapPlayerFollow.player = MSCGameObjectList.PLAYER.transform;
		MinimapIconController = AssetBundleLoading.MinimapMod.AddComponent<MinimapIconController>();
		MinimapCompassFollow = AssetBundleLoading.CompassArrow.AddComponent<MinimapCompassFollow>();
		HandCameraController = MSCGameObjectList.PLAYER.AddComponent<HandCameraController>();
		MinimapCameraManager = AssetBundleLoading.MinimapMod.AddComponent<MinimapCameraManager>();
	}
}
