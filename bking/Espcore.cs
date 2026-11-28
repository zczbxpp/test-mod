using System;
using System.Collections.Generic;
using bking.Extensions;
using FMnkt3VQOJDMTskJSE;
using uLink;
using UnityEngine;
using VBysvQJCRNZTkKT8PW;

namespace bking
{
	// Token: 0x02000004 RID: 4
	public class Espcore
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000023F4 File Offset: 0x000007F4
		public Espcore.TSelections OrderSelection(Espcore.SelectionOrderType order)
		{
			if (order == Espcore.SelectionOrderType.all)
			{
				return null;
			}
			Espcore.TSelections tselections = new Espcore.TSelections();
			if (BaseSettings.GetSettings.EspSettings.DrawPlayers)
			{
				tselections.Add(Espcore.EnumSelection.Player, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(36), yfXWvELOvL2o2L8Cui.EMFWjkef2v(52), Color.white, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawWrecks)
			{
				tselections.Add(Espcore.EnumSelection.Roach, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(58), yfXWvELOvL2o2L8Cui.EMFWjkef2v(72), Color.green, ""));
				tselections.Add(Espcore.EnumSelection.Quad, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(78), yfXWvELOvL2o2L8Cui.EMFWjkef2v(90), Color.green, ""));
				tselections.Add(Espcore.EnumSelection.Kanga, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(96), yfXWvELOvL2o2L8Cui.EMFWjkef2v(110), Color.green, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawOther)
			{
				tselections.Add(Espcore.EnumSelection.Blastfurnace, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(116), yfXWvELOvL2o2L8Cui.EMFWjkef2v(136), Color.gray, ""));
				tselections.Add(Espcore.EnumSelection.Fridgelnik, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(148), yfXWvELOvL2o2L8Cui.EMFWjkef2v(164), Color.gray, ""));
				tselections.Add(Espcore.EnumSelection.Firepit, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(190), yfXWvELOvL2o2L8Cui.EMFWjkef2v(208), Color.gray, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawRTBoxes)
			{
				tselections.Add(Espcore.EnumSelection.RTBox, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(226), yfXWvELOvL2o2L8Cui.EMFWjkef2v(248), Color.gray, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawOwnershipStakes)
			{
				tselections.Add(Espcore.EnumSelection.OwnerShipStake, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(254), yfXWvELOvL2o2L8Cui.EMFWjkef2v(276), Color.gray, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawSleepers)
			{
				tselections.Add(Espcore.EnumSelection.Sleeper, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(282), yfXWvELOvL2o2L8Cui.EMFWjkef2v(300), Color.yellow, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawC4)
			{
				tselections.Add(Espcore.EnumSelection.C4, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(310), yfXWvELOvL2o2L8Cui.EMFWjkef2v(318), Color.magenta, ""));
				tselections.Add(Espcore.EnumSelection.RaidDrill, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(324), yfXWvELOvL2o2L8Cui.EMFWjkef2v(342), Color.magenta, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawLootCrates)
			{
				tselections.Add(Espcore.EnumSelection.LootCrate, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(352), yfXWvELOvL2o2L8Cui.EMFWjkef2v(374), Color.blue, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawStorages)
			{
				tselections.Add(Espcore.EnumSelection.BigStorage, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(382), yfXWvELOvL2o2L8Cui.EMFWjkef2v(400), Color.red, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawWorkbench)
			{
				tselections.Add(Espcore.EnumSelection.Workbench, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(408), yfXWvELOvL2o2L8Cui.EMFWjkef2v(430), new Color(255f, 128f, 0f), ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawCampfire)
			{
				tselections.Add(Espcore.EnumSelection.Capmfire, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(438), yfXWvELOvL2o2L8Cui.EMFWjkef2v(458), Color.cyan, ""));
			}
			if (BaseSettings.GetSettings.EspSettings.DrawTraps)
			{
				tselections.Add(Espcore.EnumSelection.Mina, new Espcore.Selection(yfXWvELOvL2o2L8Cui.EMFWjkef2v(466), yfXWvELOvL2o2L8Cui.EMFWjkef2v(480), Color.yellow, ""));
			}
			return tselections;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000027E4 File Offset: 0x00000BE4
		public static void SimpleDraw(float x, float y, Color color, string text)
		{
			Drawing.DrawString(new Vector2(x, y), color, Drawing.TextFlags.TEXT_FLAG_CENTERED, text);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000027F8 File Offset: 0x00000BF8
		public void DrawCache()
		{
			foreach (Espcore.nvShortInfo nvShortInfo in this.Cache)
			{
				float num = Vector3.Distance(Menu.PlayerOwner.transform.position, nvShortInfo.Transform);
				Vector3 vector = Camera.main.WorldToScreenPoint(nvShortInfo.Transform);
				Espcore.SimpleDraw(vector.x, (float)Screen.height - vector.y, nvShortInfo.Color, string.Format(yfXWvELOvL2o2L8Cui.EMFWjkef2v(490), nvShortInfo.Name + nvShortInfo.Info, Math.Round((double)num)));
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000028C4 File Offset: 0x00000CC4
		public void BuildCache()
		{
			Espcore.TSelections tselections = this.OrderSelection(Espcore.SelectionOrderType.esp);
			foreach (uLink.NetworkView networkView2 in this.NetworkView)
			{
				if (!(networkView2 == null) && !GameObjectExtensions.IsNullOrDestroyed(networkView2) && networkView2.isActiveAndEnabled && (!Menu.PlayerOwner || !(networkView2.transform == Menu.PlayerOwner.transform)) && !networkView2.name.Contains(yfXWvELOvL2o2L8Cui.EMFWjkef2v(518)) && tselections != null)
				{
					foreach (KeyValuePair<Espcore.EnumSelection, Espcore.Selection> keyValuePair in tselections)
					{
						if (networkView2.name.ToLower().Contains(keyValuePair.Value.FindKeyword) && !Menu.ObjectZaSpinoi(networkView2.transform.position) && networkView2.transform.position.y >= 100f)
						{
							if (keyValuePair.Key == Espcore.EnumSelection.Player)
							{
								DisplayProxyName component = networkView2.GetComponent<DisplayProxyName>();
								if (component)
								{
									keyValuePair.Value.Info = component.Name;
								}
							}
							else if (keyValuePair.Key == Espcore.EnumSelection.Sleeper)
							{
								SignProxy component2 = networkView2.GetComponent<SignProxy>();
								if (component2 != null)
								{
									keyValuePair.Value.Info = component2.Label;
								}
							}
							Espcore.nvShortInfo item = new Espcore.nvShortInfo(networkView2.transform.position, keyValuePair.Value.Color, keyValuePair.Value.FriendlyName, keyValuePair.Value.Info);
							this.Cache.Add(item);
						}
					}
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002AB8 File Offset: 0x00000EB8
		public void DrawPlayers()
		{
			if (Menu.Players == null)
			{
				return;
			}
			foreach (NetworkEntityManagerPlayerProxy networkEntityManagerPlayerProxy in Menu.Players)
			{
				try
				{
					if (!(networkEntityManagerPlayerProxy == null) && networkEntityManagerPlayerProxy.isActiveAndEnabled)
					{
						float num = Vector3.Distance(Menu.PlayerOwner.transform.position, networkEntityManagerPlayerProxy.transform.position);
						if (num >= 5f)
						{
							if (!Menu.ObjectZaSpinoi(networkEntityManagerPlayerProxy.transform.position))
							{
								Vector3 vector = Camera.main.WorldToScreenPoint(networkEntityManagerPlayerProxy.transform.position);
								string proxyName = networkEntityManagerPlayerProxy.GetProxyName<NetworkEntityManagerPlayerProxy>();
								string text = string.Format(yfXWvELOvL2o2L8Cui.EMFWjkef2v(528), proxyName, Math.Round((double)num));
								Color white = Color.white;
								Drawing.DrawString(new Vector2(vector.x, (float)Screen.height - vector.y), white, Drawing.TextFlags.TEXT_FLAG_CENTERED, text);
							}
						}
					}
				}
				catch (Exception ex)
				{
					Debug.Log(yfXWvELOvL2o2L8Cui.EMFWjkef2v(552) + ex.Message);
				}
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002BF4 File Offset: 0x00000FF4
		public Espcore()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			this.Cache = new List<Espcore.nvShortInfo>();
			base..ctor();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002C0C File Offset: 0x0000100C
		// Note: this type is marked as 'beforefieldinit'.
		static Espcore()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			Espcore.ennterCounter = int.MaxValue;
		}

		// Token: 0x0400000B RID: 11
		public List<Espcore.nvShortInfo> Cache;

		// Token: 0x0400000C RID: 12
		public static int ennterCounter;

		// Token: 0x0400000D RID: 13
		public bool FreezeDrawNV;

		// Token: 0x0400000E RID: 14
		public uLink.NetworkView[] NetworkView;

		// Token: 0x02000005 RID: 5
		public enum EnumSelection
		{
			// Token: 0x04000010 RID: 16
			OwnerShipStake,
			// Token: 0x04000011 RID: 17
			Roach,
			// Token: 0x04000012 RID: 18
			Quad,
			// Token: 0x04000013 RID: 19
			Kanga,
			// Token: 0x04000014 RID: 20
			Player,
			// Token: 0x04000015 RID: 21
			Sleeper,
			// Token: 0x04000016 RID: 22
			C4,
			// Token: 0x04000017 RID: 23
			RaidDrill,
			// Token: 0x04000018 RID: 24
			BigStorage,
			// Token: 0x04000019 RID: 25
			Workbench,
			// Token: 0x0400001A RID: 26
			Capmfire,
			// Token: 0x0400001B RID: 27
			LootCrate,
			// Token: 0x0400001C RID: 28
			Blastfurnace,
			// Token: 0x0400001D RID: 29
			Fridgelnik,
			// Token: 0x0400001E RID: 30
			Firepit,
			// Token: 0x0400001F RID: 31
			RTBox,
			// Token: 0x04000020 RID: 32
			Mina
		}

		// Token: 0x02000006 RID: 6
		public class Selection
		{
			// Token: 0x0600000C RID: 12 RVA: 0x00004A3C File Offset: 0x00002E3C
			public Selection(string findkeyword, string friendlyname, Color color, string info = "")
			{
				rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
				base..ctor();
				this.FindKeyword = findkeyword;
				this.FriendlyName = friendlyname;
				this.Color = color;
				this.Info = info;
			}

			// Token: 0x04000021 RID: 33
			public string FindKeyword;

			// Token: 0x04000022 RID: 34
			public string NativeName;

			// Token: 0x04000023 RID: 35
			public string FriendlyName;

			// Token: 0x04000024 RID: 36
			public string Info;

			// Token: 0x04000025 RID: 37
			public Color Color;
		}

		// Token: 0x02000007 RID: 7
		public sealed class TSelections : Dictionary<Espcore.EnumSelection, Espcore.Selection>
		{
			// Token: 0x0600000D RID: 13 RVA: 0x00004A68 File Offset: 0x00002E68
			public TSelections()
			{
				rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
				base..ctor();
			}
		}

		// Token: 0x02000008 RID: 8
		public enum SelectionOrderType
		{
			// Token: 0x04000027 RID: 39
			esp,
			// Token: 0x04000028 RID: 40
			all
		}

		// Token: 0x02000009 RID: 9
		public class nvShortInfo
		{
			// Token: 0x0600000E RID: 14 RVA: 0x00004A78 File Offset: 0x00002E78
			public nvShortInfo(Vector3 transform, Color color, string name, string info)
			{
				rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
				base..ctor();
				this.Transform = transform;
				this.Color = color;
				this.Name = name;
				this.Info = info;
			}

			// Token: 0x04000029 RID: 41
			public Vector3 Transform;

			// Token: 0x0400002A RID: 42
			public Color Color;

			// Token: 0x0400002B RID: 43
			public string Name;

			// Token: 0x0400002C RID: 44
			public string Info;
		}
	}
}
