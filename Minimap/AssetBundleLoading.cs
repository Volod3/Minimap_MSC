using MSCLoader;
using UnityEngine;
using UnityEngine.UI;

namespace Minimap;

public static class AssetBundleLoading
{
	public static string ABVersionClean = "Minimap.Assets.minimap.unity3d";

	public static string ABVersionDirty = "Minimap.Assets.minimap_dirty.unity3d";

	public static GameObject[] MinimapSmallDirt;

	public static GameObject[] MinimapBigDirt;

	public static AssetBundle minimapAB { get; set; }

	public static GameObject PlayerIcon { get; set; }

	public static GameObject TeimoIcon { get; set; }

	public static GameObject WoodGuyIcon { get; set; }

	public static GameObject AirStripIcon { get; set; }

	public static GameObject BusIcon { get; set; }

	public static GameObject BusStopIcon { get; set; }

	public static GameObject CabinIcon { get; set; }

	public static GameObject ChurchIcon { get; set; }

	public static GameObject DanceHallIcon { get; set; }

	public static GameObject DumpIcon { get; set; }

	public static GameObject FarmerIcon { get; set; }

	public static GameObject FleetariIcon { get; set; }

	public static GameObject GrandmaIcon { get; set; }

	public static GameObject GreenCarIcon { get; set; }

	public static GameObject HomeIcon { get; set; }

	public static GameObject JokkeIcon { get; set; }

	public static GameObject MansionIcon { get; set; }

	public static GameObject PigmanIcon { get; set; }

	public static GameObject TrainIcon { get; set; }

	public static GameObject ShitIcon { get; set; }

	public static GameObject BoatGuyIcon { get; set; }

	public static GameObject InspectionIcon { get; set; }

	public static GameObject PoopDisposalIcon { get; set; }

	public static GameObject JunkCarIcon { get; set; }

	public static GameObject BaleIcon { get; set; }

	public static GameObject StrawberryIcon { get; set; }

	public static GameObject FerndaleIcon { get; set; }

	public static GameObject HayoskioIcon { get; set; }

	public static GameObject KekmetIcon { get; set; }

	public static GameObject KekmetTrailerIcon { get; set; }

	public static GameObject JonnezIcon { get; set; }

	public static GameObject RusckoIcon { get; set; }

	public static GameObject GifuIcon { get; set; }

	public static GameObject BoatIcon { get; set; }

	public static GameObject SatsumaIcon { get; set; }

	public static GameObject MinimapCanvas { get; set; }

	public static GameObject MinimapCam { get; set; }

	public static GameObject MinimapPlane { get; set; }

	public static GameObject MinimapPlaneNight { get; set; }

	public static GameObject BigMapCanvas { get; set; }

	public static GameObject BigMapCam { get; set; }

	public static Camera MinimapCameraComponent { get; set; }

	public static GameObject BigMapOverlay { get; set; }

	public static GameObject MinimapOverlay { get; set; }

	public static Button CloseButton { get; set; }

	public static GameObject BigMapChild1 { get; set; }

	public static GameObject BigMapRenderer { get; set; }

	public static GameObject MinimapRenderer { get; set; }

	public static Camera BigMapCameraComponent { get; set; }

	public static Image MinimapChild1Image { get; set; }

	public static GameObject MinimapChild1 { get; set; }

	public static GameObject MinimapMod { get; set; }

	public static Button MapLegendButton { get; set; }

	public static GameObject MapLegendCanvas { get; set; }

	public static GameObject Compass { get; set; }

	public static GameObject CompassArrow { get; set; }

	public static void LoadAssetBundle()
	{
		minimapAB = LoadAssets.LoadBundle(ABVersionClean);
		MinimapMod = new GameObject("MinimapMod");
		GameObject gameObject = minimapAB.LoadAsset("MinimapCanvas.prefab") as GameObject;
		GameObject gameObject2 = minimapAB.LoadAsset("MinimapCam.prefab") as GameObject;
		GameObject gameObject3 = minimapAB.LoadAsset("MinimapPlane.prefab") as GameObject;
		GameObject gameObject4 = minimapAB.LoadAsset("MinimapPlaneNight.prefab") as GameObject;
		GameObject gameObject5 = minimapAB.LoadAsset("BigMap.prefab") as GameObject;
		GameObject gameObject6 = minimapAB.LoadAsset("BigMapCam.prefab") as GameObject;
		GameObject gameObject7 = minimapAB.LoadAsset("JunkCarIcon.prefab") as GameObject;
		GameObject obj = minimapAB.LoadAsset("MoominHouse.prefab") as GameObject;
		SetGameObjectsParent(PlayerIcon = minimapAB.LoadAsset("PlayerIcon.prefab") as GameObject);
		SetGameObjectsParent(TeimoIcon = minimapAB.LoadAsset("TeimoIcon.prefab") as GameObject);
		SetGameObjectsParent(WoodGuyIcon = minimapAB.LoadAsset("WoodGuyIcon.prefab") as GameObject);
		SetGameObjectsParent(AirStripIcon = minimapAB.LoadAsset("AirStripIcon.prefab") as GameObject);
		SetGameObjectsParent(BusIcon = minimapAB.LoadAsset("BusIcon.prefab") as GameObject);
		SetGameObjectsParent(BusStopIcon = minimapAB.LoadAsset("BusStopIcon.prefab") as GameObject);
		SetGameObjectsParent(CabinIcon = minimapAB.LoadAsset("CabinIcon.prefab") as GameObject);
		SetGameObjectsParent(ChurchIcon = minimapAB.LoadAsset("ChurchIcon.prefab") as GameObject);
		SetGameObjectsParent(DanceHallIcon = minimapAB.LoadAsset("DanceHallIcon.prefab") as GameObject);
		SetGameObjectsParent(DumpIcon = minimapAB.LoadAsset("DumpIcon.prefab") as GameObject);
		SetGameObjectsParent(FarmerIcon = minimapAB.LoadAsset("FarmerIcon.prefab") as GameObject);
		SetGameObjectsParent(FleetariIcon = minimapAB.LoadAsset("FleetariIcon.prefab") as GameObject);
		SetGameObjectsParent(GrandmaIcon = minimapAB.LoadAsset("GrandmaIcon.prefab") as GameObject);
		SetGameObjectsParent(GreenCarIcon = minimapAB.LoadAsset("GreenCarIcon.prefab") as GameObject);
		SetGameObjectsParent(HomeIcon = minimapAB.LoadAsset("HomeIcon.prefab") as GameObject);
		SetGameObjectsParent(JokkeIcon = minimapAB.LoadAsset("JokkeIcon.prefab") as GameObject);
		SetGameObjectsParent(MansionIcon = minimapAB.LoadAsset("MansionIcon.prefab") as GameObject);
		SetGameObjectsParent(PigmanIcon = minimapAB.LoadAsset("PigmanIcon.prefab") as GameObject);
		SetGameObjectsParent(TrainIcon = minimapAB.LoadAsset("TrainIcon.prefab") as GameObject);
		SetGameObjectsParent(ShitIcon = minimapAB.LoadAsset("ShitIcon.prefab") as GameObject);
		SetGameObjectsParent(BoatGuyIcon = minimapAB.LoadAsset("BoatGuyIcon.prefab") as GameObject);
		SetGameObjectsParent(InspectionIcon = minimapAB.LoadAsset("InspectionIcon.prefab") as GameObject);
		SetGameObjectsParent(PoopDisposalIcon = minimapAB.LoadAsset("PoopDisposalIcon.prefab") as GameObject);
		SetGameObjectsParent(BaleIcon = minimapAB.LoadAsset("BalesIcon.prefab") as GameObject);
		SetGameObjectsParent(StrawberryIcon = minimapAB.LoadAsset("StrawberryIcon.prefab") as GameObject);
		SetGameObjectsParent(FerndaleIcon = minimapAB.LoadAsset("FerndaleIcon.prefab") as GameObject);
		SetGameObjectsParent(HayoskioIcon = minimapAB.LoadAsset("HayoskioIcon.prefab") as GameObject);
		SetGameObjectsParent(KekmetIcon = minimapAB.LoadAsset("KekmetIcon.prefab") as GameObject);
		SetGameObjectsParent(KekmetTrailerIcon = minimapAB.LoadAsset("KekmetTrailerIcon.prefab") as GameObject);
		SetGameObjectsParent(JonnezIcon = minimapAB.LoadAsset("JonnezIcon.prefab") as GameObject);
		SetGameObjectsParent(RusckoIcon = minimapAB.LoadAsset("RusckoIcon.prefab") as GameObject);
		SetGameObjectsParent(GifuIcon = minimapAB.LoadAsset("GifuIcon.prefab") as GameObject);
		SetGameObjectsParent(BoatIcon = minimapAB.LoadAsset("BoatIcon.prefab") as GameObject);
		SetGameObjectsParent(SatsumaIcon = minimapAB.LoadAsset("SatsumaIcon.prefab") as GameObject);
		SetGameObjectsParent(JunkCarIcon = Object.Instantiate(gameObject7));
		SetGameObjectsParent(MinimapCanvas = Object.Instantiate(gameObject));
		SetGameObjectsParent(MinimapCam = Object.Instantiate(gameObject2));
		SetGameObjectsParent(MinimapPlane = Object.Instantiate(gameObject3));
		SetGameObjectsParent(MinimapPlaneNight = Object.Instantiate(gameObject4));
		SetGameObjectsParent(BigMapCanvas = Object.Instantiate(gameObject5));
		SetGameObjectsParent(BigMapCam = Object.Instantiate(gameObject6));
		Object.Destroy(gameObject);
		Object.Destroy(gameObject2);
		Object.Destroy(gameObject3);
		Object.Destroy(gameObject4);
		Object.Destroy(gameObject5);
		Object.Destroy(gameObject6);
		Object.Destroy(gameObject7);
		Object.Destroy(obj);
		BigMapCameraComponent = BigMapCam.GetComponent<Camera>();
		MinimapChild1Image = MinimapCanvas.transform.FindChild("mask").gameObject.GetComponent<Image>();
		MinimapChild1 = MinimapCanvas.transform.FindChild("mask").gameObject;
		MinimapCameraComponent = MinimapCam.GetComponent<Camera>();
		BigMapOverlay = BigMapCanvas.transform.FindChild("Mask").transform.FindChild("MapMask").transform.FindChild("Map").FindChild("Vignete").gameObject;
		MinimapOverlay = MinimapCanvas.transform.FindChild("mask").transform.FindChild("MinimapRenderMask").transform.FindChild("MinimapRender").transform.FindChild("VigneteOverlay").gameObject;
		CloseButton = BigMapCanvas.transform.FindChild("Mask").transform.FindChild("CloseMap").GetComponent<Button>();
		MapLegendButton = BigMapCanvas.transform.FindChild("Mask").transform.FindChild("LegendButton").GetComponent<Button>();
		MapLegendCanvas = BigMapCanvas.transform.FindChild("Mask").transform.FindChild("MapLegend").gameObject;
		BigMapChild1 = BigMapCanvas.transform.FindChild("Mask").gameObject;
		BigMapRenderer = BigMapCanvas.transform.FindChild("Mask").transform.FindChild("MapMask").transform.FindChild("Map").gameObject;
		BigMapRenderer.name = "BigMapRenderer";
		BigMapCanvas.name = "BigMapCanvas";
		MinimapRenderer = MinimapCanvas.transform.FindChild("mask").transform.FindChild("MinimapRenderMask").transform.FindChild("MinimapRender").gameObject;
		MinimapSmallDirt = new GameObject[3]
		{
			MinimapRenderer.transform.Find("screenPattern").gameObject,
			MinimapRenderer.transform.Find("grunge").gameObject,
			MinimapRenderer.transform.Find("scratches").gameObject
		};
		MinimapBigDirt = new GameObject[3]
		{
			BigMapRenderer.transform.Find("screenPattern").gameObject,
			BigMapRenderer.transform.Find("grunge").gameObject,
			BigMapRenderer.transform.Find("scratches").gameObject
		};
		CloseButton.onClick.AddListener(MinimapSettings.CloseButtonAction);
		MapLegendButton.onClick.AddListener(MinimapSettings.MapLegendButtonAction);
		Compass = MinimapCanvas.transform.FindChild("mask").transform.FindChild("MinimapRenderMask").transform.FindChild("Compass").gameObject;
		CompassArrow = Compass.transform.Find("CompassArrow").gameObject;
		BigMapCanvas.SetActive(value: false);
	}

	private static void SetGameObjectsParent(GameObject gameObject)
	{
		if (gameObject != null)
		{
			gameObject.transform.SetParent(MinimapMod.transform, worldPositionStays: false);
		}
	}

	public static void UnloadAssetBundle()
	{
		if (minimapAB != null)
		{
			minimapAB.Unload(unloadAllLoadedObjects: false);
		}
	}
}
