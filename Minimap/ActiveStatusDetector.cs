using UnityEngine;

namespace Minimap;

/// <summary>
/// Tells whether the (dart board) job object is active.
/// Old version updated a field in Update(), but Update() does not run on inactive objects,
/// so the value got stuck on "true" and the icon blinked forever. A property fixes this and needs no per-frame work.
/// </summary>
public class ActiveStatusDetector : MonoBehaviour
{
	public bool IsActive => gameObject.activeInHierarchy;
}
