using HutongGames.PlayMaker;
using UnityEngine;

namespace Minimap;

public class MinimapJunkCarStatus : MonoBehaviour
{
	private FsmBool[] delivered = new FsmBool[4];

	private float nextCheck;

	public static bool JunkCar1Delivered { get; private set; }

	public static bool JunkCar2Delivered { get; private set; }

	public static bool JunkCar3Delivered { get; private set; }

	public static bool JunkCar4Delivered { get; private set; }

	public void Start()
	{
		if (MSCGameObjectList.Fleetari == null)
		{
			enabled = false;
			return;
		}
		Transform transform = MSCGameObjectList.Fleetari.transform.Find("JunkYardJob");
		PlayMakerFSM playMakerFSM = ((transform != null) ? transform.GetComponent<PlayMakerFSM>() : null);
		if (playMakerFSM == null)
		{
			enabled = false;
			return;
		}
		for (int i = 0; i < 4; i++)
		{
			delivered[i] = playMakerFSM.FsmVariables.GetFsmBool("JunkCar" + (i + 1) + "Delivered");
		}
	}

	public void Update()
	{
		// the state changes very rarely, 2 checks per second are plenty (FSM variables are cached once)
		if (Time.unscaledTime < nextCheck)
		{
			return;
		}
		nextCheck = Time.unscaledTime + 0.5f;
		JunkCar1Delivered = delivered[0] != null && delivered[0].Value;
		JunkCar2Delivered = delivered[1] != null && delivered[1].Value;
		JunkCar3Delivered = delivered[2] != null && delivered[2].Value;
		JunkCar4Delivered = delivered[3] != null && delivered[3].Value;
	}
}
