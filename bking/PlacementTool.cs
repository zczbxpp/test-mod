using System;
using FMnkt3VQOJDMTskJSE;
using uLink;
using UnityEngine;
using VBysvQJCRNZTkKT8PW;

namespace bking
{
	// Token: 0x02000014 RID: 20
	public class PlacementTool
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00003CE4 File Offset: 0x000020E4
		private static void CYZhjeMt3(Vector3 \u0020)
		{
			ConstructionUtilities.GetCell(\u0020);
			ConstructionUtilities.GetRotationKey(Quaternion.identity);
			PlacementTool.ConstructionPrefabMover.RPC(yfXWvELOvL2o2L8Cui.EMFWjkef2v(900), uLink.RPCMode.Server, new object[0]);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003D14 File Offset: 0x00002114
		public PlacementTool()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			base..ctor();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003D24 File Offset: 0x00002124
		// Note: this type is marked as 'beforefieldinit'.
		static PlacementTool()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			PlacementTool.ConstructionPrefabMover = (ConstructionPrefabMover)UnityEngine.Object.FindObjectOfType(typeof(ConstructionPrefabMover));
		}

		// Token: 0x040001B4 RID: 436
		public static ConstructionPrefabMover ConstructionPrefabMover;
	}
}
