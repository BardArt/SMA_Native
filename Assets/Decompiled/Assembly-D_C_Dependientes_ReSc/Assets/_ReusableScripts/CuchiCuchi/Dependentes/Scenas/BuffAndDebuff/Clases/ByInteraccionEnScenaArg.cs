using System;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public abstract class ByInteraccionEnScenaArg<T, T_SceneBuffStruck> : DisplayableArgumentoDeEfecto<T>, IByInteraccionEnScenaArg, IDisplayableArgumentoDeEfecto where T : ByInteraccionEnScenaArg<T, T_SceneBuffStruck> where T_SceneBuffStruck : struct, IIdentifiableBuff, IValidableBuff, IPrintableBuff, IStackableBuff<T_SceneBuffStruck>, IFloatValuableBuff, IContextValidableBuff
	{
		public T_SceneBuffStruck buffOn;

		public float? actualValue;

		public override DisplayableBuffCategory displayableBuffType => buffOn.category;

		public bool byInteraccionEnScenaBuffIsValid => buffOn.isValid;

		public IIdentifiableBuff buffOnCopy => buffOn;

		public bool buffIsOutOfContext => !buffOn.isContextValid;

		public bool TrySetyInteraccionEnScenaBuffValue(IIdentifiableBuff interaccionEnScenaBuff)
		{
			if (!(interaccionEnScenaBuff is T_SceneBuffStruck))
			{
				return false;
			}
			buffOn = (T_SceneBuffStruck)interaccionEnScenaBuff;
			return byInteraccionEnScenaBuffIsValid;
		}

		protected sealed override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return buffOn.RichPrint(delegate(string id)
			{
				MemoriaDeNpc.TryGetNombres(GlobalSingletonV2<MemoriaJson>.instance, id, out var _, out var _, out var nombreCompleto);
				return (!string.IsNullOrWhiteSpace(nombreCompleto)) ? nombreCompleto : "Forgotten".GetLocalizedText();
			}, actualValue ?? buffOn.buffValue, ModdingParser.GetLanguage());
		}
	}
}
