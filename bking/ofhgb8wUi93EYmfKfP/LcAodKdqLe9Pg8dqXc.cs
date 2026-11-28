using System;
using System.Reflection;
using VBysvQJCRNZTkKT8PW;

namespace ofhgb8wUi93EYmfKfP
{
	// Token: 0x0200001E RID: 30
	internal class LcAodKdqLe9Pg8dqXc
	{
		// Token: 0x060000AD RID: 173 RVA: 0x0000529C File Offset: 0x0000369C
		internal static void Cu8gsp11kJxVL(int typemdt)
		{
			Type type = LcAodKdqLe9Pg8dqXc.MPXOBPwLe.ResolveType(33554432 + typemdt);
			foreach (FieldInfo fieldInfo in type.GetFields())
			{
				MethodInfo method = (MethodInfo)LcAodKdqLe9Pg8dqXc.MPXOBPwLe.ResolveMethod(fieldInfo.MetadataToken + 100663296);
				fieldInfo.SetValue(null, (MulticastDelegate)Delegate.CreateDelegate(type, method));
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005310 File Offset: 0x00003710
		public LcAodKdqLe9Pg8dqXc()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			base..ctor();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005320 File Offset: 0x00003720
		// Note: this type is marked as 'beforefieldinit'.
		static LcAodKdqLe9Pg8dqXc()
		{
			rDlxLn7aN7qFyA02Z7.fk5gsp1zw535o();
			LcAodKdqLe9Pg8dqXc.MPXOBPwLe = typeof(LcAodKdqLe9Pg8dqXc).Assembly.ManifestModule;
		}

		// Token: 0x040001D2 RID: 466
		internal static Module MPXOBPwLe;

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000B1 RID: 177
		internal delegate void SFU4mbT3GMret7THonf(object o);
	}
}
