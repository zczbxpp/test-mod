using System;
using System.Runtime.CompilerServices;
using VBysvQJCRNZTkKT8PW;

namespace bking
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class EspSettings
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000402C File Offset: 0x0000242C
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00004034 File Offset: 0x00002434
		public bool DrawTraps { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00004040 File Offset: 0x00002440
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00004048 File Offset: 0x00002448
		public bool DrawWorkbench { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004054 File Offset: 0x00002454
		// (set) Token: 0x06000077 RID: 119 RVA: 0x0000405C File Offset: 0x0000245C
		public bool DrawCampfire { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004068 File Offset: 0x00002468
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00004070 File Offset: 0x00002470
		public bool DrawC4 { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000407C File Offset: 0x0000247C
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00004084 File Offset: 0x00002484
		public bool DrawSleepers { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004090 File Offset: 0x00002490
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00004098 File Offset: 0x00002498
		public bool DrawStorages { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000040A4 File Offset: 0x000024A4
		// (set) Token: 0x0600007F RID: 127 RVA: 0x000040AC File Offset: 0x000024AC
		public bool DrawOther { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000040B8 File Offset: 0x000024B8
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000040C0 File Offset: 0x000024C0
		public bool DrawRTBoxes { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000040CC File Offset: 0x000024CC
		// (set) Token: 0x06000083 RID: 131 RVA: 0x000040D4 File Offset: 0x000024D4
		public bool DrawOwnershipStakes { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000040E0 File Offset: 0x000024E0
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000040E8 File Offset: 0x000024E8
		public bool DrawWrecks { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000040F4 File Offset: 0x000024F4
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000040FC File Offset: 0x000024FC
		public bool DrawLootCrates { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004108 File Offset: 0x00002508
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00004110 File Offset: 0x00002510
		public bool DrawPlayers { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000411C File Offset: 0x0000251C
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004124 File Offset: 0x00002524
		public bool IsEnabled { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004130 File Offset: 0x00002530
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00004138 File Offset: 0x00002538
		public float Range { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004144 File Offset: 0x00002544
		// (set) Token: 0x0600008F RID: 143 RVA: 0x0000414C File Offset: 0x0000254C
		public float StructManLodDist { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004158 File Offset: 0x00002558
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004160 File Offset: 0x00002560
		public bool DisableFoliage { get; set; }

		// Token: 0x06000092 RID: 146 RVA: 0x0000416C File Offset: 0x0000256C
		public EspSettings()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			this.Range = 300f;
			this.StructManLodDist = 600f;
			base..ctor();
		}

		// Token: 0x040001BF RID: 447
		[CompilerGenerated]
		private bool Q6AtHVwPd;

		// Token: 0x040001C0 RID: 448
		[CompilerGenerated]
		private bool gmXABeLfI;

		// Token: 0x040001C1 RID: 449
		[CompilerGenerated]
		private bool fJ6nBNMEt;

		// Token: 0x040001C2 RID: 450
		[CompilerGenerated]
		private bool C8a7IhOUq;

		// Token: 0x040001C3 RID: 451
		[CompilerGenerated]
		private bool S7TkPHnv0;

		// Token: 0x040001C4 RID: 452
		[CompilerGenerated]
		private bool lrqU0RsWo;

		// Token: 0x040001C5 RID: 453
		[CompilerGenerated]
		private bool nYYcKfgeO;

		// Token: 0x040001C6 RID: 454
		[CompilerGenerated]
		private bool EDRHyOjX3;

		// Token: 0x040001C7 RID: 455
		[CompilerGenerated]
		private bool nX9IWam2D;

		// Token: 0x040001C8 RID: 456
		[CompilerGenerated]
		private bool dNPaLClp3;

		// Token: 0x040001C9 RID: 457
		[CompilerGenerated]
		private bool JUuMLoelV;

		// Token: 0x040001CA RID: 458
		[CompilerGenerated]
		private bool DcbvSLZwX;

		// Token: 0x040001CB RID: 459
		[CompilerGenerated]
		private bool OSdGRhpHa;

		// Token: 0x040001CC RID: 460
		[CompilerGenerated]
		private float QVnyhC5Yw;

		// Token: 0x040001CD RID: 461
		[CompilerGenerated]
		private float AMqdnJOqy;

		// Token: 0x040001CE RID: 462
		[CompilerGenerated]
		private bool kQu019ww0;
	}
}
