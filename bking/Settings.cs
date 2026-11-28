using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using VBysvQJCRNZTkKT8PW;

namespace bking
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class Settings
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003F50 File Offset: 0x00002350
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003F58 File Offset: 0x00002358
		public bool SpamChatEnabled { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003F64 File Offset: 0x00002364
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003F6C File Offset: 0x0000236C
		public bool ShowAimbotMenu { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003F78 File Offset: 0x00002378
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003F80 File Offset: 0x00002380
		public bool ShowEspMenu { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003F8C File Offset: 0x0000238C
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003F94 File Offset: 0x00002394
		public bool IsDebug { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003FA0 File Offset: 0x000023A0
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00003FA8 File Offset: 0x000023A8
		public EspSettings EspSettings { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003FB4 File Offset: 0x000023B4
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00003FBC File Offset: 0x000023BC
		public AimBotSettings AimBotSettings { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003FC8 File Offset: 0x000023C8
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003FD0 File Offset: 0x000023D0
		public List<string> Friends { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003FDC File Offset: 0x000023DC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00003FE4 File Offset: 0x000023E4
		public KeyCode EspMenuKeyCode { get; set; }

		// Token: 0x06000071 RID: 113 RVA: 0x00003FF0 File Offset: 0x000023F0
		public Settings()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			this.EspSettings = new EspSettings();
			this.AimBotSettings = new AimBotSettings();
			this.Friends = new List<string>();
			this.EspMenuKeyCode = KeyCode.F5;
			base..ctor();
		}

		// Token: 0x040001B7 RID: 439
		[CompilerGenerated]
		private bool giBYO7BVZ;

		// Token: 0x040001B8 RID: 440
		[CompilerGenerated]
		private bool xsnFKQuBD;

		// Token: 0x040001B9 RID: 441
		[CompilerGenerated]
		private bool EUf9JIq0U;

		// Token: 0x040001BA RID: 442
		[CompilerGenerated]
		private bool c2Iu1FKbE;

		// Token: 0x040001BB RID: 443
		[CompilerGenerated]
		private EspSettings iJupBwhCX;

		// Token: 0x040001BC RID: 444
		[CompilerGenerated]
		private AimBotSettings QgkZnDJMl;

		// Token: 0x040001BD RID: 445
		[CompilerGenerated]
		private List<string> fkgKN1dBj;

		// Token: 0x040001BE RID: 446
		[CompilerGenerated]
		private KeyCode H64XUrrmV;
	}
}
