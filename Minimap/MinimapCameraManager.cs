using UnityEngine;

namespace Minimap;

/// <summary>
/// Renders the map cameras only while their map is visible.
/// The original mod kept both cameras (small + big map) rendering every frame, even with the map hidden.
/// In Low-End mode the cameras are rendered manually at a lower rate.
/// </summary>
public class MinimapCameraManager : MonoBehaviour
{
	private Camera small;

	private Camera big;

	private float nextSmall;

	private float nextBig;

	private bool lowEnd;

	private void Start()
	{
		small = AssetBundleLoading.MinimapCameraComponent;
		big = AssetBundleLoading.BigMapCameraComponent;
		lowEnd = MinimapPerformance.LowEnd;
		if (lowEnd)
		{
			MinimapPerformance.ShrinkRenderTexture(small);
			MinimapPerformance.ShrinkRenderTexture(big);
		}
	}

	private void Update()
	{
		bool flag = AssetBundleLoading.MinimapCanvas != null && AssetBundleLoading.MinimapCanvas.activeInHierarchy;
		bool flag2 = AssetBundleLoading.BigMapCanvas != null && AssetBundleLoading.BigMapCanvas.activeInHierarchy;
		UpdateCamera(small, flag, MinimapPerformance.SmallCamInterval, ref nextSmall);
		UpdateCamera(big, flag2, MinimapPerformance.BigCamInterval, ref nextBig);
	}

	private void UpdateCamera(Camera cam, bool visible, float interval, ref float next)
	{
		if (cam == null)
		{
			return;
		}
		if (!visible)
		{
			if (cam.enabled)
			{
				cam.enabled = false;
			}
			return;
		}
		if (!lowEnd)
		{
			if (!cam.enabled)
			{
				cam.enabled = true;
			}
			return;
		}
		// Low-End: camera is disabled and rendered by hand a few times per second
		if (cam.enabled)
		{
			cam.enabled = false;
		}
		if (Time.unscaledTime >= next)
		{
			next = Time.unscaledTime + interval;
			cam.Render();
		}
	}

	private void OnDestroy()
	{
		if (small != null)
		{
			small.enabled = true;
		}
		if (big != null)
		{
			big.enabled = true;
		}
	}
}
