using BepInEx;
using Enums;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GreenHellCoords
{
	[BepInPlugin("com.duongminh.ghrecipes", "Green Hell Recipes", "1.0.0")]
	public class RecipePlugin : BaseUnityPlugin
	{
		private bool _showMenu = false;
		private string _searchQuery = "";
		private Vector2 _scrollPos = Vector2.zero;
		private Rect _windowRect = new Rect(20, 60, 440, 520);

		private List<(string Name, string Ingredients)> _recipes = new List<(string, string)>();
		private GUIStyle _titleStyle;

		private void Awake()
		{
			Logger.LogInfo("Green Hell Recipes Mod loaded!");
		}

		private void Update()
		{
			// Bấm F4 để bật/tắt bảng công thức
			if (UnityInput.Current.GetKeyDown(KeyCode.F4))
			{
				_showMenu = !_showMenu;

				if (_showMenu && _recipes.Count == 0)
				{
					LoadRecipes();
				}

				Cursor.visible = _showMenu;
				Cursor.lockState = _showMenu ? CursorLockMode.None : CursorLockMode.Locked;
			}
		}

		private void LoadRecipes()
		{
			_recipes.Clear();

			var itemsMgr = ItemsManager.Get();
			if (itemsMgr == null) return;

			var loc = GreenHellGame.Instance.GetLocalization();
			var allInfos = itemsMgr.GetAllInfos();

			foreach (var kvp in allInfos)
			{
				ItemInfo info = kvp.Value;
				if (info == null || info.m_Components == null || info.m_Components.Count == 0)
					continue;

				string itemName = loc.Get(info.m_ID.ToString(), true);
				if (string.IsNullOrEmpty(itemName))
					itemName = info.m_ID.ToString();

				var ingList = new List<string>();
				foreach (var comp in info.m_Components)
				{
					ItemID compId = (ItemID)comp.Key;
					string compName = loc.Get(compId.ToString(), true);
					if (string.IsNullOrEmpty(compName))
						compName = compId.ToString();

					ingList.Add($"{compName} x{comp.Value}");
				}

				_recipes.Add((itemName, string.Join(", ", ingList)));
			}

			_recipes = _recipes.OrderBy(r => r.Name).ToList();
			Logger.LogInfo($"Da tai {_recipes.Count} cong thuc!");
		}

		private void OnGUI()
		{
			if (!_showMenu) return;

			if (_titleStyle == null)
			{
				_titleStyle = new GUIStyle(GUI.skin.label)
				{
					fontStyle = FontStyle.Bold,
					fontSize = 14
				};
				_titleStyle.normal.textColor = new Color(1f, 0.9f, 0.4f);
			}

			_windowRect = GUI.Window(24680, _windowRect, DrawWindow, "Công Thức Chế Tạo (F4 để đóng)");
		}

		private void DrawWindow(int id)
		{
			GUILayout.BeginVertical();

			GUILayout.BeginHorizontal();
			GUILayout.Label("Tìm:", GUILayout.Width(35));
			_searchQuery = GUILayout.TextField(_searchQuery);
			if (GUILayout.Button("X", GUILayout.Width(25))) _searchQuery = "";
			GUILayout.EndHorizontal();

			GUILayout.Space(6);

			_scrollPos = GUILayout.BeginScrollView(_scrollPos);
			string q = _searchQuery.Trim().ToLower();

			foreach (var r in _recipes)
			{
				if (!string.IsNullOrEmpty(q) &&
					!r.Name.ToLower().Contains(q) &&
					!r.Ingredients.ToLower().Contains(q))
				{
					continue;
				}

				GUILayout.BeginVertical("box");
				GUILayout.Label(r.Name, _titleStyle);
				GUILayout.Label($"Nguyên liệu: {r.Ingredients}");
				GUILayout.EndVertical();
			}

			GUILayout.EndScrollView();
			GUILayout.EndVertical();

			GUI.DragWindow(new Rect(0, 0, 10000, 25));
		}
	}
}