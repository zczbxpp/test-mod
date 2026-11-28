using System;
using FMnkt3VQOJDMTskJSE;
using UnityEngine;

namespace bking.Extensions
{
	// Token: 0x0200001C RID: 28
	public static class PlayerExtensions
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00004754 File Offset: 0x00002B54
		public static string GetProxyName<T>(this T managerBase) where T : NetworkEntityManagerBase
		{
			string name;
			try
			{
				name = managerBase.GetComponent<DisplayProxyName>().Name;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				throw;
			}
			return name;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004790 File Offset: 0x00002B90
		public static HitboxIdentifier GetBone<T>(this T managerBase, EHitboxItem item) where T : NetworkEntityManagerBase
		{
			try
			{
				foreach (HitboxIdentifier hitboxIdentifier in managerBase.GetBones<T>())
				{
					if (hitboxIdentifier.Item == item)
					{
						return hitboxIdentifier;
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				throw;
			}
			throw new NullReferenceException(yfXWvELOvL2o2L8Cui.EMFWjkef2v(1138));
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000047FC File Offset: 0x00002BFC
		public static int GetWeaponId<T>(this T managerBase) where T : NetworkEntityManagerBase
		{
			int weaponType;
			try
			{
				weaponType = managerBase.GetComponentInChildren<CharacterAnimationInputs>(true).GetWeaponType();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				throw;
			}
			return weaponType;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004838 File Offset: 0x00002C38
		public static float GetWeaponBulletSpeed<T>(this T managerBase) where T : NetworkEntityManagerBase
		{
			ItemCode weaponCode = managerBase.GetWeaponCode<T>();
			if (weaponCode <= ItemCode.Bow)
			{
				if (weaponCode == ItemCode.BoltAction)
				{
					return 900f;
				}
				if (weaponCode == ItemCode.Bow)
				{
					return 100f;
				}
			}
			else
			{
				if (weaponCode == ItemCode.Shotgun)
				{
					return 900f;
				}
				if (weaponCode == ItemCode.Spear)
				{
					return 45f;
				}
			}
			return 900f;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000048A0 File Offset: 0x00002CA0
		public static ItemCode GetWeaponCode<T>(this T managerBase) where T : NetworkEntityManagerBase
		{
			int weaponId = managerBase.GetWeaponId<T>();
			if (weaponId <= 3)
			{
				if (weaponId == 2)
				{
					return ItemCode.Bow;
				}
				if (weaponId == 3)
				{
					return ItemCode.BoltAction;
				}
			}
			else
			{
				if (weaponId == 10)
				{
					return ItemCode.Shotgun;
				}
				if (weaponId == 12)
				{
					return ItemCode.Spear;
				}
			}
			return ItemCode.None;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000048F4 File Offset: 0x00002CF4
		public static HitboxIdentifier[] GetBones<T>(this T managerBase) where T : NetworkEntityManagerBase
		{
			HitboxIdentifier[] componentsInChildren;
			try
			{
				componentsInChildren = managerBase.GetComponentsInChildren<HitboxIdentifier>();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				throw;
			}
			return componentsInChildren;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000492C File Offset: 0x00002D2C
		public static double GetProxyTime<T>(this T managerBase) where T : NetworkEntityManagerBase
		{
			double entityTimeFluid;
			try
			{
				entityTimeFluid = managerBase.GetComponentInParent<NetworkEntityManagerBase>().EntityTimeFluid;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				throw;
			}
			return entityTimeFluid;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004968 File Offset: 0x00002D68
		public static Vector3 GetVelocity(this NetworkEntityManagerPlayerProxy target)
		{
			Vector3 result;
			try
			{
				NetMovementProxy component = target.GetComponent<NetMovementProxy>();
				double proxyTime = target.GetProxyTime<NetworkEntityManagerPlayerProxy>();
				double num = target.GetProxyTime<NetworkEntityManagerPlayerProxy>() - proxyTime;
				HistoryBufferTimeContainerNonSeq<NetMovementProxyState> historyBufferTimeContainerNonSeq;
				HistoryBufferTimeContainerNonSeq<NetMovementProxyState> historyBufferTimeContainerNonSeq2;
				if (component._history.FindTime(proxyTime + num, ref historyBufferTimeContainerNonSeq, ref historyBufferTimeContainerNonSeq2) || (historyBufferTimeContainerNonSeq != null && historyBufferTimeContainerNonSeq2 != null))
				{
					double num2 = (historyBufferTimeContainerNonSeq != historyBufferTimeContainerNonSeq2) ? (historyBufferTimeContainerNonSeq.Time - historyBufferTimeContainerNonSeq2.Time) : 1.0;
					result = (historyBufferTimeContainerNonSeq.Data.Position - historyBufferTimeContainerNonSeq2.Data.Position) / (float)(num2 * 0.05000000074505806);
				}
				else
				{
					result = new Vector3(0f, 0f, 0f);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				throw;
			}
			return result;
		}
	}
}
