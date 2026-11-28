using System;

namespace bking
{
	// Token: 0x0200000D RID: 13
	public enum ItemCode
	{
		// Token: 0x04000036 RID: 54
		None,
		// Token: 0x04000037 RID: 55
		StartingPick,
		// Token: 0x04000038 RID: 56
		RampBuilder,
		// Token: 0x04000039 RID: 57
		StorageLocker,
		// Token: 0x0400003A RID: 58
		Workbench,
		// Token: 0x0400003B RID: 59
		RawSteak,
		// Token: 0x0400003C RID: 60
		CookedSteak,
		// Token: 0x0400003D RID: 61
		RancidSteak,
		// Token: 0x0400003E RID: 62
		BoltAction,
		// Token: 0x0400003F RID: 63
		SandShoes,
		// Token: 0x04000040 RID: 64
		SandJacket,
		// Token: 0x04000041 RID: 65
		SandPants,
		// Token: 0x04000042 RID: 66
		SandHood,
		// Token: 0x04000043 RID: 67
		Ruby,
		// Token: 0x04000044 RID: 68
		SandGloves,
		// Token: 0x04000045 RID: 69
		LightBuilder,
		// Token: 0x04000046 RID: 70
		CottonSeed,
		// Token: 0x04000047 RID: 71
		Cotton,
		// Token: 0x04000048 RID: 72
		Flint,
		// Token: 0x04000049 RID: 73
		IronOre,
		// Token: 0x0400004A RID: 74
		Stone,
		// Token: 0x0400004B RID: 75
		Coal,
		// Token: 0x0400004C RID: 76
		Wood,
		// Token: 0x0400004D RID: 77
		WoodPlank,
		// Token: 0x0400004E RID: 78
		AnimalFat,
		// Token: 0x0400004F RID: 79
		AnimalPelt,
		// Token: 0x04000050 RID: 80
		Owrong,
		// Token: 0x04000051 RID: 81
		OwrongSeeds,
		// Token: 0x04000052 RID: 82
		Bark,
		// Token: 0x04000053 RID: 83
		Clay,
		// Token: 0x04000054 RID: 84
		IronIngot,
		// Token: 0x04000055 RID: 85
		IronPick,
		// Token: 0x04000056 RID: 86
		FirePit,
		// Token: 0x04000057 RID: 87
		TanningRack,
		// Token: 0x04000058 RID: 88
		FlintAxe,
		// Token: 0x04000059 RID: 89
		AnimalTendon,
		// Token: 0x0400005A RID: 90
		WeakString,
		// Token: 0x0400005B RID: 91
		ShapedIron,
		// Token: 0x0400005C RID: 92
		Anvil,
		// Token: 0x0400005D RID: 93
		ClayPot,
		// Token: 0x0400005E RID: 94
		AnvilCast,
		// Token: 0x0400005F RID: 95
		Water,
		// Token: 0x04000060 RID: 96
		MoltenIron,
		// Token: 0x04000061 RID: 97
		LimeStone,
		// Token: 0x04000062 RID: 98
		Flux,
		// Token: 0x04000063 RID: 99
		Concrete,
		// Token: 0x04000064 RID: 100
		StrongString,
		// Token: 0x04000065 RID: 101
		RedHotIron,
		// Token: 0x04000066 RID: 102
		Bow,
		// Token: 0x04000067 RID: 103
		Arrow,
		// Token: 0x04000068 RID: 104
		PowerBow,
		// Token: 0x04000069 RID: 105
		MouldyOwrong,
		// Token: 0x0400006A RID: 106
		Ash,
		// Token: 0x0400006B RID: 107
		Bullet,
		// Token: 0x0400006C RID: 108
		Blastfurnace,
		// Token: 0x0400006D RID: 109
		IronPot,
		// Token: 0x0400006E RID: 110
		IronBlob,
		// Token: 0x0400006F RID: 111
		Sand,
		// Token: 0x04000070 RID: 112
		LiquidGlass,
		// Token: 0x04000071 RID: 113
		RangerJacket,
		// Token: 0x04000072 RID: 114
		RangerPants,
		// Token: 0x04000073 RID: 115
		RangerBoots,
		// Token: 0x04000074 RID: 116
		RangerHood,
		// Token: 0x04000075 RID: 117
		RangerGloves,
		// Token: 0x04000076 RID: 118
		HeavyArmorJacket,
		// Token: 0x04000077 RID: 119
		HeavyArmorPants,
		// Token: 0x04000078 RID: 120
		HeavyArmorBoots,
		// Token: 0x04000079 RID: 121
		HeavyArmorHelmet,
		// Token: 0x0400007A RID: 122
		HeavyArmorGloves,
		// Token: 0x0400007B RID: 123
		MediumArmorJacket,
		// Token: 0x0400007C RID: 124
		MediumArmorPants,
		// Token: 0x0400007D RID: 125
		MediumArmorBoots,
		// Token: 0x0400007E RID: 126
		MediumArmorHelmet,
		// Token: 0x0400007F RID: 127
		MediumArmorGloves,
		// Token: 0x04000080 RID: 128
		LightArmorJacket,
		// Token: 0x04000081 RID: 129
		LightArmorPants,
		// Token: 0x04000082 RID: 130
		LightArmorBoots,
		// Token: 0x04000083 RID: 131
		LightArmorHelmet,
		// Token: 0x04000084 RID: 132
		LightArmorGloves,
		// Token: 0x04000085 RID: 133
		IronAxe,
		// Token: 0x04000086 RID: 134
		GoldAxe,
		// Token: 0x04000087 RID: 135
		QualityIronPick,
		// Token: 0x04000088 RID: 136
		SteelPick,
		// Token: 0x04000089 RID: 137
		SnareBow,
		// Token: 0x0400008A RID: 138
		BoltActionCammo,
		// Token: 0x0400008B RID: 139
		BoltActionFancy,
		// Token: 0x0400008C RID: 140
		Leather,
		// Token: 0x0400008D RID: 141
		Glass,
		// Token: 0x0400008E RID: 142
		Amber,
		// Token: 0x0400008F RID: 143
		BackPack,
		// Token: 0x04000090 RID: 144
		StoneHatchet,
		// Token: 0x04000091 RID: 145
		DebugBackpack,
		// Token: 0x04000092 RID: 146
		ConstructionHammer,
		// Token: 0x04000093 RID: 147
		SuperPowerBow,
		// Token: 0x04000094 RID: 148
		OwnershipStake,
		// Token: 0x04000095 RID: 149
		GenericPants,
		// Token: 0x04000096 RID: 150
		GenericTorso,
		// Token: 0x04000097 RID: 151
		GenericBoots,
		// Token: 0x04000098 RID: 152
		FireTorch,
		// Token: 0x04000099 RID: 153
		AssaultRifle,
		// Token: 0x0400009A RID: 154
		Generator,
		// Token: 0x0400009B RID: 155
		TestPipeSource,
		// Token: 0x0400009C RID: 156
		Snood,
		// Token: 0x0400009D RID: 157
		Beanie,
		// Token: 0x0400009E RID: 158
		EmoHair,
		// Token: 0x0400009F RID: 159
		Sneakers,
		// Token: 0x040000A0 RID: 160
		LongShirt,
		// Token: 0x040000A1 RID: 161
		PineCone,
		// Token: 0x040000A2 RID: 162
		TShirt,
		// Token: 0x040000A3 RID: 163
		TShirt1,
		// Token: 0x040000A4 RID: 164
		TShirt2,
		// Token: 0x040000A5 RID: 165
		TShirt3,
		// Token: 0x040000A6 RID: 166
		TShirt4,
		// Token: 0x040000A7 RID: 167
		TShirt5,
		// Token: 0x040000A8 RID: 168
		Hair2,
		// Token: 0x040000A9 RID: 169
		Hair3,
		// Token: 0x040000AA RID: 170
		Moustache,
		// Token: 0x040000AB RID: 171
		BluBeanie,
		// Token: 0x040000AC RID: 172
		OrangeBeanie,
		// Token: 0x040000AD RID: 173
		LightBoots,
		// Token: 0x040000AE RID: 174
		Sneakers2,
		// Token: 0x040000AF RID: 175
		Beanie2,
		// Token: 0x040000B0 RID: 176
		HeatPack,
		// Token: 0x040000B1 RID: 177
		RepairBow,
		// Token: 0x040000B2 RID: 178
		RoachBuilder,
		// Token: 0x040000B3 RID: 179
		JeepBuilder,
		// Token: 0x040000B4 RID: 180
		Shotgun,
		// Token: 0x040000B5 RID: 181
		ColdPack,
		// Token: 0x040000B6 RID: 182
		AutomaticDrill,
		// Token: 0x040000B7 RID: 183
		Spear,
		// Token: 0x040000B8 RID: 184
		WinterJacket,
		// Token: 0x040000B9 RID: 185
		WinterJacketRed,
		// Token: 0x040000BA RID: 186
		Metal2Ore,
		// Token: 0x040000BB RID: 187
		Metal3Ore,
		// Token: 0x040000BC RID: 188
		Metal4Ore,
		// Token: 0x040000BD RID: 189
		ShapedMetal2,
		// Token: 0x040000BE RID: 190
		ShapedMetal3,
		// Token: 0x040000BF RID: 191
		ShapedMetal4,
		// Token: 0x040000C0 RID: 192
		MondiniumPick,
		// Token: 0x040000C1 RID: 193
		MineBow,
		// Token: 0x040000C2 RID: 194
		StonePickaxe,
		// Token: 0x040000C3 RID: 195
		CheapoPants,
		// Token: 0x040000C4 RID: 196
		ShittyTshirt,
		// Token: 0x040000C5 RID: 197
		Beacon,
		// Token: 0x040000C6 RID: 198
		GoatBuilder,
		// Token: 0x040000C7 RID: 199
		C4Explosive,
		// Token: 0x040000C8 RID: 200
		SpearThrow,
		// Token: 0x040000C9 RID: 201
		PowerBow2,
		// Token: 0x040000CA RID: 202
		Gasoline,
		// Token: 0x040000CB RID: 203
		Magnet,
		// Token: 0x040000CC RID: 204
		Fridge,
		// Token: 0x040000CD RID: 205
		FrozenRawSteak,
		// Token: 0x040000CE RID: 206
		FrozenCookedSteak,
		// Token: 0x040000CF RID: 207
		CrudeCoolant,
		// Token: 0x040000D0 RID: 208
		PitcherPlantSeeds,
		// Token: 0x040000D1 RID: 209
		Campfire,
		// Token: 0x040000D2 RID: 210
		Dynamite,
		// Token: 0x040000D3 RID: 211
		VehicleAttachmeTest,
		// Token: 0x040000D4 RID: 212
		PaintTest,
		// Token: 0x040000D5 RID: 213
		PaintRed,
		// Token: 0x040000D6 RID: 214
		PaintBlue,
		// Token: 0x040000D7 RID: 215
		PaintGreen,
		// Token: 0x040000D8 RID: 216
		PaintWhite,
		// Token: 0x040000D9 RID: 217
		RoachTripleDoors,
		// Token: 0x040000DA RID: 218
		Roach44GalArmor,
		// Token: 0x040000DB RID: 219
		RoachSkullBar,
		// Token: 0x040000DC RID: 220
		RoachRoofLights,
		// Token: 0x040000DD RID: 221
		LargeTractorWheel,
		// Token: 0x040000DE RID: 222
		SmallCartWheel,
		// Token: 0x040000DF RID: 223
		LooseSuspension,
		// Token: 0x040000E0 RID: 224
		MediumSuspension,
		// Token: 0x040000E1 RID: 225
		TightSuspension,
		// Token: 0x040000E2 RID: 226
		WeakEngine,
		// Token: 0x040000E3 RID: 227
		MediumEngine,
		// Token: 0x040000E4 RID: 228
		PowerfullEngine,
		// Token: 0x040000E5 RID: 229
		RoachStockGearbox,
		// Token: 0x040000E6 RID: 230
		RoachRoadGearbox,
		// Token: 0x040000E7 RID: 231
		DamagedEngine,
		// Token: 0x040000E8 RID: 232
		RoachStripeMask,
		// Token: 0x040000E9 RID: 233
		RoachDefaultPaintMask,
		// Token: 0x040000EA RID: 234
		RoachDoubleStripeMask,
		// Token: 0x040000EB RID: 235
		GoatCamoMask,
		// Token: 0x040000EC RID: 236
		GoatFlamesMask,
		// Token: 0x040000ED RID: 237
		GoatSideStripeMask,
		// Token: 0x040000EE RID: 238
		GoatSkullMask,
		// Token: 0x040000EF RID: 239
		GoatWheelNipples,
		// Token: 0x040000F0 RID: 240
		GoatJudgeFront,
		// Token: 0x040000F1 RID: 241
		GoatJudgeBack,
		// Token: 0x040000F2 RID: 242
		GoatStasherFront,
		// Token: 0x040000F3 RID: 243
		GoatStasherBack,
		// Token: 0x040000F4 RID: 244
		GoatCowlingFront,
		// Token: 0x040000F5 RID: 245
		GoatRacerBackpanel,
		// Token: 0x040000F6 RID: 246
		ShotgunShell,
		// Token: 0x040000F7 RID: 247
		DriftLargeWheel,
		// Token: 0x040000F8 RID: 248
		RoachFrontSeat,
		// Token: 0x040000F9 RID: 249
		SharkWeekBumper,
		// Token: 0x040000FA RID: 250
		SharkWeekFront,
		// Token: 0x040000FB RID: 251
		SharkWeekSide,
		// Token: 0x040000FC RID: 252
		SharkWeekRoof,
		// Token: 0x040000FD RID: 253
		SharkWeekBack,
		// Token: 0x040000FE RID: 254
		ChaserBumper,
		// Token: 0x040000FF RID: 255
		ChaserFront,
		// Token: 0x04000100 RID: 256
		ChaserSide,
		// Token: 0x04000101 RID: 257
		ChaserRoof,
		// Token: 0x04000102 RID: 258
		ChaserBack,
		// Token: 0x04000103 RID: 259
		Roach1986PaintMask,
		// Token: 0x04000104 RID: 260
		RoachDigiCamoMask,
		// Token: 0x04000105 RID: 261
		RoachEyesMask,
		// Token: 0x04000106 RID: 262
		RoachGraffMask,
		// Token: 0x04000107 RID: 263
		PaintSandy,
		// Token: 0x04000108 RID: 264
		PaintGrass,
		// Token: 0x04000109 RID: 265
		PaintDarkGrey,
		// Token: 0x0400010A RID: 266
		PaintMediumGrey,
		// Token: 0x0400010B RID: 267
		PaintArmyGreen,
		// Token: 0x0400010C RID: 268
		Sunscreen,
		// Token: 0x0400010D RID: 269
		AussieHat,
		// Token: 0x0400010E RID: 270
		SucculentSeeds,
		// Token: 0x0400010F RID: 271
		FlannelShirt,
		// Token: 0x04000110 RID: 272
		Singlet,
		// Token: 0x04000111 RID: 273
		SingletBlue,
		// Token: 0x04000112 RID: 274
		StackHat,
		// Token: 0x04000113 RID: 275
		Sombrero,
		// Token: 0x04000114 RID: 276
		Mullet,
		// Token: 0x04000115 RID: 277
		GoatTwinStripesMask,
		// Token: 0x04000116 RID: 278
		GoatFlatMask,
		// Token: 0x04000117 RID: 279
		GoatMazeMask,
		// Token: 0x04000118 RID: 280
		AssaultRifleSemi,
		// Token: 0x04000119 RID: 281
		SpearIce,
		// Token: 0x0400011A RID: 282
		SpearMolten,
		// Token: 0x0400011B RID: 283
		SpearGreen,
		// Token: 0x0400011C RID: 284
		ArcticPelt,
		// Token: 0x0400011D RID: 285
		SasquachPelt,
		// Token: 0x0400011E RID: 286
		DetonatorCap,
		// Token: 0x0400011F RID: 287
		Paint001,
		// Token: 0x04000120 RID: 288
		Paint002,
		// Token: 0x04000121 RID: 289
		Paint003,
		// Token: 0x04000122 RID: 290
		Paint004,
		// Token: 0x04000123 RID: 291
		Paint005,
		// Token: 0x04000124 RID: 292
		Paint006,
		// Token: 0x04000125 RID: 293
		Paint007,
		// Token: 0x04000126 RID: 294
		Paint008,
		// Token: 0x04000127 RID: 295
		Paint009,
		// Token: 0x04000128 RID: 296
		Paint010,
		// Token: 0x04000129 RID: 297
		Paint011,
		// Token: 0x0400012A RID: 298
		Paint012,
		// Token: 0x0400012B RID: 299
		Paint013,
		// Token: 0x0400012C RID: 300
		Paint014,
		// Token: 0x0400012D RID: 301
		Paint015,
		// Token: 0x0400012E RID: 302
		Paint016,
		// Token: 0x0400012F RID: 303
		Paint017,
		// Token: 0x04000130 RID: 304
		Paint018,
		// Token: 0x04000131 RID: 305
		Paint019,
		// Token: 0x04000132 RID: 306
		Paint020,
		// Token: 0x04000133 RID: 307
		Paint021,
		// Token: 0x04000134 RID: 308
		Paint022,
		// Token: 0x04000135 RID: 309
		Paint023,
		// Token: 0x04000136 RID: 310
		Paint024,
		// Token: 0x04000137 RID: 311
		Paint025,
		// Token: 0x04000138 RID: 312
		Paint026,
		// Token: 0x04000139 RID: 313
		Paint027,
		// Token: 0x0400013A RID: 314
		Paint028,
		// Token: 0x0400013B RID: 315
		Paint029,
		// Token: 0x0400013C RID: 316
		Paint030,
		// Token: 0x0400013D RID: 317
		Paint031,
		// Token: 0x0400013E RID: 318
		Paint032,
		// Token: 0x0400013F RID: 319
		Paint033,
		// Token: 0x04000140 RID: 320
		Paint034,
		// Token: 0x04000141 RID: 321
		Paint035,
		// Token: 0x04000142 RID: 322
		Paint036,
		// Token: 0x04000143 RID: 323
		Paint037,
		// Token: 0x04000144 RID: 324
		YetiHorn,
		// Token: 0x04000145 RID: 325
		Feather1,
		// Token: 0x04000146 RID: 326
		Feather2,
		// Token: 0x04000147 RID: 327
		StorageChest,
		// Token: 0x04000148 RID: 328
		LandcrabMine,
		// Token: 0x04000149 RID: 329
		PoisonTrap,
		// Token: 0x0400014A RID: 330
		MedusaSeeds,
		// Token: 0x0400014B RID: 331
		BorBackpack,
		// Token: 0x0400014C RID: 332
		BorRadBackpack,
		// Token: 0x0400014D RID: 333
		ARBullet,
		// Token: 0x0400014E RID: 334
		Pistol,
		// Token: 0x0400014F RID: 335
		PistolBullet,
		// Token: 0x04000150 RID: 336
		WinterHat,
		// Token: 0x04000151 RID: 337
		ShigiMask,
		// Token: 0x04000152 RID: 338
		ShigiArcticMask,
		// Token: 0x04000153 RID: 339
		ShigiWolfMask,
		// Token: 0x04000154 RID: 340
		ForrestShigiMask,
		// Token: 0x04000155 RID: 341
		BorMask,
		// Token: 0x04000156 RID: 342
		BorRadMask,
		// Token: 0x04000157 RID: 343
		TokarMask,
		// Token: 0x04000158 RID: 344
		TokarAlbinoMask,
		// Token: 0x04000159 RID: 345
		TokarBlueMask,
		// Token: 0x0400015A RID: 346
		TokarParrotMask,
		// Token: 0x0400015B RID: 347
		YetiMask,
		// Token: 0x0400015C RID: 348
		YetiForrestMask,
		// Token: 0x0400015D RID: 349
		IrradiatedOwrongSeeds,
		// Token: 0x0400015E RID: 350
		PoisonSac,
		// Token: 0x0400015F RID: 351
		GoatPowerfullEngine,
		// Token: 0x04000160 RID: 352
		GoatWeakEngine,
		// Token: 0x04000161 RID: 353
		GoatMediumEngine,
		// Token: 0x04000162 RID: 354
		GoatDamagedEngine,
		// Token: 0x04000163 RID: 355
		GoatStockGearbox,
		// Token: 0x04000164 RID: 356
		GoatRoadGearbox,
		// Token: 0x04000165 RID: 357
		CleanShavenBeard,
		// Token: 0x04000166 RID: 358
		BaldHead,
		// Token: 0x04000167 RID: 359
		VehicleWrench,
		// Token: 0x04000168 RID: 360
		TorettoWheel,
		// Token: 0x04000169 RID: 361
		ManglerWheel,
		// Token: 0x0400016A RID: 362
		AutomaticDrillGreen,
		// Token: 0x0400016B RID: 363
		AutomaticDrillBlue,
		// Token: 0x0400016C RID: 364
		Fabricator,
		// Token: 0x0400016D RID: 365
		Sign,
		// Token: 0x0400016E RID: 366
		FlareGun,
		// Token: 0x0400016F RID: 367
		BlameGun,
		// Token: 0x04000170 RID: 368
		RocketLauncher,
		// Token: 0x04000171 RID: 369
		MachineWrench,
		// Token: 0x04000172 RID: 370
		WallTorch,
		// Token: 0x04000173 RID: 371
		Fireplace,
		// Token: 0x04000174 RID: 372
		BasicShack,
		// Token: 0x04000175 RID: 373
		RaidDrill,
		// Token: 0x04000176 RID: 374
		RaidDrillBit,
		// Token: 0x04000177 RID: 375
		RaidDrillMotor,
		// Token: 0x04000178 RID: 376
		RaidDrillBase,
		// Token: 0x04000179 RID: 377
		RoughDiamond,
		// Token: 0x0400017A RID: 378
		CutDiamond,
		// Token: 0x0400017B RID: 379
		DiamondDust,
		// Token: 0x0400017C RID: 380
		DiamondSaw,
		// Token: 0x0400017D RID: 381
		TokarAcid,
		// Token: 0x0400017E RID: 382
		KangaWeakEngine,
		// Token: 0x0400017F RID: 383
		KangaPowerfulEngine,
		// Token: 0x04000180 RID: 384
		KangaStandardEngine,
		// Token: 0x04000181 RID: 385
		KangaDamagedEngine,
		// Token: 0x04000182 RID: 386
		KangaRoadGearbox,
		// Token: 0x04000183 RID: 387
		KangaOffroadGearbox,
		// Token: 0x04000184 RID: 388
		KangaSawWheel,
		// Token: 0x04000185 RID: 389
		KangaKnobblerWheel,
		// Token: 0x04000186 RID: 390
		KangaPaddlinWheel,
		// Token: 0x04000187 RID: 391
		KangaCrowFrontPanel,
		// Token: 0x04000188 RID: 392
		KangaCrowRearPanel,
		// Token: 0x04000189 RID: 393
		KangaEarwigFrontPanel,
		// Token: 0x0400018A RID: 394
		KangaEarwigRearPanel,
		// Token: 0x0400018B RID: 395
		KangaRaiderFrontPanel,
		// Token: 0x0400018C RID: 396
		KangaRaiderRearPanel,
		// Token: 0x0400018D RID: 397
		KangaAngelicaMask,
		// Token: 0x0400018E RID: 398
		KangaGrade80Mask,
		// Token: 0x0400018F RID: 399
		KangaRockettoMask,
		// Token: 0x04000190 RID: 400
		KangaEvaMask,
		// Token: 0x04000191 RID: 401
		KangaZebraTechMask
	}
}
