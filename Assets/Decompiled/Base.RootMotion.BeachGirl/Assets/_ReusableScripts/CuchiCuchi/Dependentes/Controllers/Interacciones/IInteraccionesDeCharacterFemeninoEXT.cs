using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public static class IInteraccionesDeCharacterFemeninoEXT
	{
		private static int? m_maxPriID;

		private static List<InteraccionDeCharacter> m_TempResultEjecutandose = new List<InteraccionDeCharacter>();

		public static int maxPriID
		{
			get
			{
				if (!m_maxPriID.HasValue)
				{
					m_maxPriID = typeof(InteraccionPrimariaName).MaxEnumValue();
				}
				return m_maxPriID.Value;
			}
		}

		public static int GetInteractionID(this InteraccionSegundariaName segundaria)
		{
			return (int)(maxPriID + 1 + segundaria);
		}

		public static int GetInteractionID(this InteraccionPrimariaName pri)
		{
			return (int)pri;
		}

		public static InteraccionSegundariaName GetInteractionSegundariaName(this int segundariaID)
		{
			return (InteraccionSegundariaName)(segundariaID - 1 - maxPriID);
		}

		public static InteraccionPrimariaName GetInteractionPrimariaName(this int priID)
		{
			return (InteraccionPrimariaName)priID;
		}

		public static InteraccionPrimariaName ObtenerCurrentCustom(this IInteraccionesDeCharacterFemenino interacciones, out bool ejecutandose)
		{
			try
			{
				interacciones.ObtenerEjecutandosePrimaria(m_TempResultEjecutandose);
				for (int i = 0; i < m_TempResultEjecutandose.Count; i++)
				{
					InteraccionDeCharacter interaccionDeCharacter = m_TempResultEjecutandose[i];
					bool flag = interaccionDeCharacter.id == InteraccionPrimariaName.customA.GetInteractionID();
					bool flag2 = interaccionDeCharacter.id == InteraccionPrimariaName.customB.GetInteractionID();
					if (flag || flag2)
					{
						if (flag)
						{
							ejecutandose = true;
							return InteraccionPrimariaName.customA;
						}
						if (flag2)
						{
							ejecutandose = true;
							return InteraccionPrimariaName.customB;
						}
					}
				}
				ejecutandose = false;
				return InteraccionPrimariaName.customA;
			}
			finally
			{
				m_TempResultEjecutandose.Clear();
			}
		}

		public static InteraccionPrimariaName ObtenerNextCustom(this IInteraccionesDeCharacterFemenino interacciones)
		{
			interacciones.ObtenerNextCustom(out var nextCustom, out var _);
			return nextCustom;
		}

		public static void ObtenerNextCustom(this IInteraccionesDeCharacterFemenino interacciones, out InteraccionPrimariaName nextCustom, out bool puedeUsarseTransicion)
		{
			try
			{
				interacciones.ObtenerEjecutandosePrimaria(m_TempResultEjecutandose);
				InteraccionPrimariaName? interaccionPrimariaName = null;
				for (int num = m_TempResultEjecutandose.Count - 1; num >= 0; num--)
				{
					InteraccionDeCharacter interaccionDeCharacter = m_TempResultEjecutandose[num];
					bool flag = interaccionDeCharacter.id == InteraccionPrimariaName.customA.GetInteractionID();
					bool flag2 = interaccionDeCharacter.id == InteraccionPrimariaName.customB.GetInteractionID();
					if (flag || flag2)
					{
						if (flag)
						{
							interaccionPrimariaName = InteraccionPrimariaName.customA;
							break;
						}
						if (flag2)
						{
							interaccionPrimariaName = InteraccionPrimariaName.customB;
							break;
						}
					}
				}
				if (!interaccionPrimariaName.HasValue)
				{
					puedeUsarseTransicion = false;
					nextCustom = InteraccionPrimariaName.customA;
					return;
				}
				if (interaccionPrimariaName.Value == InteraccionPrimariaName.customA)
				{
					puedeUsarseTransicion = true;
					nextCustom = InteraccionPrimariaName.customB;
					return;
				}
				if (interaccionPrimariaName.Value == InteraccionPrimariaName.customB)
				{
					puedeUsarseTransicion = true;
					nextCustom = InteraccionPrimariaName.customA;
					return;
				}
				throw new ArgumentOutOfRangeException();
			}
			finally
			{
				m_TempResultEjecutandose.Clear();
			}
		}
	}
}
