using System.Collections.Generic;
using UnityEngine;

namespace Minimap;

public static class MinimapDebug
{
	public static readonly string SUN = "MAP/SUN/Pivot/SUN";

	public static readonly string MAP = "MAP";

	public static readonly string PLAYER = "PLAYER";

	public static readonly string GameCanvas = "Systems";

	public static readonly string GameOptionsMenu = "Systems/OptionsMenu";

	public static readonly string BusStop1 = "MAP/BusStop";

	public static readonly string BusStop2 = "MAP/BusStop";

	public static readonly string BusStop3 = "MAP/BusStop";

	public static readonly string BusStop4 = "TRAFFIC/BusStopKesseli";

	public static readonly string BusStop5 = "TRAFFIC/BusStopLoppe";

	public static readonly string BusStop6 = "TRAFFIC/BusStopRykipohja";

	public static readonly string Inspection = "INSPECTION";

	public static readonly string PoopDisposal = "WATERFACILITY/MESH";

	public static readonly string STORE = "STORE";

	public static readonly string WoodGuy = "JOBS/HouseWood1";

	public static readonly string AirStrip = "DRAGRACE";

	public static string Bus = "BUS";

	public static readonly string Cabin = "COTTAGE";

	public static readonly string Church = "PERAJARVI/CHURCH";

	public static readonly string DanceHall = "DANCEHALL";

	public static readonly string Dump = "LANDFILL/LandFillCollider";

	public static readonly string Farmer = "JOBS/Farm";

	public static readonly string Fleetari = "REPAIRSHOP";

	public static readonly string Grandma = "JOBS/Mummola";

	public static readonly string GreenCar = "TRAFFIC/VehiclesDirtRoad/Rally/FITTAN";

	public static readonly string Home = "YARD/Building";

	public static readonly string JokkeOld = "JOBS/HouseDrunk";

	public static readonly string JokkeNew = "JOBS/HouseDrunkNew";

	public static readonly string Mansion = "MAP/Buildings/DINGONBIISI";

	public static readonly string Pigman = "CABIN/Cabin";

	public static readonly string Train = "TRAIN/SpawnEast/TRAIN";

	public static readonly string BoatGuy = "TRAFFIC/Lake/AIboat1";

	public static readonly string ShitHouse1 = "JOBS/HouseShit1";

	public static readonly string ShitHouse2 = "JOBS/HouseShit2";

	public static readonly string ShitHouse3 = "JOBS/HouseShit3";

	public static readonly string ShitHouse4 = "JOBS/HouseShit4";

	public static readonly string ShitHouse5 = "JOBS/HouseShit5";

	public static readonly string Strawberry = "JOBS/StrawberryField";

	public static string CurrentGameObjectPath;

	public static string GetDebugPath(this Transform current)
	{
		if (current.parent == null)
		{
			return current.name;
		}
		return current.parent.GetDebugPath() + "/" + current.name;
	}

	public static void CheckGameObjectPaths()
	{
		Bus = MSCGameObjectList.Bus.transform.GetDebugPath();
		List<GameObject> list = new List<GameObject>
		{
			MSCGameObjectList.SUN,
			MSCGameObjectList.MAP,
			MSCGameObjectList.PLAYER,
			MSCGameObjectList.GameCanvas,
			MSCGameObjectList.GameOptionsMenu,
			MSCGameObjectList.BusStop1,
			MSCGameObjectList.BusStop2,
			MSCGameObjectList.BusStop3,
			MSCGameObjectList.BusStop4,
			MSCGameObjectList.BusStop5,
			MSCGameObjectList.BusStop6,
			MSCGameObjectList.Inspection,
			MSCGameObjectList.PoopDisposal,
			MSCGameObjectList.STORE,
			MSCGameObjectList.WoodGuy,
			MSCGameObjectList.AirStrip,
			MSCGameObjectList.Bus,
			MSCGameObjectList.Cabin,
			MSCGameObjectList.Church,
			MSCGameObjectList.DanceHall,
			MSCGameObjectList.Dump,
			MSCGameObjectList.Farmer,
			MSCGameObjectList.Fleetari,
			MSCGameObjectList.Grandma,
			MSCGameObjectList.GreenCar,
			MSCGameObjectList.Home,
			MSCGameObjectList.JokkeOld,
			MSCGameObjectList.JokkeNew,
			MSCGameObjectList.Mansion,
			MSCGameObjectList.Pigman,
			MSCGameObjectList.Train,
			MSCGameObjectList.BoatGuy,
			MSCGameObjectList.ShitHouse1,
			MSCGameObjectList.ShitHouse2,
			MSCGameObjectList.ShitHouse3,
			MSCGameObjectList.ShitHouse4,
			MSCGameObjectList.ShitHouse5,
			MSCGameObjectList.Strawberry
		};
		List<string> list2 = new List<string>
		{
			SUN, MAP, PLAYER, GameCanvas, GameOptionsMenu, BusStop1, BusStop2, BusStop3, BusStop4, BusStop5,
			BusStop6, Inspection, PoopDisposal, STORE, WoodGuy, AirStrip, Bus, Cabin, Church, DanceHall,
			Dump, Farmer, Fleetari, Grandma, GreenCar, Home, JokkeOld, JokkeNew, Mansion, Pigman,
			Train, BoatGuy, ShitHouse1, ShitHouse2, ShitHouse3, ShitHouse4, ShitHouse5, Strawberry
		};
		List<string> list3 = new List<string>();
		foreach (GameObject item in list)
		{
			try
			{
				if (item.transform.GetDebugPath() == null)
				{
					CurrentGameObjectPath = "ERROR: Path is NULL!";
				}
				else
				{
					CurrentGameObjectPath = item.transform.GetDebugPath();
				}
				list3.Add(CurrentGameObjectPath);
			}
			catch
			{
				CurrentGameObjectPath = "ERROR";
				list3.Add(CurrentGameObjectPath);
			}
		}
		foreach (string item2 in list2)
		{
			if (!list3.Contains(item2))
			{
				ModConsoleRedirect.ConsolePrintError("GameObject paths incorrect!", bold: true);
				ModConsoleRedirect.ConsolePrintError("GameObject " + item2 + " have incorrect path!", bold: true);
			}
			else if (ModLoader_Settings.debug_ChkBox.GetValue())
			{
				ModConsoleRedirect.ConsolePrint("Found GameObject path: " + item2, ModConsoleRedirect._colorYellow, bold: false);
			}
		}
	}
}
