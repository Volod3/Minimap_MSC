using UnityEngine;

namespace Minimap;

public class HandCameraController : MonoBehaviour
{
	private HandCameraMonitor camera_monitor;

	private void Start()
	{
		camera_monitor = MSCGameObjectList.PLAYER.AddComponent<HandCameraMonitor>();
		camera_monitor.OnHandCameraChanged += OnHandCameraChanged;
	}

	private void OnHandCameraChanged(bool value)
	{
		if (value)
		{
			if (AssetBundleLoading.MinimapCanvas.activeInHierarchy)
			{
				AssetBundleLoading.MinimapCanvas.SetActive(value: false);
			}
		}
		else if (!AssetBundleLoading.MinimapCanvas.activeInHierarchy)
		{
			AssetBundleLoading.MinimapCanvas.SetActive(value: true);
		}
	}

	private void Update()
	{
		if (MSCGameObjectList.HandCamera == null)
		{
			enabled = false;
			return;
		}
		camera_monitor.IsActive = MSCGameObjectList.HandCamera.activeInHierarchy;
	}
}
