using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VBysvQJCRNZTkKT8PW;

namespace bking.Extensions
{
	// Token: 0x0200001B RID: 27
	public static class AimExtensions
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x000044F0 File Offset: 0x000028F0
		static AimExtensions()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			AimExtensions.Gravity = Math.Abs(Physics.gravity.y);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000450C File Offset: 0x0000290C
		public static NetworkEntityManagerPlayerProxy UpdateTargetSelector(NetworkEntityManagerPlayerProxy[] players, NetworkEntityManagerPlayerOwner owner)
		{
			float num = float.PositiveInfinity;
			List<float> list = new List<float>();
			List<NetworkEntityManagerPlayerProxy> list2 = new List<NetworkEntityManagerPlayerProxy>();
			foreach (NetworkEntityManagerPlayerProxy networkEntityManagerPlayerProxy in players)
			{
				if (!(networkEntityManagerPlayerProxy == null) && networkEntityManagerPlayerProxy.isActiveAndEnabled)
				{
					string proxyName = networkEntityManagerPlayerProxy.GetProxyName<NetworkEntityManagerPlayerProxy>();
					if (!BaseSettings.GetSettings.Friends.Contains(proxyName) && !Menu.ObjectZaSpinoi(networkEntityManagerPlayerProxy.transform.position))
					{
						float num2 = Vector3.Distance(owner.transform.position, networkEntityManagerPlayerProxy.transform.position);
						float num3 = 300f;
						ItemCode weaponCode = owner.GetWeaponCode<NetworkEntityManagerPlayerOwner>();
						if (weaponCode == ItemCode.Bow)
						{
							num3 = 50f;
						}
						else if (weaponCode == ItemCode.BoltAction)
						{
							num3 = 200f;
						}
						else if (weaponCode == ItemCode.Shotgun)
						{
							num3 = 10f;
						}
						if (num2 <= num3)
						{
							float num4 = Vector2.Distance(Input.mousePosition, Camera.main.WorldToScreenPoint(networkEntityManagerPlayerProxy.transform.position));
							if (num4 < num)
							{
								num = num4;
								list.Add(num2);
								list2.Add(networkEntityManagerPlayerProxy);
							}
						}
					}
				}
			}
			int num5 = (list.Count > 0) ? list.IndexOf(list.Min()) : -1;
			if (num5 >= 0)
			{
				return list2[num5];
			}
			return null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004684 File Offset: 0x00002A84
		public static void AimCorrection(NetworkEntityManagerPlayerProxy target, ref Vector3 vector, float distance, float bulletSpeed, float gravity = 10f)
		{
			vector += target.GetVelocity() * (distance / Math.Abs(bulletSpeed));
			vector -= new Vector3(0f, 0f, 0f) * (distance / Math.Abs(bulletSpeed));
			float num = distance / Math.Abs(bulletSpeed);
			vector.y += 0.5f * AimExtensions.Gravity * num * num;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000470C File Offset: 0x00002B0C
		public static void AimAtVec3(this FPSInputController controller, Vector3 position)
		{
			Vector3 b = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y));
			Quaternion quaternion = Quaternion.LookRotation(position - b);
			controller.ResetViewAngle(quaternion);
		}

		// Token: 0x040001D1 RID: 465
		public static float Gravity;
	}
}
