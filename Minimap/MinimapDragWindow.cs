using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Minimap;

public class MinimapDragWindow : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	private Color backgroundColor;

	public RectTransform dragTransform { get; set; }

	public Canvas canvas { get; set; }

	public Image backgroundImage { get; set; }

	public void OnBeginDrag(PointerEventData eventData)
	{
		backgroundColor = backgroundImage.color;
	}

	public void OnDrag(PointerEventData eventData)
	{
		dragTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		backgroundColor.a = 0.4f;
		backgroundImage.color = backgroundColor;
	}
}
