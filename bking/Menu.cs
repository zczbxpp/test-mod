using System;
using System.Collections;
using System.Collections.Generic;
using bking.Extensions;
using Colorful;
using FMnkt3VQOJDMTskJSE;
using uLink;
using UnityEngine;
using VBysvQJCRNZTkKT8PW;

namespace bking
{
	// Token: 0x0200000F RID: 15
	public class Menu : UnityEngine.MonoBehaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002F90 File Offset: 0x00001390
		public static CameraManager CameraMngr
		{
			get
			{
				return Singleton<CameraManager>.Instance;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002F98 File Offset: 0x00001398
		public static ConsoleManager ConsoleMngr
		{
			get
			{
				return Singleton<ConsoleManager>.Instance;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002FA0 File Offset: 0x000013A0
		public static GameManager GameMngr
		{
			get
			{
				return Singleton<GameManager>.Instance;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002FA8 File Offset: 0x000013A8
		public static ChatManagerClient ChatMngr
		{
			get
			{
				return Singleton<ChatManagerClient>.Instance;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002FB0 File Offset: 0x000013B0
		public static ConstructionManager ConstructMngr
		{
			get
			{
				return Singleton<ConstructionManager>.Instance;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002FB8 File Offset: 0x000013B8
		public static TimeManager TimeMngr
		{
			get
			{
				return Singleton<TimeManager>.Instance;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002FC0 File Offset: 0x000013C0
		public static RemovalConstructionItemMover RemovalConstructItemMover
		{
			get
			{
				return (RemovalConstructionItemMover)UnityEngine.Object.FindObjectOfType(typeof(RemovalConstructionItemMover));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002FD8 File Offset: 0x000013D8
		public static AmbientEffectManager EffectMngr
		{
			get
			{
				return Singleton<AmbientEffectManager>.Instance;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002FE0 File Offset: 0x000013E0
		private void Start()
		{
			Menu.EspCore = new Espcore();
			base.StartCoroutine(this.UpdateNetworkView());
			base.StartCoroutine(this.UpdatePlayers());
			base.StartCoroutine(this.UpdateTimeMngr());
			base.StartCoroutine(this.SpamChat());
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003020 File Offset: 0x00001420
		private void Update()
		{
			if (!Menu.PlayerOwner)
			{
				Menu.PlayerOwner = UnityEngine.Object.FindObjectOfType<NetworkEntityManagerPlayerOwner>();
			}
			if (!Menu.FpsInputController)
			{
				Menu.FpsInputController = GameManagerUtilities.PlayerComponent<FPSInputController>();
			}
			if (!Menu.PlayerMotor)
			{
				Menu.PlayerMotor = GameManagerUtilities.PlayerComponent<CharacterMotorSimple>();
			}
			if (!Menu.Terrain)
			{
				Menu.Terrain = UnityEngine.Object.FindObjectOfType<Terrain>();
			}
			if (!Menu.TerrainCollider)
			{
				Menu.TerrainCollider = UnityEngine.Object.FindObjectOfType<TerrainCollider>();
			}
			if (Menu.PlayerMotor && Menu.Bi45xmsyb)
			{
				Menu.PlayerMotor.IsGrounded = true;
			}
			if (Input.GetMouseButton(1) && BaseSettings.GetSettings.AimBotSettings.IsEnabled)
			{
				ItemCode weaponCode = Menu.PlayerOwner.GetWeaponCode<NetworkEntityManagerPlayerOwner>();
				if ((Input.GetMouseButtonUp(0) && weaponCode == ItemCode.Bow) || (Input.GetMouseButtonDown(0) && weaponCode != ItemCode.Bow))
				{
					Menu.swPLQgt34 = (long)Environment.TickCount;
				}
				if ((long)Environment.TickCount - Menu.swPLQgt34 > 100L)
				{
					this.QBajYFJxU(false);
				}
			}
			if (Input.GetKeyUp(KeyCode.F3))
			{
				if (!Input.GetKey(KeyCode.LeftWindows))
				{
					Menu.PrintObjectAt();
					return;
				}
				Menu.DestroyObjectAt();
				return;
			}
			else
			{
				if (Input.GetKeyUp(KeyCode.F4))
				{
					this.AddFrineddAt();
					return;
				}
				if (Input.GetKeyUp(KeyCode.F5))
				{
					BaseSettings.GetSettings.ShowEspMenu = !BaseSettings.GetSettings.ShowEspMenu;
					return;
				}
				if (Input.GetKeyUp(KeyCode.Insert))
				{
					Menu.PhQRYXScr = !Menu.PhQRYXScr;
					return;
				}
				if (Input.GetKeyUp(KeyCode.Home))
				{
					Menu.PlayerMotor.SprintSpeed = ((Menu.PlayerMotor.SprintSpeed == 1.5f) ? 35f : 1.5f);
					return;
				}
				if (Input.GetKeyUp(KeyCode.End))
				{
					Menu.Bi45xmsyb = !Menu.Bi45xmsyb;
					return;
				}
				if (Input.GetKey(KeyCode.Space))
				{
					if (Menu.PlayerMotor.State.IsTouchingWall || (Menu.PlayerMotor.State.IsGrounded && Environment.TickCount - Menu.sOSirS1hw > 50))
					{
						Menu.FpsInputController.SetJump();
						if (!Menu.PlayerMotor.State.IsTouchingWall)
						{
							Menu.sOSirS1hw = Environment.TickCount;
							return;
						}
					}
				}
				else
				{
					if (Input.GetKeyUp(KeyCode.Delete))
					{
						BaseSettings.GetSettings.Friends.Clear();
						Menu.DestroyObjectAt();
						return;
					}
					if (Input.GetKeyUp(KeyCode.Equals))
					{
						BaseSettings.GetSettings.AimBotSettings.IsEnabled = !BaseSettings.GetSettings.AimBotSettings.IsEnabled;
						Debug.Log(yfXWvELOvL2o2L8Cui.EMFWjkef2v(686) + (BaseSettings.GetSettings.AimBotSettings.IsEnabled ? yfXWvELOvL2o2L8Cui.EMFWjkef2v(706) : yfXWvELOvL2o2L8Cui.EMFWjkef2v(696)));
						return;
					}
					if (Input.GetKeyUp(KeyCode.Minus))
					{
						BaseSettings.GetSettings.EspSettings.IsEnabled = !BaseSettings.GetSettings.EspSettings.IsEnabled;
						BaseSettings.GetSettings.AimBotSettings.IsEnabled = !BaseSettings.GetSettings.AimBotSettings.IsEnabled;
						return;
					}
					if (Input.GetKeyUp(KeyCode.KeypadPlus))
					{
						this.CUiJ7UC04();
						return;
					}
					if (Input.GetKeyUp(KeyCode.KeypadMinus))
					{
						this.O15SnlF3c();
						return;
					}
					if (Input.GetKeyUp(KeyCode.PageDown))
					{
						if (Input.GetKey(KeyCode.LeftAlt))
						{
							this.CloneObjectC4();
							return;
						}
						this.CloneObjectSalt();
						return;
					}
					else if (Input.GetKeyUp(KeyCode.PageUp))
					{
						if (Menu.PlayerMotor.State.Perspective != 3)
						{
							Menu.PlayerMotor.ChangePerspective(3);
							return;
						}
					}
					else
					{
						if (Input.GetKeyUp(KeyCode.DownArrow))
						{
							this.byVEt36uH(true);
							return;
						}
						if (Input.GetKeyUp(KeyCode.UpArrow))
						{
							this.pLfoCQlhc();
							return;
						}
						if (Input.GetKeyUp(KeyCode.LeftArrow))
						{
							this.OlkNS3gvI();
							return;
						}
						if (Input.GetKeyUp(KeyCode.RightArrow))
						{
							this.e5AgBKFje();
							return;
						}
						if (Input.GetKeyUp(KeyCode.Alpha0))
						{
							BaseSettings.ResetSettings();
							BaseSettings.GetSettings.EspSettings.IsEnabled = true;
							BaseSettings.GetSettings.EspSettings.DrawPlayers = true;
							BaseSettings.GetSettings.EspSettings.DrawLootCrates = true;
							return;
						}
						if (Input.GetKeyUp(KeyCode.Alpha9))
						{
							BaseSettings.ResetSettings();
							BaseSettings.GetSettings.EspSettings.IsEnabled = true;
							BaseSettings.GetSettings.EspSettings.DrawPlayers = true;
							BaseSettings.GetSettings.EspSettings.DrawLootCrates = true;
							BaseSettings.GetSettings.EspSettings.DrawC4 = true;
							BaseSettings.GetSettings.EspSettings.DrawCampfire = true;
							BaseSettings.GetSettings.EspSettings.DrawRTBoxes = true;
							BaseSettings.GetSettings.EspSettings.DrawTraps = true;
							return;
						}
						if (Input.GetKeyUp(KeyCode.Alpha8))
						{
							BaseSettings.ResetSettings();
							BaseSettings.GetSettings.EspSettings.IsEnabled = true;
							BaseSettings.GetSettings.EspSettings.DrawPlayers = true;
							BaseSettings.GetSettings.EspSettings.DrawLootCrates = true;
							BaseSettings.GetSettings.EspSettings.DrawTraps = true;
							BaseSettings.GetSettings.EspSettings.DrawC4 = true;
							BaseSettings.GetSettings.EspSettings.DrawSleepers = true;
							BaseSettings.GetSettings.EspSettings.DrawStorages = true;
							BaseSettings.GetSettings.EspSettings.DrawOther = true;
							BaseSettings.GetSettings.EspSettings.DrawOwnershipStakes = true;
							BaseSettings.GetSettings.EspSettings.DrawCampfire = true;
							BaseSettings.GetSettings.EspSettings.DrawWorkbench = true;
							BaseSettings.GetSettings.EspSettings.DrawWrecks = true;
						}
					}
				}
				return;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000035E8 File Offset: 0x000019E8
		private void OnGUI()
		{
			try
			{
				if (Event.current.rawType == EventType.Repaint && Menu.GameMngr.GameState == 7)
				{
					if (BaseSettings.GetSettings.EspSettings.IsEnabled)
					{
						if (Menu.PhQRYXScr)
						{
							Menu.EspCore.DrawPlayers();
						}
						else
						{
							Menu.EspCore.DrawCache();
						}
					}
				}
				else if (Event.current.rawType == EventType.Layout && BaseSettings.GetSettings.ShowEspMenu)
				{
					Drawing.DrawEspWindow();
				}
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003694 File Offset: 0x00001A94
		private void OnApplicationQuit()
		{
			BaseSettings.SaveSettings();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000369C File Offset: 0x00001A9C
		public IEnumerator SpamChat()
		{
			for (;;)
			{
				if (BaseSettings.GetSettings.SpamChatEnabled)
				{
					string text = "";
					for (int i = 0; i < Menu.SpamChatText.Length; i++)
					{
						string text2 = Menu.SpamChatText[i].ToString();
						string str = (new System.Random().Next(2) == 0) ? text2.ToLower() : text2.ToUpper();
						text += str;
					}
					Menu.SpamChatText = text;
					Menu.ChatMngr.SendChatClient(Menu.SpamChatText);
				}
				yield return new WaitForSeconds((float)new System.Random().Next(3) + 3f);
			}
			yield break;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000036A4 File Offset: 0x00001AA4
		public IEnumerator UpdateNetworkView()
		{
			for (;;)
			{
				if (Menu.GameMngr.GameState != 7)
				{
					yield return new WaitForSeconds(1f);
				}
				if (BaseSettings.GetSettings.EspSettings.IsEnabled && !Menu.PhQRYXScr)
				{
					Menu.EspCore.Cache.Clear();
					Menu.EspCore.NetworkView = UnityEngine.Object.FindObjectsOfType<uLink.NetworkView>();
					Menu.EspCore.BuildCache();
				}
				yield return new WaitForSeconds(0.75f);
			}
			yield break;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000036AC File Offset: 0x00001AAC
		public IEnumerator UpdatePlayers()
		{
			for (;;)
			{
				if (Menu.GameMngr.GameState != 7)
				{
					yield return new WaitForSeconds(1f);
				}
				if (BaseSettings.GetSettings.AimBotSettings.IsEnabled)
				{
					Menu.Players = UnityEngine.Object.FindObjectsOfType<NetworkEntityManagerPlayerProxy>();
				}
				yield return new WaitForSeconds(0.2f);
			}
			yield break;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000036B4 File Offset: 0x00001AB4
		private void O15SnlF3c()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000036B8 File Offset: 0x00001AB8
		public IEnumerator UpdateTimeMngr()
		{
			for (;;)
			{
				yield return new WaitForSeconds(2f);
			}
			yield break;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000036C0 File Offset: 0x00001AC0
		private void QBajYFJxU(bool \u0020 = false)
		{
			try
			{
				NetworkEntityManagerPlayerProxy networkEntityManagerPlayerProxy = AimExtensions.UpdateTargetSelector(Menu.Players, Menu.PlayerOwner);
				if (!(networkEntityManagerPlayerProxy == null) && !GameObjectExtensions.IsNullOrDestroyed(networkEntityManagerPlayerProxy))
				{
					ItemCode weaponCode = Menu.PlayerOwner.GetWeaponCode<NetworkEntityManagerPlayerOwner>();
					Vector3 position;
					if (weaponCode != ItemCode.Shotgun)
					{
						if (weaponCode != ItemCode.Spear)
						{
							position = networkEntityManagerPlayerProxy.GetBone(8).transform.position;
						}
						else
						{
							position = networkEntityManagerPlayerProxy.GetBone(17).transform.position;
						}
					}
					else
					{
						position = networkEntityManagerPlayerProxy.GetBone(1).transform.position;
					}
					if (weaponCode != ItemCode.None && weaponCode != ItemCode.Bow)
					{
						AimExtensions.AimCorrection(networkEntityManagerPlayerProxy, ref position, Vector3.Distance(position, Menu.PlayerOwner.transform.position), Menu.PlayerOwner.GetWeaponBulletSpeed<NetworkEntityManagerPlayerOwner>(), 10f);
					}
					if (position.y >= 200f)
					{
						Menu.FpsInputController.AimAtVec3(position);
						if (\u0020)
						{
							Menu.FpsInputController.SetPrimary();
						}
					}
				}
			}
			catch (Exception message)
			{
				Debug.Log(message);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000037F4 File Offset: 0x00001BF4
		private void hSVbfWkRr()
		{
			Menu.Terrain.drawTreesAndFoliage = !Menu.Terrain.drawTreesAndFoliage;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003810 File Offset: 0x00001C10
		private void CUiJ7UC04()
		{
			Menu.Terrain.enabled = !Menu.Terrain.enabled;
			Menu.TerrainCollider.enabled = !Menu.TerrainCollider.enabled;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003840 File Offset: 0x00001C40
		public void CloneObjectC4()
		{
			Quaternion rotation = (new System.Random().Next(5) < 2) ? Quaternion.identity : Quaternion.Inverse(Quaternion.identity);
			Vector3 position = Menu.PlayerOwner.transform.position;
			position.y += 0.5f;
			(UnityEngine.Object.Instantiate(GameObject.Find(yfXWvELOvL2o2L8Cui.EMFWjkef2v(714)), position, rotation) as GameObject).SetActive(true);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000038B4 File Offset: 0x00001CB4
		public UnityEngine.Object CloneObjectSalt()
		{
			Quaternion rotation = Quaternion.Euler(270f, base.transform.rotation.eulerAngles.y, base.transform.rotation.eulerAngles.z);
			Vector3 position = Menu.PlayerOwner.transform.position;
			position.y -= 2f;
			GameObject gameObject = UnityEngine.Object.Instantiate(GameObject.Find(yfXWvELOvL2o2L8Cui.EMFWjkef2v(772)), position, rotation) as GameObject;
			gameObject.SetActive(true);
			return gameObject;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003940 File Offset: 0x00001D40
		public static void CloneObjectAt()
		{
			bool flag;
			RaycastHit raycastHit = Menu.RaycastHitAt(out flag);
			if (flag)
			{
				(UnityEngine.Object.Instantiate(raycastHit.transform.gameObject, Menu.PlayerOwner.transform.position, Quaternion.identity) as GameObject).SetActive(true);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000398C File Offset: 0x00001D8C
		public static void PrintObjectAt()
		{
			bool flag;
			RaycastHit raycastHit = Menu.RaycastHitAt(out flag);
			if (flag)
			{
				Debug.Log(raycastHit.transform.gameObject.name);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000039C0 File Offset: 0x00001DC0
		public static void DestroyObjectAt()
		{
			bool flag;
			RaycastHit raycastHit = Menu.RaycastHitAt(out flag);
			if (flag)
			{
				Component[] components = raycastHit.transform.GetComponents<Component>();
				for (int i = 0; i < components.Length; i++)
				{
					UnityEngine.MonoBehaviour.print(components[i]);
					UnityEngine.Object.Destroy(raycastHit.transform.gameObject);
				}
				UnityEngine.Object.Destroy(raycastHit.transform.gameObject);
				UnityEngine.MonoBehaviour.print(raycastHit);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003A34 File Offset: 0x00001E34
		public static RaycastHit RaycastHitAt(out bool isFind)
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit result;
			isFind = Physics.Raycast(ray, out result);
			return result;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003A5C File Offset: 0x00001E5C
		public void AddFrineddAt()
		{
			bool flag;
			RaycastHit raycastHit = Menu.RaycastHitAt(out flag);
			if (!flag)
			{
				return;
			}
			DisplayProxyName component = raycastHit.transform.GetComponent<DisplayProxyName>();
			if (!component)
			{
				return;
			}
			bool flag2 = BaseSettings.GetSettings.Friends.Contains(component.Name);
			if (flag2)
			{
				return;
			}
			BaseSettings.GetSettings.Friends.Add(component.Name);
			Debug.Log(flag2 ? yfXWvELOvL2o2L8Cui.EMFWjkef2v(826) : string.Format(yfXWvELOvL2o2L8Cui.EMFWjkef2v(804), component.Name));
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003AF4 File Offset: 0x00001EF4
		private void e5AgBKFje()
		{
			this.l7kDuCbSa(600f);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003B04 File Offset: 0x00001F04
		private void OlkNS3gvI()
		{
			this.l7kDuCbSa(0f);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003B14 File Offset: 0x00001F14
		private void l7kDuCbSa(float \u0020)
		{
			foreach (StructureManagerLod structureManagerLod in UnityEngine.Object.FindObjectsOfType<StructureManagerLod>())
			{
				if (structureManagerLod.isActiveAndEnabled)
				{
					structureManagerLod.LodDistance = \u0020;
				}
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003B54 File Offset: 0x00001F54
		private void pLfoCQlhc()
		{
			this.byVEt36uH(false);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003B60 File Offset: 0x00001F60
		private void byVEt36uH(bool \u0020 = true)
		{
			MeshCollider[] array = UnityEngine.Object.FindObjectsOfType<MeshCollider>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = !\u0020;
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003B94 File Offset: 0x00001F94
		private void UZA2lvpZF()
		{
			Menu.TimeMngr.enabled = false;
			((TOD_Sky)UnityEngine.Object.FindObjectOfType(typeof(TOD_Sky))).Cycle.Hour = 12f;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003BC4 File Offset: 0x00001FC4
		private void U7lmloFTf()
		{
			GameManagerUtilities.PlayerComponent<PlayerInsideGeometryChecker>().StopSlowUpdate();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003BD0 File Offset: 0x00001FD0
		public static Vector3 GetCurrentCord()
		{
			if (!(Menu.PlayerOwner != null))
			{
				return new Vector3(0f, 0f, 0f);
			}
			return Menu.PlayerOwner.transform.position;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003C08 File Offset: 0x00002008
		public static bool ObjectZaSpinoi(Vector3 p)
		{
			return (double)Camera.main.WorldToScreenPoint(p).z < 0.0;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003C28 File Offset: 0x00002028
		public Menu()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			base..ctor();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003C38 File Offset: 0x00002038
		// Note: this type is marked as 'beforefieldinit'.
		static Menu()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			Menu.LootCrates = new HashSet<GenericDeviceUsableInterfaceClient>();
			Menu.Stakes = new HashSet<GenericDeviceUsableInterfaceClient>();
			Menu.Wrecks = new HashSet<GenericDeviceUsableInterfaceClient>();
			Menu.WorldCamera = Singleton<CameraManager>.Instance.WorldCamera;
			Menu.Bi45xmsyb = false;
			Menu.JBE8UNv49 = new List<Vector3>
			{
				Vector3.zero,
				Vector3.zero,
				Vector3.zero,
				Vector3.zero,
				Vector3.zero,
				Vector3.zero
			};
			Menu.dH3xTCJ2b = new List<Vector3>();
			Menu.SpamChatText = yfXWvELOvL2o2L8Cui.EMFWjkef2v(844);
		}

		// Token: 0x04000193 RID: 403
		public static NetworkEntityManagerPlayerProxy Target;

		// Token: 0x04000194 RID: 404
		public static GenericDeviceUsableInterfaceClient[] UsableItems;

		// Token: 0x04000195 RID: 405
		public static AnimalStatManagerClient[] Animals;

		// Token: 0x04000196 RID: 406
		public static DestroyInTime[] ResourceNodes;

		// Token: 0x04000197 RID: 407
		public static HashSet<GenericDeviceUsableInterfaceClient> LootCrates;

		// Token: 0x04000198 RID: 408
		public static HashSet<GenericDeviceUsableInterfaceClient> Stakes;

		// Token: 0x04000199 RID: 409
		public static HashSet<GenericDeviceUsableInterfaceClient> Wrecks;

		// Token: 0x0400019A RID: 410
		public static EntityStats PlayerStats;

		// Token: 0x0400019B RID: 411
		public static BrightnessContrastGamma BrightnessContrastGamma;

		// Token: 0x0400019C RID: 412
		public static FPSInputController FpsInputController;

		// Token: 0x0400019D RID: 413
		public static NetworkEntityManagerPlayerOwner PlayerOwner;

		// Token: 0x0400019E RID: 414
		public static CharacterMotorSimple PlayerMotor;

		// Token: 0x0400019F RID: 415
		public static NetworkEntityManagerPlayerProxy[] Players;

		// Token: 0x040001A0 RID: 416
		public static Terrain Terrain;

		// Token: 0x040001A1 RID: 417
		public static TerrainCollider TerrainCollider;

		// Token: 0x040001A2 RID: 418
		public static Camera WorldCamera;

		// Token: 0x040001A3 RID: 419
		private static long swPLQgt34;

		// Token: 0x040001A4 RID: 420
		private static bool eiUTRPVrb;

		// Token: 0x040001A5 RID: 421
		private static bool PhQRYXScr;

		// Token: 0x040001A6 RID: 422
		public static Espcore EspCore;

		// Token: 0x040001A7 RID: 423
		private static bool Bi45xmsyb;

		// Token: 0x040001A8 RID: 424
		private static int sOSirS1hw;

		// Token: 0x040001A9 RID: 425
		private static List<Vector3> JBE8UNv49;

		// Token: 0x040001AA RID: 426
		private static List<Vector3> dH3xTCJ2b;

		// Token: 0x040001AB RID: 427
		public static string SpamChatText;
	}
}
