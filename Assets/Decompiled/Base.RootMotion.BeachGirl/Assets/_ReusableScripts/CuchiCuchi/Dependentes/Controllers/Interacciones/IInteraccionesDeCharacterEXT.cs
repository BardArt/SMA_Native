using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public static class IInteraccionesDeCharacterEXT
	{
		private static IList<InteraccionDeCharacter> m_ejecutandoseTEMP = new List<InteraccionDeCharacter>();

		public static bool Conflictuan(this IInteraccion a, IInteraccion b)
		{
			IReadOnlyList<InteraccionEffectorParInfo> effectorsInteractions = a.datosDeParesDeEfecctors.effectorsInteractions;
			IReadOnlyList<InteraccionEffectorParInfo> effectorsInteractions2 = a.datosDeParesDeEfecctors.effectorsInteractions;
			bool conflicto = false;
			effectorsInteractions.ColisionarContraReadOnly(effectorsInteractions2, delegate(InteraccionEffectorParInfo interaccionEffectorParInfo, InteraccionEffectorParInfo interaccionEffectorParInfo2)
			{
				conflicto |= interaccionEffectorParInfo.activado && interaccionEffectorParInfo2.activado && interaccionEffectorParInfo.fullBodyBipedEffector == interaccionEffectorParInfo2.fullBodyBipedEffector;
			});
			return conflicto;
		}

		public static bool ConflictuaConAlgunaEjecutandose(this IInteraccionesDeCharacter inters, IInteraccion nonExecuting)
		{
			try
			{
				inters.GetEjecutandose(nonExecuting.interactionLayer, m_ejecutandoseTEMP);
				for (int i = 0; i < m_ejecutandoseTEMP.Count; i++)
				{
					InteraccionDeCharacter interaccionDeCharacter = m_ejecutandoseTEMP[i];
					if (!(interaccionDeCharacter?.instancia == null) && nonExecuting.Conflictuan(interaccionDeCharacter.instancia))
					{
						return true;
					}
				}
				return false;
			}
			finally
			{
				m_ejecutandoseTEMP.Clear();
			}
		}
	}
}
