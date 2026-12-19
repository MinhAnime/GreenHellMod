using BepInEx;
using BepInEx.Logging;
using Enums;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace GreenHellCoords
{
	[BepInPlugin("com.duongminh.ghtranslation", "Green Hell Custom Translation", "1.0.0")]
	public class TranslationPlugin : BaseUnityPlugin
	{
		private static string _customPath;
		private static string _dumpPath;
		private static ManualLogSource _log;

		private void Awake()
		{
			_log = Logger;
			_customPath = Path.Combine(Paths.ConfigPath, "custom_vi.txt");
			_dumpPath = Path.Combine(Paths.ConfigPath, "dump_vi.txt");

			// Patch hàm ParseScript() không tham số để tự áp bản dịch khi game tải/đổi ngôn ngữ
			Harmony.CreateAndPatchAll(typeof(LocalizationPatch));
			Logger.LogInfo("Custom Translation Mod loaded! (F5: Reload, F6: Dump)");
		}

		private void Update()
		{
			// Bấm F5: Nạp lại ngôn ngữ gốc rồi áp đè bản dịch tùy chỉnh
			if (UnityInput.Current.GetKeyDown(KeyCode.F5))
			{
				var loc = GreenHellGame.Instance?.GetLocalization();
				if (loc != null)
				{
					loc.Reload();
					Logger.LogInfo("Da reload ban dich!");
				}
			}

			// Bấm F6: Xuất toàn bộ text hiện tại của game ra dump_vi.txt
			if (UnityInput.Current.GetKeyDown(KeyCode.F6))
			{
				DumpAllTexts();
			}
		}

		public static void ApplyCustomTranslations(Localization loc)
		{
			if (loc == null) return;

			// Chỉ áp dụng bản dịch tiếng Việt khi game đang để ngôn ngữ Tiếng Việt
			if (GreenHellGame.Instance == null ||
				GreenHellGame.Instance.m_Settings == null ||
				GreenHellGame.Instance.m_Settings.m_Language != Language.Vietnamese)
			{
				return;
			}

			var dict = loc.GetLocalizedtexts();
			if (dict == null) return;

			int count = 0;

			// 1. Đọc bản dịch nhúng sẵn bên trong file .dll (Embedded Resource)
			var assembly = Assembly.GetExecutingAssembly();
			string resourceName = assembly.GetManifestResourceNames()
				.FirstOrDefault(n => n.EndsWith("custom_vi.txt", StringComparison.OrdinalIgnoreCase));

			if (!string.IsNullOrEmpty(resourceName))
			{
				using (Stream stream = assembly.GetManifestResourceStream(resourceName))
				using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
				{
					string line;
					while ((line = reader.ReadLine()) != null)
					{
						if (ApplyLine(dict, line)) count++;
					}
				}
			}

			// 2. Nếu người dùng có tự tạo file custom_vi.txt ngoài BepInEx/config thì áp đè lên sau cùng
			if (File.Exists(_customPath))
			{
				foreach (var line in File.ReadAllLines(_customPath, Encoding.UTF8))
				{
					if (ApplyLine(dict, line)) count++;
				}
			}

			_log?.LogInfo($"Da ap dung {count} dong dich tieng Viet!");
		}

		private static bool ApplyLine(SortedDictionary<string, string> dict, string line)
		{
			if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
				return false;

			int idx = line.IndexOf('=');
			if (idx <= 0) return false;

			string key = line.Substring(0, idx).Trim();
			string val = line.Substring(idx + 1).Trim().Replace("\\n", "\n");

			dict[key] = val;
			return true;
		}

		private void DumpAllTexts()
		{
			var loc = GreenHellGame.Instance?.GetLocalization();
			if (loc == null) return;

			var dict = loc.GetLocalizedtexts();
			if (dict == null) return;

			var lines = new List<string>(dict.Count);
			foreach (var kvp in dict)
			{
				string cleanVal = kvp.Value.Replace("\r", "").Replace("\n", "\\n");
				lines.Add($"{kvp.Key}={cleanVal}");
			}

			File.WriteAllLines(_dumpPath, lines, Encoding.UTF8);
			Logger.LogInfo($"Da xuat {lines.Count} dong text ra: {_dumpPath}");
		}
	}

	[HarmonyPatch(typeof(Localization), "ParseScript", new Type[] { })]
	public static class LocalizationPatch
	{
		[HarmonyPostfix]
		public static void Postfix(Localization __instance)
		{
			TranslationPlugin.ApplyCustomTranslations(__instance);
		}
	}
}