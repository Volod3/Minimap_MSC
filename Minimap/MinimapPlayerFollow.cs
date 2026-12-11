using UnityEngine;

namespace Minimap;

public class MinimapPlayerFollow : MonoBehaviour
{
	public Transform player { get; set; }

	private void Update()
	{
		transform.position = new Vector3(player.position.x, transform.position.y, player.position.z);
		if (!ModLoader_Settings.lockMinimapChkBox.GetValue())
		{
			transform.eulerAngles = new Vector3(transform.eulerAngles.x, player.eulerAngles.y, transform.eulerAngles.z);
		}
		else
		{
			transform.eulerAngles = new Vector3(transform.eulerAngles.x, 0f, transform.eulerAngles.z);
		}
	}
}
