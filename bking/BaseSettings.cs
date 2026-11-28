using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using FMnkt3VQOJDMTskJSE;
using UnityEngine;

namespace bking
{
	// Token: 0x02000015 RID: 21
	public static class BaseSettings
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003D44 File Offset: 0x00002144
		public static Settings GetSettings
		{
			get
			{
				Settings result;
				if ((result = BaseSettings.S6c4kjJJA) == null)
				{
					result = (BaseSettings.S6c4kjJJA = BaseSettings.pWTfP282f());
				}
				return result;
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003D60 File Offset: 0x00002160
		private static Settings pWTfP282f()
		{
			Settings result;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(File.ReadAllBytes("")))
				{
					result = (new BinaryFormatter().Deserialize(memoryStream) as Settings);
				}
			}
			catch (Exception)
			{
				result = BaseSettings.nZhBMHR8l();
			}
			return result;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003DCC File Offset: 0x000021CC
		private static Settings nZhBMHR8l()
		{
			return new Settings
			{
				SpamChatEnabled = false,
				ShowEspMenu = false,
				IsDebug = false,
				Friends = new List<string>
				{
					yfXWvELOvL2o2L8Cui.EMFWjkef2v(944)
				},
				EspSettings = new EspSettings
				{
					DrawTraps = false,
					DrawC4 = false,
					DrawSleepers = false,
					DrawLootCrates = false,
					Range = 999f,
					StructManLodDist = 600f,
					DrawStorages = false,
					DrawRTBoxes = false,
					DrawOther = false,
					DrawPlayers = false,
					IsEnabled = false,
					DrawWrecks = false,
					DisableFoliage = false
				},
				AimBotSettings = new AimBotSettings
				{
					IsEnabled = false
				},
				EspMenuKeyCode = KeyCode.F5
			};
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003E9C File Offset: 0x0000229C
		public static void ResetSettings()
		{
			BaseSettings.S6c4kjJJA = BaseSettings.nZhBMHR8l();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003EA8 File Offset: 0x000022A8
		public static void SaveSettings()
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				new BinaryFormatter().Serialize(memoryStream, BaseSettings.S6c4kjJJA);
				File.WriteAllBytes("", memoryStream.ToArray());
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003F00 File Offset: 0x00002300
		public static void SaveItInFile(object itObj, string fName)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				new BinaryFormatter().Serialize(memoryStream, itObj);
				File.WriteAllBytes(fName, memoryStream.ToArray());
			}
		}

		// Token: 0x040001B5 RID: 437
		public const string DefaultSettingsName = "";

		// Token: 0x040001B6 RID: 438
		private static Settings S6c4kjJJA;
	}
}
