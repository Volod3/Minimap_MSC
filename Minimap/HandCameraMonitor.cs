using UnityEngine;

namespace Minimap;

public class HandCameraMonitor : MonoBehaviour
{
	public delegate void HandCameraChangedDelegate(bool value);

	private bool myBool;

	public bool IsActive
	{
		get
		{
			return myBool;
		}
		set
		{
			if (myBool != value)
			{
				myBool = value;
				OnHandCameraChanged?.Invoke(myBool);
			}
		}
	}

	public event HandCameraChangedDelegate OnHandCameraChanged;
}
