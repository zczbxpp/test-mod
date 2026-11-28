using System;
using System.Collections.Generic;
using FMnkt3VQOJDMTskJSE;
using uLink;
using UnityEngine;
using VBysvQJCRNZTkKT8PW;

namespace bking
{
	// Token: 0x0200001A RID: 26
	public class RemovalTool
	{
		// Token: 0x06000099 RID: 153 RVA: 0x0000421C File Offset: 0x0000261C
		private static void t8ZwfTtAc(Vector3 \u0020)
		{
			AttachmentPoint attachmentPoint = default(AttachmentPoint);
			attachmentPoint.Position = \u0020;
			Menu.RemovalConstructItemMover.RPC(yfXWvELOvL2o2L8Cui.EMFWjkef2v(1062), uLink.RPCMode.Server, new object[]
			{
				attachmentPoint.Position,
				attachmentPoint.Rotation
			});
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004270 File Offset: 0x00002670
		private static List<long> sm4lh6ke9()
		{
			List<long> list = new List<long>();
			foreach (KeyValuePair<ushort, Dictionary<long, RotationKeyAttachmentMapping>> keyValuePair in Menu.ConstructMngr.AttachmentPoints)
			{
				if (keyValuePair.Key == AttachmentPointTypeManager.Get(yfXWvELOvL2o2L8Cui.EMFWjkef2v(1110)))
				{
					foreach (KeyValuePair<long, RotationKeyAttachmentMapping> keyValuePair2 in keyValuePair.Value)
					{
						list.Add(keyValuePair2.Key);
					}
				}
			}
			return list;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004340 File Offset: 0x00002740
		private static List<long> JvXr5OBZ8(float \u0020, List<long> \u0020 = null, bool \u0020 = false)
		{
			List<long> list = (\u0020 == null) ? RemovalTool.sm4lh6ke9() : \u0020;
			if (list.Count == 0)
			{
				return null;
			}
			List<long> list2 = new List<long>();
			foreach (long num in list)
			{
				Vector3 vectorFromCell = ConstructionUtilities.GetVectorFromCell(num);
				float num2 = Vector3.Distance(Menu.PlayerOwner.transform.position, vectorFromCell);
				if (!\u0020)
				{
					if (num2 <= \u0020)
					{
						list2.Add(num);
					}
				}
				else if (num2 > \u0020)
				{
					list2.Add(num);
				}
			}
			return list2;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004400 File Offset: 0x00002800
		public void TrimRemovalPointsListByRangeIn(float Range)
		{
			this.RemovalPoints = RemovalTool.JvXr5OBZ8(Range, this.RemovalPoints, false);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004418 File Offset: 0x00002818
		public void TrimRemovalPointsListByRangeOut(float Range)
		{
			this.RemovalPoints = RemovalTool.JvXr5OBZ8(Range, this.RemovalPoints, true);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004430 File Offset: 0x00002830
		public void ManualProcessRPC()
		{
			int count = this.RemovalPoints.Count;
			if (count == 0)
			{
				return;
			}
			RemovalTool.t8ZwfTtAc(ConstructionUtilities.GetVectorFromCell(this.RemovalPoints[count - 1]));
			this.RemovalPoints.RemoveAt(count - 1);
			Menu.FpsInputController.SetPrimary();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004480 File Offset: 0x00002880
		public void AutoProcessRPC()
		{
			foreach (long num in this.RemovalPoints)
			{
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000044D8 File Offset: 0x000028D8
		public RemovalTool()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			this.RemovalPoints = RemovalTool.sm4lh6ke9();
			base..ctor();
		}

		// Token: 0x040001D0 RID: 464
		public List<long> RemovalPoints;
	}
}
