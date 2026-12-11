using HutongGames.PlayMaker;
using UnityEngine;

namespace Minimap;

public class MinimapBalesStatus : MonoBehaviour
{
	private FsmBool jobDone;

	private float nextCheck;

	public static bool JobDone { get; private set; }

	public static PlayMakerArrayListProxy PlayMakerArrayListProxy { get; private set; }

	public void Start()
	{
		JobDone = false;
		PlayMakerArrayListProxy = null;
		if (MSCGameObjectList.Farmer == null)
		{
			enabled = false;
			return;
		}
		Transform transform = MSCGameObjectList.Farmer.transform.Find("Job");
		PlayMakerFSM playMakerFSM = ((transform != null) ? transform.GetComponent<PlayMakerFSM>() : null);
		if (playMakerFSM == null)
		{
			enabled = false;
			return;
		}
		jobDone = playMakerFSM.FsmVariables.FindFsmBool("JobDone");
		JobDone = jobDone != null && jobDone.Value;
		FsmGameObject fsmGameObject = playMakerFSM.FsmVariables.FindFsmGameObject("Haybales");
		if (fsmGameObject != null && fsmGameObject.Value != null)
		{
			PlayMakerArrayListProxy = fsmGameObject.Value.GetComponent<PlayMakerArrayListProxy>();
		}
	}

	public void Update()
	{
		if (Time.unscaledTime < nextCheck)
		{
			return;
		}
		nextCheck = Time.unscaledTime + 0.5f;
		JobDone = jobDone != null && jobDone.Value;
	}
}
