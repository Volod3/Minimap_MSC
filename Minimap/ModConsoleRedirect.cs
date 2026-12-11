using MSCLoader;

namespace Minimap;

public static class ModConsoleRedirect
{
	public static string _colorYellow = "yellow";

	public static string _colorOrange = "orange";

	public static string _colorGreen = "green";

	public static string _colorRed = "red";

	public static string _colorWhite = "white";

	public static string _modName = "[Minimap]: ";

	public static void ConsolePrint(string message, string color_name, bool bold)
	{
		if (bold)
		{
			ModConsole.Print("<color=" + _colorWhite + ">" + _modName + "</color><b><color=" + color_name + ">" + message + "</color></b>");
		}
		else
		{
			ModConsole.Print("<color=" + _colorWhite + ">" + _modName + "</color><color=" + color_name + ">" + message + "</color>");
		}
	}

	public static void ConsolePrintError(string message, bool bold)
	{
		if (bold)
		{
			ModConsole.Error("<b>" + _modName + message + "</b>");
		}
		else
		{
			ModConsole.Error(_modName + message);
		}
	}
}
