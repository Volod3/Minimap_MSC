using UnityEngine;

namespace Minimap;

public class MinimapCameraZoom : MonoBehaviour
{
	private static float zoomMax = 2044.3f;

	private static float zoomMin = 400f;

	private static float currentZoom;

	private static float camPosX = 225f;

	private static float camPosY = 46012f;

	private static float camPosZ = 143f;

	private static float speed = 800f;

	public static Camera BigCam { get; set; }

	public static GameObject map { get; set; }

	private void Start()
	{
		BigCam.orthographicSize = zoomMax;
	}

	private void Update()
	{
		// the big map camera lives outside the canvas: do not react to mouse input while the map is closed
		if (map == null || !map.activeInHierarchy)
		{
			return;
		}
		currentZoom = BigCam.orthographicSize;
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis > 0f)
		{
			if (currentZoom > zoomMin)
			{
				currentZoom -= 50f;
				BigCam.orthographicSize = currentZoom;
			}
		}
		else if (axis < 0f)
		{
			if (currentZoom < zoomMax)
			{
				currentZoom = Mathf.Min(currentZoom + 50f, zoomMax);
				BigCam.orthographicSize = currentZoom;
			}
			else
			{
				ResetPos();
			}
		}
		if (Input.GetMouseButton(0) && currentZoom < zoomMax)
		{
			float x = Input.GetAxisRaw("Mouse X");
			float y = Input.GetAxisRaw("Mouse Y");
			if (x != 0f || y != 0f)
			{
				BigCam.transform.position += new Vector3(x * Time.deltaTime * speed, 0f, y * Time.deltaTime * speed);
			}
		}
	}

	public static void ResetPos()
	{
		BigCam.orthographicSize = zoomMax;
		BigCam.transform.position = new Vector3(camPosX, camPosY, camPosZ);
	}
}
