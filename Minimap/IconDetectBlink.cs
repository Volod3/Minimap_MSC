using System.Collections;
using UnityEngine;

namespace Minimap;

public class IconDetectBlink : MonoBehaviour
{
	public GameObject DartObject;

	public GameObject IconObjectSmall;

	public GameObject IconObjectBig;

	public ActiveStatusDetector StatusDetector;

	public float blinkInterval = 0.5f;

	private bool blinking;

	private void Start()
	{
		if (DartObject != null)
		{
			StatusDetector = DartObject.GetComponent<ActiveStatusDetector>();
		}
		if (StatusDetector == null)
		{
			// nothing to follow (object missing, e.g. in multiplayer) - leave the icon permanently visible
			Destroy(this);
			return;
		}
		StartCoroutine(BlinkCoroutine());
	}

	private IEnumerator BlinkCoroutine()
	{
		WaitForSeconds wait = new WaitForSeconds(blinkInterval);
		while (true)
		{
			blinking = !blinking;
			bool active = StatusDetector != null && StatusDetector.IsActive;
			bool visible = !active || blinking;
			if (IconObjectSmall != null)
			{
				IconObjectSmall.SetActive(visible);
			}
			if (IconObjectBig != null)
			{
				IconObjectBig.SetActive(visible);
			}
			yield return wait;
		}
	}
}
