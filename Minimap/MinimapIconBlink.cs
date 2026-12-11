using System;
using UnityEngine;

namespace Minimap;

public class MinimapIconBlink : MonoBehaviour
{
	private GameObject JOBS;

	private GameObject Shit1;

	private GameObject Shit2;

	private GameObject Shit3;

	private GameObject Shit4;

	private GameObject Shit5;

	private GameObject Wood1;

	private GameObject BoozeJob;

	private GameObject GrandmaFood;

	private GameObject GrandmaFish;

	private GameObject Haybale;

	private GameObject Combine;

	private void Start()
	{
		try
		{
			GameObject gameObject2 = GameObject.Find("YARD");
			Transform transform = ((gameObject2 != null) ? gameObject2.transform.Find("Building/LIVINGROOM/LOD_livingroom/MAP/Darts") : null);
			GameObject gameObject = ((transform != null) ? transform.gameObject : null);
			if (gameObject == null)
			{
				ModConsoleRedirect.ConsolePrint("Darts board (job indicators) not found - job icons will not blink.", ModConsoleRedirect._colorYellow, bold: false);
				return;
			}
			Shit1 = FindChildGameObject(gameObject, "Shit1");
			Shit2 = FindChildGameObject(gameObject, "Shit2");
			Shit3 = FindChildGameObject(gameObject, "Shit3");
			Shit4 = FindChildGameObject(gameObject, "Shit4");
			Shit5 = FindChildGameObject(gameObject, "Shit5");
			Wood1 = FindChildGameObject(gameObject, "Wood1");
			BoozeJob = FindChildGameObject(gameObject, "BoozeJob");
			GrandmaFood = FindChildGameObject(gameObject, "GrandmaFood");
			GrandmaFish = FindChildGameObject(gameObject, "GrandmaFish");
			Haybale = FindChildGameObject(gameObject, "Haybale");
			Combine = FindChildGameObject(gameObject, "Combine");
			SetupBlinkIconsForJobs();
			AddDetectorScriptToDart();
		}
		catch (Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError("Blink setup failed: " + ex.Message, bold: false);
		}
	}

	private void SetupBlinkIconsForJobs()
	{
		JOBS = GameObject.Find("JOBS");
		if (JOBS == null)
		{
			return;
		}
		bool value = ModLoader_Settings.Sewage_ChkBox.GetValue();
		bool value2 = ModLoader_Settings.WoodGuy_ChkBox.GetValue();
		bool flag = ModLoader_Settings.jokkeold_ChkBox.GetValue() || ModLoader_Settings.jokkenew_ChkBox.GetValue();
		foreach (Transform item in JOBS.transform)
		{
			foreach (Transform item2 in item)
			{
				string name = item2.gameObject.name;
				if (!name.Contains("IconHolder"))
				{
					continue;
				}
				if (value)
				{
					if (name.Contains("ShitIconHolder1"))
					{
						AddBlinkIcons(item2.gameObject, Shit1);
					}
					else if (name.Contains("ShitIconHolder2"))
					{
						AddBlinkIcons(item2.gameObject, Shit2);
					}
					else if (name.Contains("ShitIconHolder3"))
					{
						AddBlinkIcons(item2.gameObject, Shit3);
					}
					else if (name.Contains("ShitIconHolder4"))
					{
						AddBlinkIcons(item2.gameObject, Shit4);
					}
					else if (name.Contains("ShitIconHolder5"))
					{
						AddBlinkIcons(item2.gameObject, Shit5);
					}
				}
				if (value2 && name.Contains("WoodGuyIconHolder"))
				{
					AddBlinkIcons(item2.gameObject, Wood1);
				}
				if (flag && name.Contains("JokkeIconHolder"))
				{
					AddBlinkIcons(item2.gameObject, BoozeJob);
				}
			}
		}
	}

	private void AddBlinkIcons(GameObject parent, GameObject dartObject)
	{
		MinimapIcon component = parent.GetComponent<MinimapIcon>();
		if (component == null || dartObject == null)
		{
			return;
		}
		IconDetectBlink iconDetectBlink = parent.AddComponent<IconDetectBlink>();
		iconDetectBlink.IconObjectSmall = component.SmallIcon;
		iconDetectBlink.IconObjectBig = component.BigIcon;
		iconDetectBlink.DartObject = dartObject;
	}

	private void AddDetectorScriptToDart()
	{
		GameObject[] array = new GameObject[11]
		{
			Shit1, Shit2, Shit3, Shit4, Shit5, Wood1, BoozeJob, GrandmaFood, GrandmaFish, Haybale,
			Combine
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i].GetComponent<ActiveStatusDetector>() == null)
			{
				array[i].AddComponent<ActiveStatusDetector>();
			}
		}
	}

	private GameObject FindChildGameObject(GameObject parent, string childName)
	{
		Transform transform = parent.transform.Find(childName);
		if (transform != null)
		{
			return transform.gameObject;
		}
		ModConsoleRedirect.ConsolePrint("Child GameObject '" + childName + "' not found under parent '" + parent.name + "'.", ModConsoleRedirect._colorYellow, bold: false);
		return null;
	}
}
