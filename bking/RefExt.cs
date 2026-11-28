using System;
using System.Reflection;
using FMnkt3VQOJDMTskJSE;
using UnityEngine;

namespace bking
{
	// Token: 0x02000019 RID: 25
	public static class RefExt
	{
		// Token: 0x06000096 RID: 150 RVA: 0x000041B4 File Offset: 0x000025B4
		public static void SetPrimary(this FPSInputController cm)
		{
			typeof(FPSInputController).GetField(yfXWvELOvL2o2L8Cui.EMFWjkef2v(968), BindingFlags.Instance | BindingFlags.NonPublic).SetValue(cm, true);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000041E0 File Offset: 0x000025E0
		public static void SetJump(this FPSInputController cm)
		{
			typeof(FPSInputController).GetField(yfXWvELOvL2o2L8Cui.EMFWjkef2v(1018), BindingFlags.Instance | BindingFlags.NonPublic).SetValue(cm, true);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000420C File Offset: 0x0000260C
		public static void Teleport(this NetworkEntityManagerPlayerOwner player, Vector3 pos)
		{
			player.transform.position = pos;
		}
	}
}
