using System;
using FMnkt3VQOJDMTskJSE;
using UnityEngine;

namespace bking
{
	// Token: 0x0200000A RID: 10
	public static class Drawing
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002C20 File Offset: 0x00001020
		public static void DrawString(Vector2 pos, Color color, Drawing.TextFlags flags, string text)
		{
			bool u = (flags & Drawing.TextFlags.TEXT_FLAG_CENTERED) == Drawing.TextFlags.TEXT_FLAG_CENTERED;
			if ((flags & Drawing.TextFlags.TEXT_FLAG_OUTLINED) == Drawing.TextFlags.TEXT_FLAG_OUTLINED)
			{
				Drawing.DQbP1Rclb(pos + new Vector2(1f, 0f), Color.black, text, u);
				Drawing.DQbP1Rclb(pos + new Vector2(0f, 1f), Color.black, text, u);
				Drawing.DQbP1Rclb(pos + new Vector2(0f, -1f), Color.black, text, u);
			}
			if ((flags & Drawing.TextFlags.TEXT_FLAG_DROPSHADOW) == Drawing.TextFlags.TEXT_FLAG_DROPSHADOW)
			{
				Drawing.DQbP1Rclb(pos + new Vector2(1f, 1f), Color.black, text, u);
			}
			Drawing.DQbP1Rclb(pos, color, text, u);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002CD4 File Offset: 0x000010D4
		private static void DQbP1Rclb(Vector2 \u0020, Color \u0020, string \u0020, bool \u0020)
		{
			GUIStyle guistyle = new GUIStyle(GUI.skin.label)
			{
				normal = 
				{
					textColor = \u0020
				},
				fontSize = 13
			};
			if (\u0020)
			{
				\u0020.x -= guistyle.CalcSize(new GUIContent(\u0020)).x / 2f;
			}
			GUI.Label(new Rect(\u0020.x, \u0020.y, 264f, 20f), \u0020, guistyle);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002D50 File Offset: 0x00001150
		public static Vector2 TextBounds(string text)
		{
			return new GUIStyle(GUI.skin.label)
			{
				fontSize = 13
			}.CalcSize(new GUIContent(text));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002D74 File Offset: 0x00001174
		public static void DrawLine(Vector2 pointA, Vector2 pointB, Color color)
		{
			GL.Begin(1);
			GL.Color(color);
			GL.Vertex3(pointA.x, pointA.y, 0f);
			GL.Vertex3(pointB.x, pointB.y, 0f);
			GL.End();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002DB4 File Offset: 0x000011B4
		public static void DrawBox(Vector2 pos, Vector2 size, Color color)
		{
			if (Drawing.vRa1TrPP3 == null)
			{
				Drawing.vRa1TrPP3 = new Texture2D(1, 1);
			}
			if (color != Drawing.WP83GQQeP)
			{
				Drawing.vRa1TrPP3.SetPixel(0, 0, color);
				Drawing.vRa1TrPP3.Apply();
				Drawing.WP83GQQeP = color;
			}
			GUI.DrawTexture(new Rect(pos.x, pos.y, size.x, size.y), Drawing.vRa1TrPP3);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002E34 File Offset: 0x00001234
		public static void DrawBoxOutlines(Vector2 position, Vector2 size, float borderSize, Color color)
		{
			Drawing.DrawBox(new Vector2(position.x + borderSize, position.y), new Vector2(size.x - 2f * borderSize, borderSize), color);
			Drawing.DrawBox(new Vector2(position.x, position.y), new Vector2(borderSize, size.y), color);
			Drawing.DrawBox(new Vector2(position.x + size.x - borderSize, position.y), new Vector2(borderSize, size.y), color);
			Drawing.DrawBox(new Vector2(position.x + borderSize, position.y + size.y - borderSize), new Vector2(size.x - 2f * borderSize, borderSize), color);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002EF4 File Offset: 0x000012F4
		public static void DrawEspWindow()
		{
			GUI.color = Color.green;
			Vector3 pos = Menu.GetCurrentCord();
			GUI.Window(0, new Rect(20f, 20f, 350f, 400f), delegate(int <p0>)
			{
				BaseSettings.GetSettings.EspSettings.IsEnabled = GUI.Toggle(new Rect(10f, 20f, 130f, 20f), BaseSettings.GetSettings.EspSettings.IsEnabled, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1174));
				BaseSettings.GetSettings.EspSettings.DrawOther = GUI.Toggle(new Rect(10f, 40f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawOther, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1198));
				BaseSettings.GetSettings.EspSettings.DrawPlayers = GUI.Toggle(new Rect(10f, 60f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawPlayers, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1248));
				BaseSettings.GetSettings.EspSettings.DrawLootCrates = GUI.Toggle(new Rect(10f, 80f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawLootCrates, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1266));
				BaseSettings.GetSettings.EspSettings.DrawWrecks = GUI.Toggle(new Rect(10f, 100f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawWrecks, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1294));
				BaseSettings.GetSettings.EspSettings.DrawRTBoxes = GUI.Toggle(new Rect(10f, 120f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawRTBoxes, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1314));
				BaseSettings.GetSettings.EspSettings.DrawOwnershipStakes = GUI.Toggle(new Rect(10f, 140f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawOwnershipStakes, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1332));
				BaseSettings.GetSettings.EspSettings.DrawStorages = GUI.Toggle(new Rect(10f, 160f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawStorages, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1348));
				BaseSettings.GetSettings.EspSettings.DrawC4 = GUI.Toggle(new Rect(10f, 180f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawC4, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1368));
				BaseSettings.GetSettings.EspSettings.DrawSleepers = GUI.Toggle(new Rect(10f, 200f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawSleepers, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1392));
				BaseSettings.GetSettings.EspSettings.DrawWorkbench = GUI.Toggle(new Rect(10f, 220f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawWorkbench, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1412));
				BaseSettings.GetSettings.EspSettings.DrawCampfire = GUI.Toggle(new Rect(10f, 240f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawCampfire, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1438));
				BaseSettings.GetSettings.EspSettings.DrawTraps = GUI.Toggle(new Rect(10f, 260f, 130f, 20f), BaseSettings.GetSettings.EspSettings.DrawTraps, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1460));
				GUI.Label(new Rect(10f, 280f, 230f, 20f), string.Format(yfXWvELOvL2o2L8Cui.EMFWjkef2v(1474), pos.x, pos.y, pos.z));
				BaseSettings.GetSettings.AimBotSettings.IsEnabled = GUI.Toggle(new Rect(10f, 300f, 130f, 20f), BaseSettings.GetSettings.AimBotSettings.IsEnabled, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1518));
				BaseSettings.GetSettings.SpamChatEnabled = GUI.Toggle(new Rect(10f, 320f, 345f, 20f), BaseSettings.GetSettings.SpamChatEnabled, yfXWvELOvL2o2L8Cui.EMFWjkef2v(1542) + Menu.SpamChatText);
			}, yfXWvELOvL2o2L8Cui.EMFWjkef2v(612));
			GUI.color = Color.black;
		}

		// Token: 0x0400002D RID: 45
		private static Texture2D vRa1TrPP3;

		// Token: 0x0400002E RID: 46
		private static Color WP83GQQeP;

		// Token: 0x0200000B RID: 11
		[Flags]
		public enum TextFlags
		{
			// Token: 0x04000030 RID: 48
			TEXT_FLAG_NONE = 0,
			// Token: 0x04000031 RID: 49
			TEXT_FLAG_CENTERED = 1,
			// Token: 0x04000032 RID: 50
			TEXT_FLAG_OUTLINED = 2,
			// Token: 0x04000033 RID: 51
			TEXT_FLAG_DROPSHADOW = 3
		}
	}
}
