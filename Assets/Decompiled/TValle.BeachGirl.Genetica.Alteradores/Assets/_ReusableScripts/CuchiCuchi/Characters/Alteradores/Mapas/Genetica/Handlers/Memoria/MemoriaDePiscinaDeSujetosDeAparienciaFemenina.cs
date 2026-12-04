using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Handlers.Memoria;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Handlers.Memoria
{
	[MemoriaRelatedBehaviour]
	public class MemoriaDePiscinaDeSujetosDeAparienciaFemenina : CustomMonobehaviour, ISujetosMemoriaDePiscina<ISujetoIdentificable>
	{
		public const string rutaDeIDs = "root/Piscinas/AparienciaFisica/";

		public const string sujetoReferencedDataName = "InPool";

		private static List<string> m_temp = new List<string>();

		private IPiscinaManagerDeSujetos<ISujetoIdentificable> m_piscina;

		public static IList<ISujetoIdentificable> LeerApariencias(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				MemoriaDePiscinaDeSujetosUtil.LeerIDs("root/Piscinas/AparienciaFisica/", PiscinaID, m_temp);
				List<ISujetoIdentificable> list = new List<ISujetoIdentificable>(m_temp.Count);
				foreach (string item in m_temp)
				{
					ISujetoIdentificable sujetoIdentificable = MemoriaDeSujetosDeAparienciaFemenina.LeerSujetoDesdeMemoria(GlobalSingletonV2<MemoriaJson>.instance, item);
					if (sujetoIdentificable != null)
					{
						list.Add(sujetoIdentificable);
					}
				}
				return list;
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static void EscribirApariencias(string PiscinaID, IReadOnlyList<ISujetoIdentificable> sujetos)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			foreach (ISujetoIdentificable sujeto in sujetos)
			{
				MemoriaDeSujetosDeAparienciaFemenina.EscribirSujetoAMemoria(GlobalSingletonV2<MemoriaJson>.instance, sujeto);
				SetSujetoReferenceToPool(PiscinaID, sujeto.sujetoID.ToString());
			}
		}

		public static void BorrarApariencias(string PiscinaID, bool forzar)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				MemoriaDePiscinaDeSujetosUtil.LeerIDs("root/Piscinas/AparienciaFisica/", PiscinaID, m_temp);
				foreach (string item in m_temp)
				{
					RemoveSujetoReferenceToPool(PiscinaID, item);
					MemoriaDeSujetosDeAparienciaFemenina.BorrarNodeEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, item, forzar);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static void SetSujetosReferenceToPool(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				MemoriaDePiscinaDeSujetosUtil.LeerIDs("root/Piscinas/AparienciaFisica/", PiscinaID, m_temp);
				foreach (string item in m_temp)
				{
					SetSujetoReferenceToPool(PiscinaID, item);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static void SetSujetoReferenceToPool(string PiscinaID, string sujetoID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			MemoriaDeSujetosDeAparienciaFemenina.SetSujetoReferencia(GlobalSingletonV2<MemoriaJson>.instance, sujetoID, "InPool", PiscinaID);
		}

		public static void RemoveSujetosReferenceToPool(string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			try
			{
				MemoriaDePiscinaDeSujetosUtil.LeerIDs("root/Piscinas/AparienciaFisica/", PiscinaID, m_temp);
				foreach (string item in m_temp)
				{
					RemoveSujetoReferenceToPool(PiscinaID, item);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static void RemoveSujetoReferenceToPool(string PiscinaID, string sujetoID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string sujetoReferencia = MemoriaDeSujetosDeAparienciaFemenina.GetSujetoReferencia(GlobalSingletonV2<MemoriaJson>.instance, sujetoID, "InPool");
			if (sujetoReferencia != null)
			{
				if (PiscinaID == sujetoReferencia)
				{
					MemoriaDeSujetosDeAparienciaFemenina.DeleteSujetoReferencia(GlobalSingletonV2<MemoriaJson>.instance, sujetoID, "InPool");
				}
				else
				{
					Debug.LogError("No se pudo borrar sujeto: " + sujetoID + " de piscina: " + PiscinaID);
				}
			}
		}

		public void Init()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_piscina = GetComponentInParent<IPiscinaManagerDeSujetos<ISujetoIdentificable>>();
			if (m_piscina == null)
			{
				throw new ArgumentNullException("m_piscina", "m_piscina null reference.");
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public List<ISujetoIdentificable> LeerSujetosEnMemoria()
		{
			return LeerApariencias(m_piscina.ID) as List<ISujetoIdentificable>;
		}

		public bool EscribirSujetosEnMemoria(IReadOnlyList<ISujetoIdentificable> sujetos)
		{
			try
			{
				EscribirApariencias(m_piscina.ID, sujetos);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void LeerSujetosIDsEnMemoria(List<string> resultadoSujetosIDs)
		{
			MemoriaDePiscinaDeSujetosUtil.LeerIDs("root/Piscinas/AparienciaFisica/", m_piscina.ID, resultadoSujetosIDs);
		}

		public bool EscribirSujetosIDsEnMemoria(IReadOnlyList<ISujetoIdentificable> sujetos)
		{
			try
			{
				MemoriaDePiscinaDeSujetosUtil.EscribirIDs("root/Piscinas/AparienciaFisica/", m_piscina.ID, sujetos);
				SetSujetosReferenceToPool(m_piscina.ID);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void BorrarSujetosEnMemoria()
		{
			BorrarApariencias(m_piscina.ID, forzar: false);
		}

		public void BorrarSujetosIDsEnMemoria()
		{
			RemoveSujetosReferenceToPool(m_piscina.ID);
			MemoriaDePiscinaDeSujetosUtil.BorrarIDs("root/Piscinas/AparienciaFisica/", m_piscina.ID);
		}
	}
}
