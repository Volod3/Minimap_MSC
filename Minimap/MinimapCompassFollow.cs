using UnityEngine;

namespace Minimap;

public class MinimapCompassFollow : MonoBehaviour
{
	private Transform player { get; set; }

	private void Start()
	{
		player = MSCGameObjectList.PLAYER.transform;
	}

	private void Update()
	{
		transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, player.eulerAngles.y);
	}
}
