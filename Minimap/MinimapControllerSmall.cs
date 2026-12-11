using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Minimap;

public class MinimapControllerSmall : MonoBehaviour
{
	public Transform playerPos;

	public Camera mapCamera;

	public static List<MinimapObjectsSmall> mapObjects = new List<MinimapObjectsSmall>();

	public static MinimapIcon Icons;

	private RectTransform rectTransform;

	private readonly Vector3[] corners = new Vector3[4];

	private float nextDraw;

	public static void RegisterMapObject(GameObject o, Image i)
	{
		Image image = Object.Instantiate(i);
		mapObjects.Add(new MinimapObjectsSmall
		{
			Owner = o,
			Icon = image
		});
		Icons = o.gameObject.AddComponent<MinimapIcon>();
		Icons.SmallIcon = image.gameObject;
	}

	public static void RemoveMapObject(GameObject o)
	{
		for (int num = mapObjects.Count - 1; num >= 0; num--)
		{
			if (mapObjects[num].Owner == o)
			{
				// destroy the whole icon object, not only the Image component (old code leaked it)
				if (mapObjects[num].Icon != null)
				{
					Object.Destroy(mapObjects[num].Icon.gameObject);
				}
				mapObjects.RemoveAt(num);
			}
		}
	}

	private void DrawMapIcons()
	{
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		if (rectTransform == null || mapCamera == null)
		{
			return;
		}
		rectTransform.GetWorldCorners(corners);
		Rect rect = RectTransformToScreenSpace(rectTransform);
		for (int i = mapObjects.Count - 1; i >= 0; i--)
		{
			MinimapObjectsSmall minimapObjectsSmall = mapObjects[i];
			if (minimapObjectsSmall.Owner == null || minimapObjectsSmall.Icon == null)
			{
				if (minimapObjectsSmall.Icon != null)
				{
					Object.Destroy(minimapObjectsSmall.Icon.gameObject);
				}
				mapObjects.RemoveAt(i);
				continue;
			}
			if (!minimapObjectsSmall.Parented)
			{
				minimapObjectsSmall.Icon.transform.SetParent(transform);
				minimapObjectsSmall.Parented = true;
			}
			Vector3 position = mapCamera.WorldToViewportPoint(minimapObjectsSmall.Owner.transform.position);
			position.x = Mathf.Clamp(position.x * rect.width + corners[0].x, corners[0].x, corners[2].x);
			position.y = Mathf.Clamp(position.y * rect.height + corners[0].y, corners[0].y, corners[1].y);
			position.z = 0f;
			minimapObjectsSmall.Icon.transform.position = position;
		}
	}

	public static Rect RectTransformToScreenSpace(RectTransform transform)
	{
		Vector2 vector = Vector2.Scale(transform.rect.size, transform.lossyScale);
		float left = transform.position.x + transform.anchoredPosition.x;
		float top = (float)Screen.height - transform.position.y - transform.anchoredPosition.y;
		return new Rect(left, top, vector.x, vector.y);
	}

	private void Update()
	{
		// Low-End mode: icons are repositioned ~12 times per second instead of every frame
		if (MinimapPerformance.LowEnd)
		{
			if (Time.unscaledTime < nextDraw)
			{
				return;
			}
			nextDraw = Time.unscaledTime + MinimapPerformance.IconInterval;
		}
		DrawMapIcons();
	}
}
