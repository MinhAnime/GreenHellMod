using BepInEx;
using UnityEngine;
namespace GreenHellMod
{
    [BepInPlugin("com.minh.greenhellmod","GreenHellMod","1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
		private bool _showCoords = true;
		private GUIStyle _style;
		private void Awake() 
		{
			Logger.LogInfo("Green Hell Coords Mod loaded!");
		}
		private void Update()
		{
			if (UnityInput.Current.GetKeyDown(KeyCode.F3))
			{
				_showCoords = !_showCoords;
			}
		}
		private void OnGUI()
		{
			if (!_showCoords) return;
			var player = Player.Get();
			if (player == null) return;
			if (_style == null)
			{
				_style = new GUIStyle(GUI.skin.label)
				{
					fontSize = 16,
					fontStyle = FontStyle.Bold,
					alignment = TextAnchor.MiddleLeft
				};
				_style.normal.textColor = Color.white;
			}

			player.GetGPSCoordinates(out int gpsW, out int gpsS);

			Vector3 forward = player.gameObject.transform.forward;
			float angle = Vector3.Angle(Vector3.forward, forward);
			if (forward.x < 0f)
			{
				angle = 360f - angle;
			}
			string dir = GetCompassDirection(angle);
			string text = $"{gpsW}W  {gpsS}S   |   {dir} ({angle:F0}°)";

			GUI.Box(new Rect(10, 10, 260, 34), "");
			GUI.Label(new Rect(20, 10, 240, 34), text, _style);
		}
		private string GetCompassDirection(float angle)
		{
			string[] dirs = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
			int index = Mathf.RoundToInt(angle / 45f) % 8;
			return dirs[index];
		}
	}
}
