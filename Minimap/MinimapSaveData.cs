using UnityEngine;

namespace Minimap;

public class MinimapSaveData
{
	public Vector2 MinimapSmallPosition;

	public bool MinimapSmallToggleState;

	// true when the position is relative to the top-right corner anchor (1.2.0+); old saves are reset to the corner
	public bool CornerAnchored;
}
