using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using VBysvQJCRNZTkKT8PW;

namespace FMnkt3VQOJDMTskJSE
{
	// Token: 0x02000020 RID: 32
	internal class yfXWvELOvL2o2L8Cui
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00005340 File Offset: 0x00003740
		static yfXWvELOvL2o2L8Cui()
		{
			yfXWvELOvL2o2L8Cui.UffW4s9eLD = new uint[]
			{
				3614090360U,
				3905402710U,
				606105819U,
				3250441966U,
				4118548399U,
				1200080426U,
				2821735955U,
				4249261313U,
				1770035416U,
				2336552879U,
				4294925233U,
				2304563134U,
				1804603682U,
				4254626195U,
				2792965006U,
				1236535329U,
				4129170786U,
				3225465664U,
				643717713U,
				3921069994U,
				3593408605U,
				38016083U,
				3634488961U,
				3889429448U,
				568446438U,
				3275163606U,
				4107603335U,
				1163531501U,
				2850285829U,
				4243563512U,
				1735328473U,
				2368359562U,
				4294588738U,
				2272392833U,
				1839030562U,
				4259657740U,
				2763975236U,
				1272893353U,
				4139469664U,
				3200236656U,
				681279174U,
				3936430074U,
				3572445317U,
				76029189U,
				3654602809U,
				3873151461U,
				530742520U,
				3299628645U,
				4096336452U,
				1126891415U,
				2878612391U,
				4237533241U,
				1700485571U,
				2399980690U,
				4293915773U,
				2240044497U,
				1873313359U,
				4264355552U,
				2734768916U,
				1309151649U,
				4149444226U,
				3174756917U,
				718787259U,
				3951481745U
			};
			yfXWvELOvL2o2L8Cui.pV3WYETcyt = false;
			yfXWvELOvL2o2L8Cui.QfsWFvMmRs = false;
			yfXWvELOvL2o2L8Cui.g7HW9ylej6 = new byte[0];
			yfXWvELOvL2o2L8Cui.w4bWuV0lE3 = new byte[0];
			yfXWvELOvL2o2L8Cui.eRwWpn6YKy = new byte[0];
			yfXWvELOvL2o2L8Cui.qdjWZQKu4i = new byte[0];
			yfXWvELOvL2o2L8Cui.HT6WKcUA88 = IntPtr.Zero;
			yfXWvELOvL2o2L8Cui.wrBWXySftB = IntPtr.Zero;
			yfXWvELOvL2o2L8Cui.FqIWtwiWfd = new string[0];
			yfXWvELOvL2o2L8Cui.pe4WAHopjk = new int[0];
			yfXWvELOvL2o2L8Cui.VbWWnIyGv0 = 1;
			yfXWvELOvL2o2L8Cui.tuDW713rQe = false;
			yfXWvELOvL2o2L8Cui.Y9qWkdbk8j = new SortedList();
			yfXWvELOvL2o2L8Cui.ScKWUBr2vh = 0;
			yfXWvELOvL2o2L8Cui.s48Wc3Hc95 = 0L;
			yfXWvELOvL2o2L8Cui.yo8WH1bOqO = null;
			yfXWvELOvL2o2L8Cui.HegWIUsMFh = null;
			yfXWvELOvL2o2L8Cui.lJJWasfQx2 = 0L;
			yfXWvELOvL2o2L8Cui.O8HWMHCvTo = 0;
			yfXWvELOvL2o2L8Cui.ML2WvMUG79 = false;
			yfXWvELOvL2o2L8Cui.ymbWGW9C6h = false;
			yfXWvELOvL2o2L8Cui.ixTWyFweCN = 0;
			yfXWvELOvL2o2L8Cui.DG9WdwSFm7 = IntPtr.Zero;
			yfXWvELOvL2o2L8Cui.rpkW01tAQ1 = false;
			yfXWvELOvL2o2L8Cui.lm5Weqitjr = new Hashtable();
			try
			{
				RSACryptoServiceProvider.UseMachineKeyStore = true;
			}
			catch
			{
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000546C File Offset: 0x0000386C
		private void rJ7gsp1as9FK8()
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005470 File Offset: 0x00003870
		internal static byte[] AE6zOHFES(byte[] \u0020)
		{
			uint[] array = new uint[16];
			int num = 448 - \u0020.Length * 8 % 512;
			uint num2 = (uint)((num + 512) % 512);
			if (num2 == 0U)
			{
				num2 = 512U;
			}
			uint num3 = (uint)((long)\u0020.Length + (long)((ulong)(num2 / 8U)) + 8L);
			ulong num4 = (ulong)((long)\u0020.Length * 8L);
			byte[] array2 = new byte[num3];
			for (int i = 0; i < \u0020.Length; i++)
			{
				array2[i] = \u0020[i];
			}
			byte[] array3 = array2;
			int num5 = \u0020.Length;
			array3[num5] |= 128;
			for (int j = 8; j > 0; j--)
			{
				array2[(int)(checked((IntPtr)(unchecked((ulong)num3 - (ulong)((long)j)))))] = (byte)(num4 >> (8 - j) * 8 & 255UL);
			}
			uint num6 = (uint)(array2.Length * 8 / 32);
			uint num7 = 1732584193U;
			uint num8 = 4023233417U;
			uint num9 = 2562383102U;
			uint num10 = 271733878U;
			for (uint num11 = 0U; num11 < num6 / 16U; num11 += 1U)
			{
				uint num12 = num11 << 6;
				for (uint num13 = 0U; num13 < 61U; num13 += 4U)
				{
					array[(int)((UIntPtr)(num13 >> 2))] = (uint)((int)array2[(int)((UIntPtr)(num12 + (num13 + 3U)))] << 24 | (int)array2[(int)((UIntPtr)(num12 + (num13 + 2U)))] << 16 | (int)array2[(int)((UIntPtr)(num12 + (num13 + 1U)))] << 8 | (int)array2[(int)((UIntPtr)(num12 + num13))]);
				}
				uint num14 = num7;
				uint num15 = num8;
				uint num16 = num9;
				uint num17 = num10;
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num7, num8, num9, num10, 0U, 7, 1U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num10, num7, num8, num9, 1U, 12, 2U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num9, num10, num7, num8, 2U, 17, 3U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num8, num9, num10, num7, 3U, 22, 4U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num7, num8, num9, num10, 4U, 7, 5U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num10, num7, num8, num9, 5U, 12, 6U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num9, num10, num7, num8, 6U, 17, 7U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num8, num9, num10, num7, 7U, 22, 8U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num7, num8, num9, num10, 8U, 7, 9U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num10, num7, num8, num9, 9U, 12, 10U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num9, num10, num7, num8, 10U, 17, 11U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num8, num9, num10, num7, 11U, 22, 12U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num7, num8, num9, num10, 12U, 7, 13U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num10, num7, num8, num9, 13U, 12, 14U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num9, num10, num7, num8, 14U, 17, 15U, array);
				yfXWvELOvL2o2L8Cui.pwiWQT6QLg(ref num8, num9, num10, num7, 15U, 22, 16U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num7, num8, num9, num10, 1U, 5, 17U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num10, num7, num8, num9, 6U, 9, 18U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num9, num10, num7, num8, 11U, 14, 19U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num8, num9, num10, num7, 0U, 20, 20U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num7, num8, num9, num10, 5U, 5, 21U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num10, num7, num8, num9, 10U, 9, 22U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num9, num10, num7, num8, 15U, 14, 23U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num8, num9, num10, num7, 4U, 20, 24U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num7, num8, num9, num10, 9U, 5, 25U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num10, num7, num8, num9, 14U, 9, 26U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num9, num10, num7, num8, 3U, 14, 27U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num8, num9, num10, num7, 8U, 20, 28U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num7, num8, num9, num10, 13U, 5, 29U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num10, num7, num8, num9, 2U, 9, 30U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num9, num10, num7, num8, 7U, 14, 31U, array);
				yfXWvELOvL2o2L8Cui.VcHWWQpMbe(ref num8, num9, num10, num7, 12U, 20, 32U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num7, num8, num9, num10, 5U, 4, 33U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num10, num7, num8, num9, 8U, 11, 34U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num9, num10, num7, num8, 11U, 16, 35U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num8, num9, num10, num7, 14U, 23, 36U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num7, num8, num9, num10, 1U, 4, 37U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num10, num7, num8, num9, 4U, 11, 38U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num9, num10, num7, num8, 7U, 16, 39U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num8, num9, num10, num7, 10U, 23, 40U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num7, num8, num9, num10, 13U, 4, 41U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num10, num7, num8, num9, 0U, 11, 42U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num9, num10, num7, num8, 3U, 16, 43U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num8, num9, num10, num7, 6U, 23, 44U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num7, num8, num9, num10, 9U, 4, 45U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num10, num7, num8, num9, 12U, 11, 46U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num9, num10, num7, num8, 15U, 16, 47U, array);
				yfXWvELOvL2o2L8Cui.IAdWCW1hqU(ref num8, num9, num10, num7, 2U, 23, 48U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num7, num8, num9, num10, 0U, 6, 49U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num10, num7, num8, num9, 7U, 10, 50U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num9, num10, num7, num8, 14U, 15, 51U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num8, num9, num10, num7, 5U, 21, 52U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num7, num8, num9, num10, 12U, 6, 53U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num10, num7, num8, num9, 3U, 10, 54U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num9, num10, num7, num8, 10U, 15, 55U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num8, num9, num10, num7, 1U, 21, 56U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num7, num8, num9, num10, 8U, 6, 57U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num10, num7, num8, num9, 15U, 10, 58U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num9, num10, num7, num8, 6U, 15, 59U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num8, num9, num10, num7, 13U, 21, 60U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num7, num8, num9, num10, 4U, 6, 61U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num10, num7, num8, num9, 11U, 10, 62U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num9, num10, num7, num8, 2U, 15, 63U, array);
				yfXWvELOvL2o2L8Cui.BDwW6STbxd(ref num8, num9, num10, num7, 9U, 21, 64U, array);
				num7 += num14;
				num8 += num15;
				num9 += num16;
				num10 += num17;
			}
			byte[] array4 = new byte[16];
			Array.Copy(BitConverter.GetBytes(num7), 0, array4, 0, 4);
			Array.Copy(BitConverter.GetBytes(num8), 0, array4, 4, 4);
			Array.Copy(BitConverter.GetBytes(num9), 0, array4, 8, 4);
			Array.Copy(BitConverter.GetBytes(num10), 0, array4, 12, 4);
			return array4;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005B18 File Offset: 0x00003F18
		private static void pwiWQT6QLg(ref uint \u0020, uint \u0020, uint \u0020, uint \u0020, uint \u0020, ushort \u0020, uint \u0020, uint[] \u0020)
		{
			\u0020 += yfXWvELOvL2o2L8Cui.HK8WqrosBT(\u0020 + ((\u0020 & \u0020) | (~\u0020 & \u0020)) + \u0020[(int)((UIntPtr)\u0020)] + yfXWvELOvL2o2L8Cui.UffW4s9eLD[(int)((UIntPtr)(\u0020 - 1U))], \u0020);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005B44 File Offset: 0x00003F44
		private static void VcHWWQpMbe(ref uint \u0020, uint \u0020, uint \u0020, uint \u0020, uint \u0020, ushort \u0020, uint \u0020, uint[] \u0020)
		{
			\u0020 += yfXWvELOvL2o2L8Cui.HK8WqrosBT(\u0020 + ((\u0020 & \u0020) | (\u0020 & ~\u0020)) + \u0020[(int)((UIntPtr)\u0020)] + yfXWvELOvL2o2L8Cui.UffW4s9eLD[(int)((UIntPtr)(\u0020 - 1U))], \u0020);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005B70 File Offset: 0x00003F70
		private static void IAdWCW1hqU(ref uint \u0020, uint \u0020, uint \u0020, uint \u0020, uint \u0020, ushort \u0020, uint \u0020, uint[] \u0020)
		{
			\u0020 += yfXWvELOvL2o2L8Cui.HK8WqrosBT(\u0020 + (\u0020 ^ \u0020 ^ \u0020) + \u0020[(int)((UIntPtr)\u0020)] + yfXWvELOvL2o2L8Cui.UffW4s9eLD[(int)((UIntPtr)(\u0020 - 1U))], \u0020);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005B98 File Offset: 0x00003F98
		private static void BDwW6STbxd(ref uint \u0020, uint \u0020, uint \u0020, uint \u0020, uint \u0020, ushort \u0020, uint \u0020, uint[] \u0020)
		{
			\u0020 += yfXWvELOvL2o2L8Cui.HK8WqrosBT(\u0020 + (\u0020 ^ (\u0020 | ~\u0020)) + \u0020[(int)((UIntPtr)\u0020)] + yfXWvELOvL2o2L8Cui.UffW4s9eLD[(int)((UIntPtr)(\u0020 - 1U))], \u0020);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005BC4 File Offset: 0x00003FC4
		private static uint HK8WqrosBT(uint \u0020, ushort \u0020)
		{
			return \u0020 >> (int)(32 - \u0020) | \u0020 << (int)\u0020;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005BD8 File Offset: 0x00003FD8
		internal static bool r6UWsIpCOG()
		{
			if (!yfXWvELOvL2o2L8Cui.pV3WYETcyt)
			{
				yfXWvELOvL2o2L8Cui.Q42WPyAtrw();
				yfXWvELOvL2o2L8Cui.pV3WYETcyt = true;
			}
			return yfXWvELOvL2o2L8Cui.QfsWFvMmRs;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005BF4 File Offset: 0x00003FF4
		internal static SymmetricAlgorithm YVnWVr435Y()
		{
			SymmetricAlgorithm result = null;
			if (yfXWvELOvL2o2L8Cui.r6UWsIpCOG())
			{
				result = new AesCryptoServiceProvider();
			}
			else
			{
				try
				{
					result = new RijndaelManaged();
				}
				catch
				{
					result = (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
				}
			}
			return result;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005C54 File Offset: 0x00004054
		internal static void Q42WPyAtrw()
		{
			try
			{
				yfXWvELOvL2o2L8Cui.QfsWFvMmRs = CryptoConfig.AllowOnlyFipsAlgorithms;
			}
			catch
			{
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005C88 File Offset: 0x00004088
		internal static byte[] u13W1UlZyQ(byte[] \u0020)
		{
			if (!yfXWvELOvL2o2L8Cui.r6UWsIpCOG())
			{
				return new MD5CryptoServiceProvider().ComputeHash(\u0020);
			}
			return yfXWvELOvL2o2L8Cui.AE6zOHFES(\u0020);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005CA8 File Offset: 0x000040A8
		private static uint EEiWSZshye(uint \u0020)
		{
			return (uint)"{11111-22222-10009-11112}".Length;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005CB4 File Offset: 0x000040B4
		[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static string EMFWjkef2v(int \u0020)
		{
			int num = 257;
			int count;
			for (;;)
			{
				int num2;
				byte[] array;
				int num3;
				byte[] array2;
				byte[] array3;
				uint num4;
				int num5;
				byte[] array4;
				int num6;
				int num7;
				int num8;
				uint num9;
				uint num10;
				uint num11;
				int num12;
				ICryptoTransform transform;
				int num13;
				int num14;
				byte[] array5;
				int num15;
				uint num16;
				uint num17;
				BinaryReader binaryReader;
				byte[] array6;
				int num18;
				byte[] publicKeyToken;
				SymmetricAlgorithm symmetricAlgorithm;
				int num19;
				uint num20;
				uint num21;
				int num22;
				switch (num)
				{
				case 0:
					goto IL_9C9;
				case 1:
					num2 = 7 + 60;
					num = 283;
					continue;
				case 2:
				{
					CryptoStream cryptoStream;
					cryptoStream.FlushFinalBlock();
					num = 95;
					continue;
				}
				case 3:
					array[18] = 105 + 22;
					num = 125;
					continue;
				case 4:
					array[7] = (byte)num3;
					num = 192;
					continue;
				case 5:
					num3 = 161 - 53;
					num = 384;
					if (false)
					{
						goto IL_B95;
					}
					continue;
				case 6:
					array2[8] = (byte)num2;
					num = 87;
					continue;
				case 7:
					array2[2] = (byte)num2;
					num = 49;
					continue;
				case 8:
					array2 = new byte[16];
					num = 104;
					continue;
				case 9:
					goto IL_444;
				case 10:
					array2[13] = (byte)num2;
					num = 320;
					continue;
				case 11:
					array[26] = 244 - 81;
					num = 206;
					continue;
				case 12:
					goto IL_1FCD;
				case 13:
					array3 = yfXWvELOvL2o2L8Cui.eRwWpn6YKy;
					num = 43;
					continue;
				case 14:
					goto IL_32E;
				case 15:
					num3 = 174 - 58;
					num = 194;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_2322;
				case 16:
					num4 = 0U;
					num = 294;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_3799;
					}
					continue;
				case 17:
					goto IL_1EFD;
				case 18:
					goto IL_C49;
				case 19:
					if (num5 > 0)
					{
						num = 285;
						continue;
					}
					goto IL_D31;
				case 20:
					array[25] = (byte)num3;
					num = 253;
					continue;
				case 21:
					array[30] = 75 + 92;
					num = 51;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_DA9;
					}
					continue;
				case 22:
					array[10] = 26 + 79;
					num = 258;
					continue;
				case 23:
					array[28] = 5 + 34;
					num = 77;
					if (false)
					{
						goto IL_26C8;
					}
					continue;
				case 24:
					num2 = 76 + 42;
					num = 171;
					continue;
				case 25:
					array[5] = 101 + 35;
					num = 140;
					continue;
				case 26:
					goto IL_21D2;
				case 27:
					goto IL_4D9;
				case 28:
					num3 = 42 + 46;
					num = 359;
					continue;
				case 29:
					array2[12] = (byte)num2;
					num = 370;
					if (false)
					{
						goto IL_2EC5;
					}
					continue;
				case 30:
					array[6] = 183 - 63;
					num = 290;
					continue;
				case 31:
					array[3] = 229 - 76;
					num = 113;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_2DFE;
					}
					continue;
				case 32:
					array[3] = (byte)num3;
					num = 279;
					continue;
				case 33:
					array2[9] = 82 + 78;
					num = 170;
					if (!true)
					{
						goto IL_204;
					}
					continue;
				case 34:
					num3 = 254 - 84;
					num = 392;
					if (!true)
					{
						goto IL_12B;
					}
					continue;
				case 35:
					yfXWvELOvL2o2L8Cui.eRwWpn6YKy = array4;
					num = 73;
					continue;
				case 36:
					goto IL_9B3;
				case 37:
					goto IL_2BE7;
				case 38:
					num3 = 183 + 64;
					num = 131;
					if (!true)
					{
						goto IL_2B84;
					}
					continue;
				case 39:
					goto IL_A44;
				case 40:
					num6 = 167 + 85;
					num = 118;
					continue;
				case 41:
				{
					MemoryStream memoryStream = new MemoryStream();
					num = 101;
					continue;
				}
				case 42:
					goto IL_3659;
				case 43:
					goto IL_B40;
				case 44:
					goto IL_3767;
				case 45:
					num3 = 115 - 13;
					num = 274;
					continue;
				case 46:
					goto IL_32E;
				case 47:
					goto IL_16A4;
				case 48:
				{
					CryptoStream cryptoStream;
					cryptoStream.Write(array3, 0, array3.Length);
					num = 2;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_846;
					}
					continue;
				}
				case 49:
					goto IL_16C;
				case 50:
					goto IL_E27;
				case 51:
					num3 = 88 - 67;
					num = 214;
					continue;
				case 52:
					num7++;
					num = 382;
					continue;
				case 53:
					array[1] = 26 + 86;
					num = 299;
					continue;
				case 54:
					array[8] = (byte)num3;
					num = 303;
					continue;
				case 55:
					array[22] = 204 - 68;
					num = 243;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_2773;
				case 56:
					goto IL_36A6;
				case 57:
					array4[num8 + 3] = (byte)((num9 & 4278190080U) >> 24);
					num = 226;
					continue;
				case 58:
					goto IL_B95;
				case 59:
					goto IL_2C6E;
				case 60:
					num3 = 73 + 105;
					num = 210;
					continue;
				case 61:
					goto IL_E39;
				case 62:
					goto IL_846;
				case 63:
					goto IL_2DFE;
				case 64:
					goto IL_D2C;
				case 65:
					num3 = 96 + 30;
					num = 138;
					continue;
				case 66:
					num10 <<= 8;
					num = 343;
					continue;
				case 67:
					array[23] = 178 - 59;
					num = 328;
					continue;
				case 68:
					num11 = 0U;
					num = 327;
					continue;
				case 69:
					num3 = 187 - 62;
					num = 120;
					continue;
				case 70:
					goto IL_34D6;
				case 71:
					array[10] = (byte)num3;
					num = 22;
					continue;
				case 72:
					goto IL_F29;
				case 73:
					goto IL_323E;
				case 74:
					array2[4] = 57 + 75;
					num = 352;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_2AA3;
				case 75:
				{
					MemoryStream memoryStream;
					memoryStream.Close();
					num = 80;
					continue;
				}
				case 76:
					num3 = 193 - 64;
					num = 379;
					continue;
				case 77:
					array[28] = 81 + 20;
					num = 281;
					continue;
				case 78:
					array[4] = 157 - 52;
					num = 232;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_3DA;
				case 79:
					goto IL_203B;
				case 80:
				{
					CryptoStream cryptoStream;
					cryptoStream.Close();
					num = 13;
					if (!true)
					{
						goto IL_8DB;
					}
					continue;
				}
				case 81:
					array2[5] = 165 - 55;
					num = 224;
					if (!true)
					{
						goto IL_35C6;
					}
					continue;
				case 82:
					num12++;
					num = 286;
					continue;
				case 83:
					goto IL_518;
				case 84:
					goto IL_34A;
				case 85:
					array[6] = 69 + 60;
					num = 276;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_1686;
				case 86:
					array[20] = 68 + 46;
					num = 129;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_2F0;
					}
					continue;
				case 87:
					num6 = 153 - 51;
					num = 213;
					continue;
				case 88:
					goto IL_1B1F;
				case 89:
					num6 = 120 + 93;
					num = 182;
					continue;
				case 90:
					num2 = 125 - 45;
					num = 132;
					if (false)
					{
						goto IL_176A;
					}
					continue;
				case 91:
					goto IL_5F6;
				case 92:
					array[9] = 122 + 47;
					num = 403;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_195F;
					}
					continue;
				case 93:
					num2 = 173 - 57;
					num = 342;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					break;
				case 94:
					goto IL_2AA3;
				case 95:
				{
					MemoryStream memoryStream;
					yfXWvELOvL2o2L8Cui.eRwWpn6YKy = memoryStream.ToArray();
					num = 75;
					continue;
				}
				case 96:
					if (num5 <= 0)
					{
						goto IL_2510;
					}
					num = 122;
					if (!true)
					{
						goto IL_266B;
					}
					continue;
				case 97:
					array[19] = 41 + 92;
					num = 142;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_C65;
				case 98:
					num2 = 49 + 45;
					num = 314;
					continue;
				case 99:
					array2[11] = (byte)num6;
					num = 89;
					continue;
				case 100:
					num6 = 192 - 64;
					num = 176;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_2FA8;
				case 101:
				{
					MemoryStream memoryStream;
					CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
					num = 48;
					continue;
				}
				case 102:
					if (num13 == num14 - 1)
					{
						num = 270;
						continue;
					}
					goto IL_22E8;
				case 103:
					goto IL_54C;
				case 104:
					goto IL_35C6;
				case 105:
					array2[12] = 63 + 8;
					num = 186;
					if (false)
					{
						goto IL_1729;
					}
					continue;
				case 106:
					goto IL_176A;
				case 107:
					goto IL_8DB;
				case 108:
					Array.Reverse(array5);
					num = 326;
					continue;
				case 109:
					num2 = 180 - 60;
					num = 110;
					continue;
				case 110:
					array2[9] = (byte)num2;
					num = 33;
					continue;
				case 111:
					num15 += 8;
					num = 377;
					continue;
				case 112:
					num8 = num13 * 4;
					num = 349;
					continue;
				case 113:
					goto IL_2076;
				case 114:
					num11 = num16;
					num = 358;
					continue;
				case 115:
					array[5] = 1 + 40;
					num = 355;
					continue;
				case 116:
					goto IL_311;
				case 117:
					array2[10] = 235 - 78;
					num = 315;
					continue;
				case 118:
					array2[3] = (byte)num6;
					num = 74;
					if (false)
					{
						goto IL_2B20;
					}
					continue;
				case 119:
					num3 = 183 - 61;
					num = 388;
					continue;
				case 120:
					goto IL_2F0;
				case 121:
					goto IL_DE7;
				case 122:
					goto IL_1FEE;
				case 123:
					goto IL_26C8;
				case 124:
					goto IL_2510;
				case 125:
					array[19] = 115 + 62;
					num = 70;
					continue;
				case 126:
					num3 = 70 - 65;
					num = 364;
					continue;
				case 127:
					array2[7] = (byte)num6;
					num = 268;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_C30;
					}
					continue;
				case 128:
					num3 = 120 + 88;
					num = 71;
					continue;
				case 129:
					num3 = 110 + 81;
					num = 372;
					continue;
				case 130:
					num3 = 142 - 78;
					num = 289;
					if (!true)
					{
						goto IL_3457;
					}
					continue;
				case 131:
					array[2] = (byte)num3;
					num = 116;
					continue;
				case 132:
					array2[4] = (byte)num2;
					num = 81;
					continue;
				case 133:
					goto IL_317F;
				case 134:
					goto IL_DA9;
				case 135:
					num3 = 185 - 61;
					num = 211;
					if (false)
					{
						goto IL_1F54;
					}
					continue;
				case 136:
					num3 = 22 + 14;
					num = 201;
					continue;
				case 137:
					num6 = 206 - 68;
					num = 127;
					continue;
				case 138:
					array[29] = (byte)num3;
					num = 237;
					continue;
				case 139:
					array[22] = (byte)num3;
					num = 390;
					continue;
				case 140:
					goto IL_1C3;
				case 141:
					array2[7] = 204 - 68;
					num = 307;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_2BE7;
				case 142:
					goto IL_222D;
				case 143:
					array2[9] = (byte)num2;
					num = 316;
					if (false)
					{
						goto IL_5F6;
					}
					continue;
				case 144:
					array2[3] = (byte)num6;
					num = 209;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_1840;
					}
					continue;
				case 145:
					array2[14] = 34 + 50;
					num = 391;
					continue;
				case 146:
					if (\u0020 != -1)
					{
						goto IL_B40;
					}
					num = 272;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_222D;
					}
					continue;
				case 147:
					array2[3] = (byte)num6;
					num = 40;
					continue;
				case 148:
					goto IL_32F5;
				case 149:
					num3 = 2 + 2;
					num = 198;
					continue;
				case 150:
					num3 = 56 + 60;
					num = 402;
					continue;
				case 151:
					goto IL_2B84;
				case 152:
					goto IL_2D04;
				case 153:
					num6 = 118 - 36;
					num = 354;
					continue;
				case 154:
					goto IL_28B0;
				case 155:
					array[29] = 251 - 83;
					num = 383;
					continue;
				case 156:
					array[0] = 176 - 58;
					num = 381;
					continue;
				case 157:
					array[7] = (byte)num3;
					num = 399;
					continue;
				case 158:
					array2[1] = (byte)num6;
					num = 245;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_1F98;
					}
					continue;
				case 159:
					goto IL_478;
				case 160:
					num10 = (uint)((int)array3[(int)((UIntPtr)(num17 + 3U))] << 24 | (int)array3[(int)((UIntPtr)(num17 + 2U))] << 16 | (int)array3[(int)((UIntPtr)(num17 + 1U))] << 8 | (int)array3[(int)((UIntPtr)num17)]);
					num = 14;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_34A;
				case 161:
					goto IL_2638;
				case 162:
					array2[5] = (byte)num6;
					num = 317;
					if (!true)
					{
						goto IL_1C3;
					}
					continue;
				case 163:
					goto IL_26E5;
				case 164:
					goto IL_CA2;
				case 165:
					array[15] = (byte)num3;
					num = 217;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_6BA;
				case 166:
					num3 = 17 + 50;
					num = 221;
					continue;
				case 167:
					goto IL_2EC5;
				case 168:
					binaryReader.Close();
					num = 61;
					continue;
				case 169:
					goto IL_2D04;
				case 170:
					num2 = 93 - 62;
					num = 143;
					continue;
				case 171:
					array2[14] = (byte)num2;
					num = 393;
					if (!true)
					{
						goto IL_2285;
					}
					continue;
				case 172:
					array[31] = 80 - 79;
					num = 225;
					if (false)
					{
						goto IL_B23;
					}
					continue;
				case 173:
					num6 = 198 - 66;
					num = 63;
					continue;
				case 174:
					goto IL_195F;
				case 175:
					num3 = 226 - 75;
					num = 185;
					continue;
				case 176:
					goto IL_495;
				case 177:
					num6 = 70 + 31;
					num = 158;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_3726;
					}
					continue;
				case 178:
					goto IL_3605;
				case 179:
					array[20] = (byte)num3;
					num = 150;
					continue;
				case 180:
					array[9] = (byte)num3;
					num = 128;
					continue;
				case 181:
					array[21] = 64 + 122;
					num = 293;
					continue;
				case 182:
					array2[11] = (byte)num6;
					num = 228;
					continue;
				case 183:
					goto IL_23F;
				case 184:
					array2[15] = 230 - 76;
					num = 401;
					if (false)
					{
						goto IL_29BD;
					}
					continue;
				case 185:
					array[0] = (byte)num3;
					num = 156;
					continue;
				case 186:
					num2 = 59 + 21;
					num = 133;
					continue;
				case 187:
					array2[0] = 15 + 77;
					num = 173;
					continue;
				case 188:
					num3 = 190 - 63;
					num = 191;
					continue;
				case 189:
					array2[14] = (byte)num6;
					num = 24;
					continue;
				case 190:
					array[31] = (byte)num3;
					num = 313;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_2909;
					}
					continue;
				case 191:
					array[25] = (byte)num3;
					num = 88;
					if (false)
					{
						goto IL_378;
					}
					continue;
				case 192:
					num3 = 155 - 51;
					num = 161;
					continue;
				case 193:
					num18 = array6.Length / 4;
					num = 84;
					continue;
				case 194:
					array[13] = (byte)num3;
					num = 215;
					continue;
				case 195:
					array[13] = 54 + 81;
					num = 130;
					continue;
				case 196:
					array[29] = 221 - 73;
					num = 266;
					if (false)
					{
						goto IL_444;
					}
					continue;
				case 197:
					array[14] = 61 + 81;
					num = 329;
					continue;
				case 198:
					array[11] = (byte)num3;
					num = 386;
					continue;
				case 199:
					goto IL_1A1A;
				case 200:
					array[29] = (byte)num3;
					num = 65;
					continue;
				case 201:
					array[27] = (byte)num3;
					num = 353;
					continue;
				case 202:
					array[15] = 18 + 40;
					num = 56;
					continue;
				case 203:
					num2 = 215 - 96;
					num = 29;
					continue;
				case 204:
					num3 = 22 + 80;
					num = 183;
					continue;
				case 205:
					num3 = 207 - 69;
					num = 199;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_32F5;
					}
					continue;
				case 206:
					array[26] = 187 - 62;
					num = 151;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_34D6;
				case 207:
					array5[11] = publicKeyToken[5];
					num = 248;
					continue;
				case 208:
					goto IL_1DE0;
				case 209:
					num6 = 38 + 49;
					num = 147;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_54C;
				case 210:
					array[6] = (byte)num3;
					num = 85;
					continue;
				case 211:
					array[21] = (byte)num3;
					num = 126;
					continue;
				case 212:
					array2[6] = (byte)num6;
					num = 363;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_2386;
					}
					continue;
				case 213:
					break;
				case 214:
					array[30] = (byte)num3;
					goto IL_32F5;
				case 215:
					num3 = 126 - 42;
					num = 37;
					if (!true)
					{
						goto IL_4D9;
					}
					continue;
				case 216:
					goto IL_2CE1;
				case 217:
					goto IL_1729;
				case 218:
					goto IL_23C3;
				case 219:
					goto IL_2A5;
				case 220:
					num6 = 186 - 62;
					num = 310;
					continue;
				case 221:
					array[2] = (byte)num3;
					num = 38;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_317F;
				case 222:
					array[11] = (byte)num3;
					num = 149;
					continue;
				case 223:
					num3 = 132 - 44;
					num = 62;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_189A;
				case 224:
					goto IL_2FC3;
				case 225:
					array6 = array;
					num = 8;
					continue;
				case 226:
					goto IL_1B3C;
				case 227:
					array4[num8] = (byte)(num9 & 255U);
					num = 12;
					continue;
				case 228:
					num6 = 144 - 79;
					num = 360;
					continue;
				case 229:
					num3 = 62 + 121;
					num = 17;
					continue;
				case 230:
					num2 = 131 - 43;
					num = 397;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_CC5;
				case 231:
					goto IL_2B20;
				case 232:
					num3 = 28 + 73;
					num = 369;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_19BE;
					}
					continue;
				case 233:
					array[23] = (byte)num3;
					num = 26;
					continue;
				case 234:
					array[12] = (byte)num3;
					num = 278;
					if (false)
					{
						goto IL_1A1A;
					}
					continue;
				case 235:
					num6 = 216 - 72;
					num = 265;
					if (!true)
					{
						goto IL_1EFD;
					}
					continue;
				case 236:
					goto IL_2C92;
				case 237:
					num3 = 12 + 117;
					num = 42;
					continue;
				case 238:
					array2[8] = 118 + 121;
					num = 262;
					if (false)
					{
						goto IL_22C4;
					}
					continue;
				case 239:
					array2[6] = 85 + 83;
					num = 220;
					continue;
				case 240:
				case 352:
					num2 = 109 + 37;
					num = 324;
					continue;
				case 241:
					num3 = 137 - 45;
					num = 371;
					continue;
				case 242:
					goto IL_F3A;
				case 243:
					goto IL_1F54;
				case 244:
					array4 = new byte[array3.Length];
					num = 193;
					continue;
				case 245:
					goto IL_29BD;
				case 246:
					num3 = 137 - 45;
					num = 178;
					continue;
				case 247:
					goto IL_98B;
				case 248:
					array5[13] = publicKeyToken[6];
					num = 271;
					if (!true)
					{
						goto IL_1FCD;
					}
					continue;
				case 249:
					goto IL_D05;
				case 250:
					goto IL_2FA8;
				case 251:
					array3 = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
					num = 168;
					if (!true)
					{
						goto IL_2638;
					}
					continue;
				case 252:
					array[18] = 102 + 8;
					num = 3;
					continue;
				case 253:
					array[25] = 62 + 123;
					num = 255;
					continue;
				case 254:
					goto IL_16E2;
				case 255:
					array[25] = 189 - 108;
					num = 376;
					continue;
				case 256:
					goto IL_35E4;
				case 257:
					if (yfXWvELOvL2o2L8Cui.eRwWpn6YKy.Length == 0)
					{
						num = 277;
						continue;
					}
					goto IL_323E;
				case 258:
					array[10] = 48 - 41;
					num = 287;
					continue;
				case 259:
					array2[8] = 80 + 43;
					num = 301;
					continue;
				case 260:
					num3 = 237 - 79;
					num = 18;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_16E2;
					}
					continue;
				case 261:
					array2[0] = 87 - 32;
					num = 1;
					continue;
				case 262:
					array2[9] = 194 - 64;
					num = 109;
					continue;
				case 263:
					num6 = 123 - 120;
					num = 212;
					continue;
				case 264:
					array[16] = 72 + 80;
					num = 368;
					continue;
				case 265:
					goto IL_33D7;
				case 266:
					array[29] = 189 - 63;
					num = 346;
					continue;
				case 267:
					array[4] = 72 + 69;
					num = 396;
					if (false)
					{
						goto IL_2076;
					}
					continue;
				case 268:
					num6 = 62 - 60;
					num = 350;
					continue;
				case 269:
					goto IL_3799;
				case 270:
					if (num5 > 0)
					{
						num = 236;
						continue;
					}
					goto IL_22E8;
				case 271:
					array5[15] = publicKeyToken[7];
					num = 50;
					continue;
				case 272:
					symmetricAlgorithm = yfXWvELOvL2o2L8Cui.YVnWVr435Y();
					num = 375;
					continue;
				case 273:
					goto IL_2285;
				case 274:
					goto IL_2386;
				case 275:
					array[8] = 130 - 113;
					num = 92;
					continue;
				case 276:
					array[6] = 96 + 115;
					num = 30;
					continue;
				case 277:
					goto IL_2909;
				case 278:
					goto IL_B23;
				case 279:
					num3 = 48 + 9;
					num = 47;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_26E5;
				case 280:
					array[12] = (byte)num3;
					num = 15;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_23C3;
					}
					continue;
				case 281:
					goto IL_2797;
				case 282:
					num19++;
					num = 169;
					continue;
				case 283:
					goto IL_2322;
				case 284:
					goto IL_1686;
				case 285:
					num20 = (num11 ^ num10);
					num = 378;
					continue;
				case 286:
					goto IL_518;
				case 287:
					array[11] = 140 - 46;
					num = 5;
					continue;
				case 288:
					array[29] = (byte)num3;
					num = 196;
					continue;
				case 289:
					array[13] = (byte)num3;
					num = 197;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_35C6;
				case 290:
					num3 = 9 + 20;
					num = 157;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_2CE1;
					}
					continue;
				case 291:
					array2[1] = (byte)num6;
					num = 164;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_D2C;
				case 292:
					array[24] = 143 - 47;
					num = 231;
					continue;
				case 293:
					array[21] = 234 - 78;
					num = 135;
					if (!true)
					{
						goto IL_D05;
					}
					continue;
				case 294:
					goto IL_31FB;
				case 295:
					array[16] = 179 - 59;
					num = 264;
					continue;
				case 296:
					goto IL_3726;
				case 297:
					array[17] = 24 - 12;
					num = 34;
					continue;
				case 298:
					goto IL_203B;
				case 299:
					num3 = 39 + 35;
					num = 361;
					if (!true)
					{
						goto IL_3767;
					}
					continue;
				case 300:
					goto IL_189A;
				case 301:
					goto IL_21F6;
				case 302:
					goto IL_C30;
				case 303:
					num3 = 161 - 53;
					num = 27;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_3659;
				case 304:
					goto IL_3457;
				case 305:
				case 389:
					goto IL_3DA;
				case 306:
					array[6] = (byte)num3;
					num = 60;
					continue;
				case 307:
					goto IL_19E0;
				case 308:
					array[17] = (byte)num3;
					num = 297;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_F3A;
				case 309:
					array2[0] = 194 - 64;
					num = 261;
					continue;
				case 310:
					array2[6] = (byte)num6;
					num = 263;
					continue;
				case 311:
					if (publicKeyToken.Length > 0)
					{
						num = 323;
						continue;
					}
					goto IL_E27;
				case 312:
					array[4] = (byte)num3;
					num = 78;
					continue;
				case 313:
					goto IL_2773;
				case 314:
					array2[8] = (byte)num2;
					num = 259;
					continue;
				case 315:
					IL_D47:
					num2 = 165 - 55;
					num = 300;
					continue;
				case 316:
					array2[10] = 1 + 48;
					num = 117;
					continue;
				case 317:
					array2[5] = 112 + 25;
					num = 239;
					if (!true)
					{
						goto IL_1C1F;
					}
					continue;
				case 318:
					array[3] = (byte)num3;
					num = 267;
					continue;
				case 319:
					array[4] = 179 + 49;
					num = 337;
					continue;
				case 320:
					goto IL_2C4A;
				case 321:
					num4 = (uint)((int)array6[(int)((UIntPtr)(num17 + 3U))] << 24 | (int)array6[(int)((UIntPtr)(num17 + 2U))] << 16 | (int)array6[(int)((UIntPtr)(num17 + 1U))] << 8 | (int)array6[(int)((UIntPtr)num17)]);
					num = 218;
					continue;
				case 322:
					array2[7] = (byte)num6;
					num = 137;
					continue;
				case 323:
					goto IL_461;
				case 324:
					array2[4] = (byte)num2;
					num = 90;
					continue;
				case 325:
					num3 = 208 - 69;
					num = 208;
					continue;
				case 326:
					goto IL_22C4;
				case 327:
					goto IL_1C1F;
				case 328:
					IL_22FE:
					array[23] = 155 - 85;
					num = 296;
					if (false)
					{
						goto IL_2322;
					}
					continue;
				case 329:
					array[14] = 194 - 64;
					num = 325;
					continue;
				case 330:
					goto IL_3113;
				case 331:
					num21 <<= 8;
					num = 111;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_1686;
				case 332:
					num14 = array3.Length / 4;
					num = 244;
					continue;
				case 333:
					goto IL_266B;
				case 334:
					array[0] = (byte)num3;
					num = 373;
					continue;
				case 335:
					num6 = 74 + 8;
					num = 385;
					continue;
				case 336:
					num15 = 0;
					num = 102;
					continue;
				case 337:
					array[5] = 74 + 12;
					num = 39;
					continue;
				case 338:
					array2[0] = (byte)num6;
					num = 187;
					if (false)
					{
						goto IL_3113;
					}
					continue;
				case 339:
					array4[num8 + 2] = (byte)((num9 & 16711680U) >> 16);
					num = 57;
					continue;
				case 340:
					goto IL_34FE;
				case 341:
					num2 = 46 + 92;
					num = 44;
					continue;
				case 342:
					array2[5] = (byte)num2;
					num = 395;
					continue;
				case 343:
					goto IL_7D9;
				case 344:
					array2[8] = (byte)num6;
					num = 284;
					continue;
				case 345:
					num3 = 232 - 77;
					num = 312;
					continue;
				case 346:
					num3 = 43 + 36;
					num = 200;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_D05;
				case 347:
					array[20] = (byte)num3;
					num = 86;
					continue;
				case 348:
					num6 = 163 - 75;
					num = 291;
					continue;
				case 349:
					num17 = (uint)(num22 * 4);
					num = 321;
					continue;
				case 350:
					array2[7] = (byte)num6;
					num = 98;
					continue;
				case 351:
					array[17] = (byte)num3;
					num = 123;
					continue;
				case 353:
					array[27] = 182 - 60;
					num = 59;
					continue;
				case 354:
					goto IL_E0B;
				case 355:
					goto IL_2094;
				case 356:
					goto IL_6BA;
				case 357:
					num3 = 253 - 84;
					num = 222;
					continue;
				case 358:
					goto IL_378;
				case 359:
					goto IL_C65;
				case 360:
					array2[11] = (byte)num6;
					num = 254;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_31FB;
					}
					continue;
				case 361:
					goto IL_3313;
				case 362:
					array[16] = 15 + 17;
					num = 295;
					if (false)
					{
						goto IL_A44;
					}
					continue;
				case 363:
					array2[7] = 219 - 73;
					num = 141;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_21D2;
					}
					continue;
				case 364:
					array[21] = (byte)num3;
					num = 223;
					continue;
				case 365:
					num6 = 67 + 74;
					num = 99;
					if (!true)
					{
						goto IL_F29;
					}
					continue;
				case 366:
					num3 = 129 - 43;
					num = 308;
					continue;
				case 367:
					num3 = 253 - 84;
					num = 404;
					continue;
				case 368:
					num3 = 247 - 82;
					num = 351;
					continue;
				case 369:
					array[4] = (byte)num3;
					num = 319;
					continue;
				case 370:
					goto IL_2892;
				case 371:
					array[2] = (byte)num3;
					num = 174;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_33D7;
					}
					continue;
				case 372:
					array[20] = (byte)num3;
					num = 398;
					continue;
				case 373:
					num3 = 151 - 75;
					num = 134;
					if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						continue;
					}
					goto IL_98B;
				case 374:
					goto IL_1F98;
				case 375:
					symmetricAlgorithm.Mode = CipherMode.CBC;
					num = 273;
					continue;
				case 376:
					array[26] = 49 + 73;
					num = 11;
					continue;
				case 377:
					goto IL_2751;
				case 378:
					num19 = 0;
					num = 152;
					continue;
				case 379:
					array[19] = (byte)num3;
					num = 97;
					continue;
				case 380:
					goto IL_12B;
				case 381:
					num3 = 185 - 61;
					num = 334;
					continue;
				case 382:
					goto IL_667;
				case 383:
					num3 = 195 - 65;
					num = 288;
					if (!true)
					{
						goto IL_23F;
					}
					continue;
				case 384:
					array[11] = (byte)num3;
					num = 357;
					continue;
				case 385:
					array2[1] = (byte)num6;
					num = 348;
					continue;
				case 386:
					array[11] = 115 - 51;
					num = 119;
					if (!true)
					{
						goto IL_16C;
					}
					continue;
				case 387:
					num3 = 107 + 124;
					num = 165;
					continue;
				case 388:
					array[12] = (byte)num3;
					num = 249;
					continue;
				case 390:
					num3 = 224 - 74;
					num = 233;
					if (!yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
					{
						goto IL_DE7;
					}
					continue;
				case 391:
					num6 = 22 + 8;
					num = 189;
					continue;
				case 392:
					array[18] = (byte)num3;
					num = 252;
					continue;
				case 393:
					goto IL_19BE;
				case 394:
					goto IL_224B;
				case 395:
					goto IL_204;
				case 396:
					array[4] = 185 - 61;
					num = 345;
					if (false)
					{
						goto IL_2C4A;
					}
					continue;
				case 397:
					goto IL_1840;
				case 398:
					array[20] = 154 + 71;
					num = 181;
					continue;
				case 399:
					num3 = 94 + 45;
					num = 4;
					if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						continue;
					}
					goto IL_22C4;
				case 400:
					array2[14] = 156 + 33;
					num = 100;
					continue;
				case 401:
					num2 = 40 + 43;
					num = 94;
					continue;
				case 402:
					array[20] = (byte)num3;
					num = 163;
					if (yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
					{
						goto IL_CA2;
					}
					continue;
				case 403:
					array[9] = 216 - 72;
					num = 380;
					if (!true)
					{
						goto IL_2A5;
					}
					continue;
				case 404:
					goto IL_CC5;
				case 405:
					goto IL_37DC;
				default:
					num = 148;
					continue;
				}
				array2[8] = (byte)num6;
				num = 238;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				goto IL_461;
				IL_12B:
				num3 = 114 - 84;
				num = 180;
				continue;
				IL_16C:
				num2 = 164 - 124;
				num = 159;
				continue;
				IL_1C3:
				num3 = 71 + 40;
				num = 306;
				continue;
				IL_204:
				num6 = 109 + 60;
				num = 162;
				continue;
				IL_23F:
				array[0] = (byte)num3;
				num = 175;
				continue;
				IL_2A5:
				array[15] = 172 - 57;
				num = 387;
				continue;
				IL_2F0:
				array[7] = (byte)num3;
				num = 394;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				IL_311:
				num3 = 195 - 65;
				num = 32;
				continue;
				IL_32E:
				num16 = num11;
				num = 68;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				goto IL_36A6;
				IL_34A:
				num11 = 0U;
				num = 16;
				continue;
				IL_378:
				if (num13 == num14 - 1)
				{
					num = 19;
					continue;
				}
				goto IL_D31;
				IL_3DA:
				array2[13] = 97 - 93;
				num = 145;
				continue;
				IL_444:
				num3 = 242 - 80;
				num = 54;
				continue;
				IL_461:
				array5[1] = publicKeyToken[0];
				num = 242;
				if (true)
				{
					continue;
				}
				IL_478:
				array2[2] = (byte)num2;
				num = 216;
				if (!true)
				{
					goto IL_495;
				}
				continue;
				IL_D05:
				num3 = 41 + 110;
				num = 234;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				goto IL_478;
				IL_495:
				array2[15] = (byte)num6;
				num = 184;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				goto IL_1B1F;
				IL_4D9:
				array[8] = (byte)num3;
				num = 275;
				continue;
				IL_518:
				if (num12 >= num5)
				{
					num = 46;
					continue;
				}
				if (num12 > 0)
				{
					num = 66;
					continue;
				}
				goto IL_7D9;
				IL_54C:
				num12 = 0;
				num = 83;
				if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
				{
					continue;
				}
				goto IL_2DFE;
				IL_5F6:
				if (publicKeyToken != null)
				{
					num = 311;
					continue;
				}
				goto IL_E27;
				IL_667:
				if (num7 >= array5.Length)
				{
					num = 146;
					continue;
				}
				array6[num7] ^= array5[num7];
				num = 52;
				continue;
				IL_6BA:
				goto IL_667;
				IL_7D9:
				num10 |= (uint)array3[array3.Length - (1 + num12)];
				num = 82;
				continue;
				IL_846:
				array[22] = (byte)num3;
				num = 55;
				continue;
				IL_8DB:
				num2 = 93 + 15;
				num = 7;
				continue;
				IL_98B:
				array[19] = 54 + 117;
				num = 76;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				IL_9B3:
				num11 += num4;
				num = 103;
				if (!false)
				{
					continue;
				}
				IL_9C9:
				num6 = 14 + 11;
				num = 144;
				continue;
				IL_A44:
				array[5] = 138 - 46;
				num = 115;
				continue;
				IL_B23:
				num3 = 207 + 33;
				num = 280;
				continue;
				IL_B40:
				num5 = array3.Length % 4;
				num = 332;
				continue;
				IL_B95:
				array2[11] = 151 - 50;
				num = 330;
				continue;
				IL_C30:
				array5 = array2;
				num = 108;
				if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
				{
					continue;
				}
				IL_C49:
				array[19] = (byte)num3;
				num = 247;
				continue;
				IL_C65:
				array[28] = (byte)num3;
				num = 23;
				continue;
				IL_CA2:
				array2[2] = 218 - 72;
				num = 230;
				continue;
				IL_CC5:
				array[28] = (byte)num3;
				num = 28;
				continue;
				IL_D31:
				num9 = (num11 ^ num10);
				num = 227;
				if (false)
				{
					goto IL_D47;
				}
				continue;
				IL_DA9:
				array[0] = (byte)num3;
				num = 53;
				continue;
				IL_DE7:
				array[28] = 139 - 46;
				num = 367;
				if (true)
				{
					continue;
				}
				IL_E0B:
				array2[15] = (byte)num6;
				num = 302;
				continue;
				IL_E27:
				num7 = 0;
				num = 356;
				if (true)
				{
					continue;
				}
				IL_E39:
				array = new byte[32];
				num = 204;
				continue;
				IL_F29:
				num13 = 0;
				num = 79;
				continue;
				IL_F3A:
				array5[3] = publicKeyToken[1];
				num = 167;
				continue;
				IL_1686:
				num2 = 25 + 51;
				num = 6;
				if (!false)
				{
					continue;
				}
				IL_16A4:
				array[3] = (byte)num3;
				num = 31;
				continue;
				IL_16E2:
				array2[12] = 66 + 32;
				num = 105;
				continue;
				IL_1729:
				array[16] = 66 + 69;
				num = 362;
				continue;
				IL_176A:
				array5[9] = publicKeyToken[4];
				num = 207;
				continue;
				IL_1840:
				array2[2] = (byte)num2;
				num = 107;
				continue;
				IL_2D04:
				if (num19 >= num5)
				{
					num = 64;
					continue;
				}
				if (num19 > 0)
				{
					num = 331;
					continue;
				}
				goto IL_2751;
				IL_189A:
				array2[10] = (byte)num2;
				num = 341;
				continue;
				IL_195F:
				array[2] = 2 + 27;
				num = 166;
				continue;
				IL_19BE:
				num2 = 157 - 52;
				num = 333;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				IL_19E0:
				num6 = 18 + 71;
				num = 322;
				continue;
				IL_1A1A:
				array[15] = (byte)num3;
				num = 219;
				continue;
				IL_203B:
				if (num13 >= num14)
				{
					num = 35;
					continue;
				}
				num22 = num13 % num18;
				num = 112;
				continue;
				IL_1B1F:
				num3 = 70 + 68;
				num = 20;
				continue;
				IL_1B3C:
				num13++;
				num = 298;
				continue;
				IL_D2C:
				goto IL_1B3C;
				IL_1C1F:
				uint num23 = num16;
				uint num24 = num16;
				uint num25 = 617425451U;
				uint num26 = num24;
				uint num27 = 691938057U;
				uint num28 = 1012308669U;
				uint num29 = 919212846U;
				ulong num30 = (ulong)(1333135978U * num28);
				if (num30 == 0UL)
				{
					num30 -= 1UL;
				}
				num25 = (uint)((ulong)(num25 * num25) % num30);
				ulong num31 = 2101264876UL;
				num31 |= 1UL;
				num27 = (uint)((ulong)(num27 * num27) % num31);
				uint num32 = num25 + num25 + 331726679U;
				uint num33 = num28 & 252645135U;
				uint num34 = num28 & 4042322160U;
				num33 = (num33 >> 4 | num34 << 4) + num25;
				num28 = (num28 << 15 | num28 >> 17);
				num27 = 50772U * (num27 & 8191U) + (num27 >> 13);
				num25 = 366701U * (num25 & 8191U) - (num25 >> 13);
				num25 = 32749U * num25 - num27;
				num26 ^= num26 << 2;
				num26 += num32;
				num26 ^= num26 << 7;
				num26 += num28;
				num26 ^= num26 >> 7;
				num26 += num29;
				num26 = ((num32 << 21) + num27 ^ num32) - num26;
				num16 = num23 + (uint)num26;
				num = 114;
				if (!false)
				{
					continue;
				}
				IL_1DE0:
				array[14] = (byte)num3;
				num = 229;
				continue;
				IL_1EFD:
				array[14] = (byte)num3;
				num = 246;
				continue;
				IL_1F54:
				array[22] = 170 - 56;
				num = 374;
				continue;
				IL_1F98:
				num3 = 102 + 109;
				num = 139;
				continue;
				IL_1FCD:
				array4[num8 + 1] = (byte)((num9 & 65280U) >> 8);
				num = 339;
				if (true)
				{
					continue;
				}
				IL_1FEE:
				num14++;
				num = 124;
				continue;
				IL_2076:
				num3 = 149 + 81;
				num = 318;
				if (true)
				{
					continue;
				}
				IL_2094:
				array[5] = 81 + 83;
				num = 25;
				continue;
				IL_21D2:
				array[23] = 89 + 30;
				num = 67;
				if (!false)
				{
					continue;
				}
				IL_21F6:
				num6 = 190 - 63;
				num = 344;
				continue;
				IL_222D:
				num3 = 86 + 20;
				num = 179;
				if (!false)
				{
					continue;
				}
				IL_224B:
				num3 = 195 + 0;
				num = 340;
				continue;
				IL_2285:
				transform = symmetricAlgorithm.CreateDecryptor(array6, array5);
				num = 41;
				continue;
				IL_22C4:
				publicKeyToken = yfXWvELOvL2o2L8Cui.aBNWB8CjtP.GetName().GetPublicKeyToken();
				num = 91;
				continue;
				IL_22E8:
				num11 += num4;
				num = 304;
				if (!true)
				{
					goto IL_22FE;
				}
				continue;
				IL_2322:
				array2[1] = (byte)num2;
				num = 177;
				continue;
				IL_2386:
				array[1] = (byte)num3;
				num = 241;
				continue;
				IL_23C3:
				num21 = 255U;
				num = 336;
				continue;
				IL_2510:
				num17 = 0U;
				num = 72;
				continue;
				IL_2638:
				array[7] = (byte)num3;
				num = 69;
				continue;
				IL_266B:
				array2[14] = (byte)num2;
				num = 400;
				continue;
				IL_26C8:
				num3 = 63 + 8;
				num = 256;
				continue;
				IL_26E5:
				num3 = 13 + 83;
				num = 347;
				continue;
				IL_2751:
				array4[num8 + num19] = (byte)((num20 & num21) >> num15);
				num = 282;
				continue;
				IL_2773:
				array[31] = 245 - 81;
				num = 172;
				if (!false)
				{
					continue;
				}
				IL_2797:
				array[28] = 222 - 113;
				num = 155;
				continue;
				IL_2892:
				num2 = 68 + 23;
				num = 10;
				if (false)
				{
					goto IL_28B0;
				}
				continue;
				IL_3659:
				array[30] = (byte)num3;
				num = 21;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				goto IL_2892;
				IL_28B0:
				binaryReader.BaseStream.Position = 0L;
				num = 251;
				continue;
				IL_2909:
				binaryReader = new BinaryReader(yfXWvELOvL2o2L8Cui.aBNWB8CjtP.GetManifestResourceStream("FDtD6CM7lW0emtZuxG.opmEehY9dQsUVMymwj"));
				num = 154;
				continue;
				IL_29BD:
				num2 = 194 - 64;
				num = 269;
				continue;
				IL_2AA3:
				array2[15] = (byte)num2;
				num = 153;
				continue;
				IL_2B20:
				array[24] = 93 - 29;
				num = 188;
				continue;
				IL_2B84:
				array[26] = 120 - 24;
				num = 136;
				continue;
				IL_2BE7:
				array[13] = (byte)num3;
				num = 195;
				continue;
				IL_2C4A:
				array2[13] = 106 + 100;
				num = 389;
				if (!false)
				{
					continue;
				}
				IL_2C6E:
				array[27] = 189 - 76;
				num = 121;
				if (!false)
				{
					continue;
				}
				IL_2C92:
				num10 = 0U;
				num = 36;
				continue;
				IL_2CE1:
				array2[3] = 192 - 64;
				num = 0;
				continue;
				IL_2DFE:
				array2[0] = (byte)num6;
				num = 309;
				continue;
				IL_2EC5:
				array5[5] = publicKeyToken[2];
				num = 250;
				continue;
				IL_2FA8:
				array5[7] = publicKeyToken[3];
				num = 106;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				IL_2FC3:
				array2[5] = 241 - 80;
				num = 93;
				continue;
				IL_3113:
				array2[11] = 235 - 78;
				num = 365;
				continue;
				IL_317F:
				array2[12] = (byte)num2;
				num = 203;
				continue;
				IL_31FB:
				num10 = 0U;
				num = 96;
				continue;
				IL_323E:
				count = BitConverter.ToInt32(yfXWvELOvL2o2L8Cui.eRwWpn6YKy, \u0020);
				num = 405;
				continue;
				IL_32F5:
				num3 = 6 + 90;
				num = 190;
				if (!false)
				{
					continue;
				}
				IL_3313:
				array[1] = (byte)num3;
				num = 45;
				continue;
				IL_33D7:
				array2[11] = (byte)num6;
				num = 58;
				continue;
				IL_3457:
				num17 = (uint)num8;
				num = 160;
				continue;
				IL_34D6:
				array[19] = 60 + 16;
				num = 260;
				if (yfXWvELOvL2o2L8Cui.tCbiWj6s4wl3bxKwGL())
				{
					continue;
				}
				IL_34FE:
				array[7] = (byte)num3;
				num = 9;
				continue;
				IL_35C6:
				num6 = 120 + 61;
				num = 338;
				if (!false)
				{
					continue;
				}
				IL_35E4:
				array[17] = (byte)num3;
				num = 366;
				if (!yfXWvELOvL2o2L8Cui.UKtssTq82oEAtklQ7K())
				{
					continue;
				}
				IL_3605:
				array[15] = (byte)num3;
				num = 202;
				continue;
				IL_36A6:
				array[15] = 229 - 76;
				num = 205;
				continue;
				IL_3726:
				array[24] = 26 + 8;
				num = 292;
				continue;
				IL_3767:
				array2[10] = (byte)num2;
				num = 235;
				continue;
				IL_3799:
				array2[1] = (byte)num2;
				num = 335;
			}
			try
			{
				IL_37DC:
				return Encoding.Unicode.GetString(yfXWvELOvL2o2L8Cui.eRwWpn6YKy, \u0020 + 4, count);
			}
			catch
			{
			}
			return "";
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000094D8 File Offset: 0x000078D8
		[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
		internal static string uOiWbKBQDS(string \u0020)
		{
			"{11111-22222-50001-00000}".Trim();
			byte[] array = Convert.FromBase64String(\u0020);
			return Encoding.Unicode.GetString(array, 0, array.Length);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00009508 File Offset: 0x00007908
		private static int T5PWJN3tIw()
		{
			return 5;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000950C File Offset: 0x0000790C
		private static void X0mWgDBDLn()
		{
			try
			{
				RSACryptoServiceProvider.UseMachineKeyStore = true;
			}
			catch
			{
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000953C File Offset: 0x0000793C
		private static Delegate X4xWNVsgQE(IntPtr \u0020, Type \u0020)
		{
			return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[]
			{
				typeof(IntPtr),
				typeof(Type)
			}).Invoke(null, new object[]
			{
				\u0020,
				\u0020
			});
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000095A0 File Offset: 0x000079A0
		internal static object IoLWDRrb3O(object \u0020)
		{
			try
			{
				if (File.Exists(((Assembly)\u0020).Location))
				{
					return ((Assembly)\u0020).Location;
				}
			}
			catch
			{
			}
			try
			{
				if (File.Exists(((Assembly)\u0020).GetName().CodeBase.ToString().Replace("file:///", "")))
				{
					return ((Assembly)\u0020).GetName().CodeBase.ToString().Replace("file:///", "");
				}
			}
			catch
			{
			}
			try
			{
				if (File.Exists(\u0020.GetType().GetProperty("Location").GetValue(\u0020, new object[0]).ToString()))
				{
					return \u0020.GetType().GetProperty("Location").GetValue(\u0020, new object[0]).ToString();
				}
			}
			catch
			{
			}
			return "";
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000096D0 File Offset: 0x00007AD0
		[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
		private static byte[] hVIWowJVZw(string \u0020)
		{
			byte[] array;
			using (FileStream fileStream = new FileStream(\u0020, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				int num = 0;
				long length = fileStream.Length;
				int i = (int)length;
				array = new byte[i];
				while (i > 0)
				{
					int num2 = fileStream.Read(array, num, i);
					num += num2;
					i -= num2;
				}
			}
			return array;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00009744 File Offset: 0x00007B44
		[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
		private static byte[] fk3WEleEH9(byte[] \u0020)
		{
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = yfXWvELOvL2o2L8Cui.YVnWVr435Y();
			symmetricAlgorithm.Key = new byte[]
			{
				172,
				167,
				84,
				223,
				173,
				0,
				130,
				15,
				156,
				54,
				135,
				25,
				165,
				193,
				25,
				72,
				27,
				40,
				29,
				132,
				94,
				47,
				117,
				12,
				108,
				38,
				66,
				2,
				85,
				229,
				83,
				141
			};
			symmetricAlgorithm.IV = new byte[]
			{
				15,
				18,
				64,
				202,
				216,
				168,
				87,
				10,
				228,
				248,
				66,
				244,
				113,
				140,
				127,
				33
			};
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(\u0020, 0, \u0020.Length);
			cryptoStream.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000097B4 File Offset: 0x00007BB4
		private byte[] un0W2g5hB2()
		{
			return null;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000097C4 File Offset: 0x00007BC4
		private byte[] kaFWmQlfuD()
		{
			return null;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000097D4 File Offset: 0x00007BD4
		private byte[] mFcWLhYHfv()
		{
			string text = "{11111-22222-20001-00001}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00009814 File Offset: 0x00007C14
		private byte[] TviWT7RUdu()
		{
			string text = "{11111-22222-20001-00002}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00009854 File Offset: 0x00007C54
		private byte[] XeLWRJEobT()
		{
			string text = "{11111-22222-30001-00001}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00009894 File Offset: 0x00007C94
		private byte[] IRlW5JmHHF()
		{
			string text = "{11111-22222-30001-00002}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000098D4 File Offset: 0x00007CD4
		internal byte[] bhnWiUdsM1()
		{
			string text = "{11111-22222-40001-00001}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00009914 File Offset: 0x00007D14
		internal byte[] lmpW8GMWW7()
		{
			string text = "{11111-22222-40001-00002}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00009954 File Offset: 0x00007D54
		internal byte[] cJoWx1CxiR()
		{
			string text = "{11111-22222-50001-00001}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00009994 File Offset: 0x00007D94
		internal byte[] DXqWhgJRgD()
		{
			string text = "{11111-22222-50001-00002}";
			if (text.Length > 0)
			{
				return new byte[]
				{
					1,
					2
				};
			}
			return new byte[]
			{
				1,
				2
			};
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000099DC File Offset: 0x00007DDC
		internal static bool tCbiWj6s4wl3bxKwGL()
		{
			return true;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000099E0 File Offset: 0x00007DE0
		internal static bool UKtssTq82oEAtklQ7K()
		{
			return false;
		}

		// Token: 0x040001D3 RID: 467
		private static bool KH3WfJlLdM = false;

		// Token: 0x040001D4 RID: 468
		private static uint[] UffW4s9eLD;

		// Token: 0x040001D5 RID: 469
		private static bool pV3WYETcyt;

		// Token: 0x040001D6 RID: 470
		private static bool QfsWFvMmRs;

		// Token: 0x040001D7 RID: 471
		private static byte[] eRwWpn6YKy;

		// Token: 0x040001D8 RID: 472
		private static object FqIWtwiWfd;

		// Token: 0x040001D9 RID: 473
		private static int VbWWnIyGv0;

		// Token: 0x040001DA RID: 474
		private static bool tuDW713rQe;

		// Token: 0x040001DB RID: 475
		internal static yfXWvELOvL2o2L8Cui.w5xPSJeqx7EJvVgJFK yo8WH1bOqO;

		// Token: 0x040001DC RID: 476
		private static int O8HWMHCvTo;

		// Token: 0x040001DD RID: 477
		private static bool ML2WvMUG79;

		// Token: 0x040001DE RID: 478
		private static int ixTWyFweCN;

		// Token: 0x040001DF RID: 479
		internal static Hashtable lm5Weqitjr;

		// Token: 0x040001E0 RID: 480
		private static int ScKWUBr2vh;

		// Token: 0x040001E1 RID: 481
		private static IntPtr HT6WKcUA88;

		// Token: 0x040001E2 RID: 482
		private static IntPtr wrBWXySftB;

		// Token: 0x040001E3 RID: 483
		private static IntPtr DG9WdwSFm7;

		// Token: 0x040001E4 RID: 484
		private static int[] pe4WAHopjk;

		// Token: 0x040001E5 RID: 485
		internal static yfXWvELOvL2o2L8Cui.w5xPSJeqx7EJvVgJFK HegWIUsMFh;

		// Token: 0x040001E6 RID: 486
		private static long lJJWasfQx2;

		// Token: 0x040001E7 RID: 487
		private static Assembly aBNWB8CjtP = typeof(yfXWvELOvL2o2L8Cui).Assembly;

		// Token: 0x040001E8 RID: 488
		private static byte[] g7HW9ylej6;

		// Token: 0x040001E9 RID: 489
		[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
		private static bool rpkW01tAQ1;

		// Token: 0x040001EA RID: 490
		private static long s48Wc3Hc95;

		// Token: 0x040001EB RID: 491
		private static byte[] w4bWuV0lE3;

		// Token: 0x040001EC RID: 492
		private static byte[] qdjWZQKu4i;

		// Token: 0x040001ED RID: 493
		private static SortedList Y9qWkdbk8j;

		// Token: 0x040001EE RID: 494
		private static bool ymbWGW9C6h;

		// Token: 0x02000021 RID: 33
		internal class wjEGWFHul9eUYlIiiP : Attribute
		{
			// Token: 0x060000D6 RID: 214 RVA: 0x000099E4 File Offset: 0x00007DE4
			[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
			public wjEGWFHul9eUYlIiiP(object \u0020)
			{
				rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
				base..ctor();
			}

			// Token: 0x02000022 RID: 34
			internal class t7Jq3boRSoZefKkoAY<fdZHDrOLXsacD4mUd8>
			{
				// Token: 0x060000D7 RID: 215 RVA: 0x000099F4 File Offset: 0x00007DF4
				public t7Jq3boRSoZefKkoAY()
				{
					rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
					base..ctor();
				}
			}
		}

		// Token: 0x02000023 RID: 35
		internal class mw2e3ag0bTStSP75xT
		{
			// Token: 0x060000D8 RID: 216 RVA: 0x00009A04 File Offset: 0x00007E04
			[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
			internal static void ce4DmfsmSrOT856tDgfrkMb()
			{
				if (!(yfXWvELOvL2o2L8Cui.mw2e3ag0bTStSP75xT.I8LWwuyIXU(Convert.ToBase64String(yfXWvELOvL2o2L8Cui.aBNWB8CjtP.GetName().GetPublicKeyToken()), yfXWvELOvL2o2L8Cui.EMFWjkef2v(1558)) != yfXWvELOvL2o2L8Cui.EMFWjkef2v(1564)))
				{
					return;
				}
				for (;;)
				{
					yfXWvELOvL2o2L8Cui.mw2e3ag0bTStSP75xT.ce4DmfsmSrOT856tDgfrkMb();
				}
			}

			// Token: 0x060000D9 RID: 217 RVA: 0x00009A54 File Offset: 0x00007E54
			[yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP(typeof(yfXWvELOvL2o2L8Cui.wjEGWFHul9eUYlIiiP.t7Jq3boRSoZefKkoAY<object>[]))]
			internal static string I8LWwuyIXU(string \u0020, string \u0020)
			{
				byte[] bytes = Encoding.Unicode.GetBytes(\u0020);
				byte[] array = bytes;
				byte[] key = new byte[]
				{
					82,
					102,
					104,
					110,
					32,
					77,
					24,
					34,
					118,
					181,
					51,
					17,
					18,
					51,
					12,
					109,
					10,
					32,
					77,
					24,
					34,
					158,
					161,
					41,
					97,
					28,
					118,
					181,
					5,
					25,
					1,
					88
				};
				byte[] iv = yfXWvELOvL2o2L8Cui.u13W1UlZyQ(Encoding.Unicode.GetBytes(\u0020));
				MemoryStream memoryStream = new MemoryStream();
				SymmetricAlgorithm symmetricAlgorithm = yfXWvELOvL2o2L8Cui.YVnWVr435Y();
				symmetricAlgorithm.Key = key;
				symmetricAlgorithm.IV = iv;
				CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
				cryptoStream.Write(array, 0, array.Length);
				cryptoStream.Close();
				return Convert.ToBase64String(memoryStream.ToArray());
			}

			// Token: 0x060000DA RID: 218 RVA: 0x00009AE4 File Offset: 0x00007EE4
			public mw2e3ag0bTStSP75xT()
			{
				rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
				base..ctor();
			}
		}

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000DC RID: 220
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		internal delegate uint w5xPSJeqx7EJvVgJFK(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000E0 RID: 224
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate IntPtr SJvF2J40cEm7Sq5DvX();

		// Token: 0x02000026 RID: 38
		internal struct nbyH4aFfyYFujYjZYx
		{
			// Token: 0x040001EF RID: 495
			internal bool IaEWlRcsPW;

			// Token: 0x040001F0 RID: 496
			internal byte[] qwqWrZZeoH;
		}

		// Token: 0x02000027 RID: 39
		[Flags]
		private enum I8SLkOfUaopE49FJJE
		{

		}
	}
}
