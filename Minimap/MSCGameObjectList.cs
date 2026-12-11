using HutongGames.PlayMaker;
using UnityEngine;

namespace Minimap;

public static class MSCGameObjectList
{
	public static GameObject SUN { get; set; }

	public static GameObject MAP { get; set; }

	public static GameObject PLAYER { get; set; }

	public static GameObject GameCanvas { get; set; }

	public static GameObject GameOptionsMenu { get; set; }

	public static PlayMakerFSM Clock { get; set; }

	public static GameObject BusStop1 { get; set; }

	public static GameObject BusStop2 { get; set; }

	public static GameObject BusStop3 { get; set; }

	public static GameObject BusStop4 { get; set; }

	public static GameObject BusStop5 { get; set; }

	public static GameObject BusStop6 { get; set; }

	public static GameObject Inspection { get; set; }

	public static GameObject PoopDisposal { get; set; }

	public static GameObject STORE { get; set; }

	public static GameObject WoodGuy { get; set; }

	public static GameObject AirStrip { get; set; }

	public static GameObject Bus { get; set; }

	public static GameObject Cabin { get; set; }

	public static GameObject Church { get; set; }

	public static GameObject DanceHall { get; set; }

	public static GameObject Dump { get; set; }

	public static GameObject Farmer { get; set; }

	public static GameObject Fleetari { get; set; }

	public static GameObject Grandma { get; set; }

	public static GameObject GreenCar { get; set; }

	public static GameObject Home { get; set; }

	public static GameObject JokkeOld { get; set; }

	public static GameObject JokkeNew { get; set; }

	public static GameObject Mansion { get; set; }

	public static GameObject Pigman { get; set; }

	public static GameObject Train { get; set; }

	public static GameObject BoatGuy { get; set; }

	public static GameObject ShitHouse1 { get; set; }

	public static GameObject ShitHouse2 { get; set; }

	public static GameObject ShitHouse3 { get; set; }

	public static GameObject ShitHouse4 { get; set; }

	public static GameObject ShitHouse5 { get; set; }

	public static GameObject JunkCar1 { get; set; }

	public static GameObject JunkCar2 { get; set; }

	public static GameObject JunkCar3 { get; set; }

	public static GameObject JunkCar4 { get; set; }

	public static FsmFloat PlayerSpeed { get; set; }

	public static GameObject Strawberry { get; set; }

	public static GameObject Ferndale { get; set; }

	public static GameObject Hayosiko { get; set; }

	public static GameObject Kekmet { get; set; }

	public static GameObject KekmetTrailer { get; set; }

	public static GameObject Jonnez { get; set; }

	public static GameObject Ruscko { get; set; }

	public static GameObject Gifu { get; set; }

	public static GameObject Boat { get; set; }

	public static GameObject Satsuma { get; set; }

	public static GameObject HandCamera { get; set; }

	public static bool Better_Graphics { get; set; }

	public static bool Better_MSC { get; set; }

	private static GameObject Find(string path)
	{
		GameObject gameObject = GameObject.Find(path);
		if (gameObject == null)
		{
			Warn(path);
		}
		return gameObject;
	}

	private static GameObject FindUnder(GameObject parent, string path)
	{
		if (parent == null)
		{
			return null;
		}
		Transform transform = parent.transform.Find(path);
		if (transform == null)
		{
			Warn(parent.name + "/" + path);
			return null;
		}
		return transform.gameObject;
	}

	private static GameObject MapChild(GameObject map, int index)
	{
		if (map == null || index < 0 || index >= map.transform.childCount)
		{
			Warn("MAP child #" + index);
			return null;
		}
		return map.transform.GetChild(index).gameObject;
	}

	private static GameObject JunkCar(int number)
	{
		try
		{
			GameObject gameObject = FindUnder(Fleetari, "JunkYardJob");
			if (gameObject == null)
			{
				return null;
			}
			PlayMakerFSM component = gameObject.GetComponent<PlayMakerFSM>();
			if (component == null)
			{
				return null;
			}
			FsmGameObject fsmGameObject = component.FsmVariables.FindFsmGameObject("JunkCar" + number);
			return (fsmGameObject != null) ? fsmGameObject.Value : null;
		}
		catch
		{
			return null;
		}
	}

	private static void Warn(string what)
	{
		if (ModLoader_Settings.debug_ChkBox != null && ModLoader_Settings.debug_ChkBox.GetValue())
		{
			ModConsoleRedirect.ConsolePrint("Object not found (skipped): " + what, ModConsoleRedirect._colorYellow, bold: false);
		}
	}

	/// <summary>
	/// Every object except the core ones (PLAYER, SUN, MAP, Systems) is optional now.
	/// In WreckMP some objects (vehicles, jobs) may not exist on a client or have a different name;
	/// a missing object only means that its icon is skipped instead of breaking the whole mod.
	/// </summary>
	public static void MSCFindGameObjects()
	{
		SUN = GameObject.Find("MAP/SUN/Pivot/SUN");
		MAP = GameObject.Find("MAP");
		PLAYER = GameObject.Find("PLAYER");
		GameCanvas = GameObject.Find("Systems");
		if (SUN == null || MAP == null || PLAYER == null)
		{
			throw new System.Exception("Core objects (MAP/SUN/PLAYER) not found - game is not fully loaded.");
		}
		if (GameCanvas != null)
		{
			GameOptionsMenu = FindUnder(GameCanvas, "OptionsMenu");
		}
		PlayMakerFSM[] components = SUN.GetComponents<PlayMakerFSM>();
		Clock = (components != null && components.Length > 0) ? components[0] : null;
		if (Better_Graphics)
		{
			BusStop1 = MapChild(MAP, 20);
			BusStop2 = MapChild(MAP, 21);
			BusStop3 = MapChild(MAP, 44);
		}
		else if (Better_MSC)
		{
			BusStop1 = MapChild(MAP, 19);
			BusStop2 = MapChild(MAP, 20);
			BusStop3 = MapChild(MAP, 42);
		}
		else
		{
			BusStop1 = MapChild(MAP, 21);
			BusStop2 = MapChild(MAP, 22);
			BusStop3 = MapChild(MAP, 45);
		}
		BusStop4 = Find("TRAFFIC/BusStopKesseli");
		BusStop5 = Find("TRAFFIC/BusStopLoppe");
		BusStop6 = Find("TRAFFIC/BusStopRykipohja");
		Inspection = Find("INSPECTION");
		PoopDisposal = Find("WATERFACILITY/MESH");
		STORE = Find("STORE");
		WoodGuy = Find("JOBS/HouseWood1");
		AirStrip = Find("DRAGRACE");
		Bus = Find("BUS");
		Cabin = Find("COTTAGE");
		Church = Find("PERAJARVI/CHURCH");
		DanceHall = Find("DANCEHALL");
		Dump = Find("LANDFILL/LandFillCollider");
		Farmer = Find("JOBS/Farm");
		Fleetari = Find("REPAIRSHOP");
		Grandma = Find("JOBS/Mummola");
		GreenCar = FindUnder(Find("TRAFFIC/VehiclesDirtRoad"), "Rally/FITTAN");
		Home = Find("YARD/Building");
		JokkeOld = Find("JOBS/HouseDrunk");
		JokkeNew = Find("JOBS/HouseDrunkNew");
		Mansion = Find("DINGONBIISI");
		Pigman = Find("CABIN/Cabin");
		Train = Find("TRAIN");
		BoatGuy = Find("TRAFFIC/Lake/AIboat1");
		ShitHouse1 = Find("JOBS/HouseShit1");
		ShitHouse2 = Find("JOBS/HouseShit2");
		ShitHouse3 = Find("JOBS/HouseShit3");
		ShitHouse4 = Find("JOBS/HouseShit4");
		ShitHouse5 = Find("JOBS/HouseShit5");
		JunkCar1 = JunkCar(1);
		JunkCar2 = JunkCar(2);
		JunkCar3 = JunkCar(3);
		JunkCar4 = JunkCar(4);
		Strawberry = Find("JOBS/StrawberryField");
		Ferndale = Find("FERNDALE(1630kg)");
		Hayosiko = Find("HAYOSIKO(1500kg, 250)");
		Kekmet = Find("KEKMET(350-400psi)");
		KekmetTrailer = Find("FLATBED");
		Jonnez = Find("JONNEZ ES(Clone)");
		Ruscko = Find("RCO_RUSCKO12(270)");
		Gifu = Find("GIFU(750/450psi)");
		Boat = Find("BOAT");
		Satsuma = Find("SATSUMA(557kg, 248)");
		HandCamera = FindUnder(PLAYER, "Pivot/AnimPivot/Camera/FPSCamera/FPSCamera/Camera");
		GameObject gameObject = FindUnder(PLAYER, "Pivot/AnimPivot/Camera/FPSCamera");
		PlayerSpeed = null;
		if (gameObject != null)
		{
			PlayMakerFSM component = gameObject.GetComponent<PlayMakerFSM>();
			if (component != null)
			{
				PlayerSpeed = component.FsmVariables.FindFsmFloat("PlayerSpeed");
			}
		}
	}
}
