using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Minimap;

public class MinimapIconController : MonoBehaviour
{
	public void Start()
	{
		try
		{
			SetupIcons();
		}
		catch (Exception ex)
		{
			ModConsoleRedirect.ConsolePrintError("Icons setup failed: " + ex.Message, bold: false);
		}
		AddBlink();
	}

	/// <summary>Adds a map icon; missing objects (e.g. in WreckMP) are skipped instead of throwing.</summary>
	private void Add(string holderName, GameObject parent, GameObject iconPrefab)
	{
		if (parent == null || iconPrefab == null)
		{
			return;
		}
		Image component = iconPrefab.GetComponent<Image>();
		if (component == null)
		{
			return;
		}
		AddIconNow(SetupIconHolder(holderName, parent), component);
	}

	private static void AddIconNow(GameObject holder, Image icon)
	{
		MakeMapObjects makeMapObjects = holder.AddComponent<MakeMapObjects>();
		makeMapObjects.image = icon;
	}

	public void SetupIcons()
	{
		if (ModLoader_Settings.WoodGuy_ChkBox.GetValue())
		{
			Add("WoodGuyIconHolder", MSCGameObjectList.WoodGuy, AssetBundleLoading.WoodGuyIcon);
		}
		if (ModLoader_Settings.Strawberry_ChkBox.GetValue())
		{
			Add("StrawberryIconHolder", MSCGameObjectList.Strawberry, AssetBundleLoading.StrawberryIcon);
		}
		if (ModLoader_Settings.BaleJob_ChkBox.GetValue() && !MinimapBalesStatus.JobDone && MinimapBalesStatus.PlayMakerArrayListProxy != null)
		{
			IEnumerator enumerator = MinimapBalesStatus.PlayMakerArrayListProxy._arrayList.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					Add("BaleIconHolder", enumerator.Current as GameObject, AssetBundleLoading.BaleIcon);
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}
		if (ModLoader_Settings.Sewage_ChkBox.GetValue())
		{
			Add("ShitIconHolder1", MSCGameObjectList.ShitHouse1, AssetBundleLoading.ShitIcon);
			Add("ShitIconHolder2", MSCGameObjectList.ShitHouse2, AssetBundleLoading.ShitIcon);
			Add("ShitIconHolder3", MSCGameObjectList.ShitHouse3, AssetBundleLoading.ShitIcon);
			Add("ShitIconHolder4", MSCGameObjectList.ShitHouse4, AssetBundleLoading.ShitIcon);
			Add("ShitIconHolder5", MSCGameObjectList.ShitHouse5, AssetBundleLoading.ShitIcon);
		}
		if (ModLoader_Settings.busstation_ChkBox.GetValue())
		{
			Add("BusStopIconHolder", MSCGameObjectList.BusStop1, AssetBundleLoading.BusStopIcon);
			Add("BusStopIconHolder", MSCGameObjectList.BusStop2, AssetBundleLoading.BusStopIcon);
			Add("BusStopIconHolder", MSCGameObjectList.BusStop3, AssetBundleLoading.BusStopIcon);
			Add("BusStopIconHolder", MSCGameObjectList.BusStop4, AssetBundleLoading.BusStopIcon);
			Add("BusStopIconHolder", MSCGameObjectList.BusStop5, AssetBundleLoading.BusStopIcon);
			Add("BusStopIconHolder", MSCGameObjectList.BusStop6, AssetBundleLoading.BusStopIcon);
		}
		if (ModLoader_Settings.junkcar_ChkBox.GetValue())
		{
			if (!MinimapJunkCarStatus.JunkCar1Delivered)
			{
				Add("JunkCarIconHolder1", MSCGameObjectList.JunkCar1, AssetBundleLoading.JunkCarIcon);
			}
			if (!MinimapJunkCarStatus.JunkCar2Delivered)
			{
				Add("JunkCarIconHolder2", MSCGameObjectList.JunkCar2, AssetBundleLoading.JunkCarIcon);
			}
			if (!MinimapJunkCarStatus.JunkCar3Delivered)
			{
				Add("JunkCarIconHolder3", MSCGameObjectList.JunkCar3, AssetBundleLoading.JunkCarIcon);
			}
			if (!MinimapJunkCarStatus.JunkCar4Delivered)
			{
				Add("JunkCarIconHolder4", MSCGameObjectList.JunkCar4, AssetBundleLoading.JunkCarIcon);
			}
		}
		Add("InspectionIconHolder", MSCGameObjectList.Inspection, AssetBundleLoading.InspectionIcon);
		Add("PoopDisposalIconHolder", MSCGameObjectList.PoopDisposal, AssetBundleLoading.PoopDisposalIcon);
		Add("StoreIconHolder", MSCGameObjectList.STORE, AssetBundleLoading.TeimoIcon);
		Add("AirStripIconHolder", MSCGameObjectList.AirStrip, AssetBundleLoading.AirStripIcon);
		Add("CabinIconHolder", MSCGameObjectList.Cabin, AssetBundleLoading.CabinIcon);
		Add("ChurchIconHolder", MSCGameObjectList.Church, AssetBundleLoading.ChurchIcon);
		Add("DanceHallIconHolder", MSCGameObjectList.DanceHall, AssetBundleLoading.DanceHallIcon);
		Add("DumpIconHolder", MSCGameObjectList.Dump, AssetBundleLoading.DumpIcon);
		Add("FarmerIconHolder", MSCGameObjectList.Farmer, AssetBundleLoading.FarmerIcon);
		Add("FleetariIconHolder", MSCGameObjectList.Fleetari, AssetBundleLoading.FleetariIcon);
		Add("GrandmaIconHolder", MSCGameObjectList.Grandma, AssetBundleLoading.GrandmaIcon);
		Add("HomeIconHolder", MSCGameObjectList.Home, AssetBundleLoading.HomeIcon);
		Add("MansionIconHolder", MSCGameObjectList.Mansion, AssetBundleLoading.MansionIcon);
		Add("PigmanIconHolder", MSCGameObjectList.Pigman, AssetBundleLoading.PigmanIcon);
		Add("BoatGuyIconHolder", MSCGameObjectList.BoatGuy, AssetBundleLoading.BoatGuyIcon);
		if (ModLoader_Settings.jokkeold_ChkBox.GetValue())
		{
			Add("JokkeIconHolder", MSCGameObjectList.JokkeOld, AssetBundleLoading.JokkeIcon);
		}
		if (ModLoader_Settings.jokkenew_ChkBox.GetValue())
		{
			Add("JokkeIconHolder", MSCGameObjectList.JokkeNew, AssetBundleLoading.JokkeIcon);
		}
		if (ModLoader_Settings.greencar_ChkBox.GetValue())
		{
			Add("GreenCarIconHolder", MSCGameObjectList.GreenCar, AssetBundleLoading.GreenCarIcon);
		}
		if (ModLoader_Settings.bus_ChkBox.GetValue())
		{
			Add("BusIconHolder", MSCGameObjectList.Bus, AssetBundleLoading.BusIcon);
		}
		if (ModLoader_Settings.train_ChkBox.GetValue())
		{
			Add("TrainIconHolder", MSCGameObjectList.Train, AssetBundleLoading.TrainIcon);
		}
		if (ModLoader_Settings.playervh_ChkBox.GetValue())
		{
			Add("FerndaleIconHolder", MSCGameObjectList.Ferndale, AssetBundleLoading.FerndaleIcon);
			Add("HayosikoIconHolder", MSCGameObjectList.Hayosiko, AssetBundleLoading.HayoskioIcon);
			Add("KekmetTrailerIconHolder", MSCGameObjectList.KekmetTrailer, AssetBundleLoading.KekmetTrailerIcon);
			Add("KekmetIconHolder", MSCGameObjectList.Kekmet, AssetBundleLoading.KekmetIcon);
			Add("JonnezIconHolder", MSCGameObjectList.Jonnez, AssetBundleLoading.JonnezIcon);
			Add("RusckoIconHolder", MSCGameObjectList.Ruscko, AssetBundleLoading.RusckoIcon);
			Add("GifuIconHolder", MSCGameObjectList.Gifu, AssetBundleLoading.GifuIcon);
			Add("BoatIconHolder", MSCGameObjectList.Boat, AssetBundleLoading.BoatIcon);
			Add("SatsumaIconHolder", MSCGameObjectList.Satsuma, AssetBundleLoading.SatsumaIcon);
		}
		Add("PlayerIconHolder", MSCGameObjectList.PLAYER, AssetBundleLoading.PlayerIcon);
	}

	private void AddBlink()
	{
		GameObject minimapRenderer = AssetBundleLoading.MinimapRenderer;
		if (minimapRenderer != null)
		{
			minimapRenderer.AddComponent<MinimapIconBlink>();
		}
	}

	public GameObject SetupIconHolder(string gameObjectName, GameObject parentGameObject)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = gameObjectName;
		gameObject.layer = 31;
		gameObject.transform.SetParent(parentGameObject.transform, worldPositionStays: false);
		return gameObject;
	}

	public IEnumerator AddIcon(GameObject gameObject, Image Icon)
	{
		AddIconNow(gameObject, Icon);
		yield return null;
	}

	public IEnumerator RemoveIcon(GameObject parent, string destroy_object)
	{
		Transform transform = ((parent != null) ? parent.transform.Find(destroy_object) : null);
		if (transform != null)
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		yield return null;
	}
}
