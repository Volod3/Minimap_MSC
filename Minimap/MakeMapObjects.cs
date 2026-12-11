using UnityEngine;
using UnityEngine.UI;

namespace Minimap;

public class MakeMapObjects : MonoBehaviour
{
	public Image image;

	public GameObject IconMapGameObject;

	private void Start()
	{
		IconMapGameObject = gameObject;
		AddMapObject();
	}

	public void AddMapObject()
	{
		MinimapControllerSmall.RegisterMapObject(IconMapGameObject, image);
		MinimapControllerBig.RegisterMapObject(IconMapGameObject, image);
	}

	public void OnDestroy()
	{
		MinimapControllerSmall.RemoveMapObject(IconMapGameObject);
		MinimapControllerBig.RemoveMapObject(IconMapGameObject);
	}
}
