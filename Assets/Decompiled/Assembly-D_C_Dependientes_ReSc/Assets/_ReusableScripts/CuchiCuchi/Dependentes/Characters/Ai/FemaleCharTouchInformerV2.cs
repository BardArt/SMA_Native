using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Estimulos;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Ai
{
	public class FemaleCharTouchInformerV2 : FemaleInformer, ICharTouchInformerV2
	{
		private SkinSensibleASemen[] m_listaPorPrioridadSemen = new SkinSensibleASemen[0];

		private HitSkinBasica[] m_listaPorPrioridad = new HitSkinBasica[0];

		private HitSkinBasica m_handSkinR;

		private HitSkinBasica m_handSkinL;

		private HitSkinBasica m_foreArmSkinR;

		private HitSkinBasica m_foreArmSkinL;

		private HitSkinBasica m_armSkinR;

		private HitSkinBasica m_armSkinL;

		private PuppetPart m_handPuppetR;

		private PuppetPart m_handPuppetL;

		private PuppetPart m_foreArmPuppetR;

		private PuppetPart m_foreArmPuppetL;

		private PuppetPart m_armPuppetR;

		private PuppetPart m_armPuppetL;

		private PuppetPart[] m_listaPorPrioridadPartes = new PuppetPart[0];

		private Comparison<((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular))> m_comparadorRecibidas;

		private FemaleSimpleAi m_FemaleSimpleAi;

		private static List<((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular))> m_TEMP_estimulosResult = new List<((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular))>();

		private List<EstimuloTactil> m_TempEstimuloTactilTuched = new List<EstimuloTactil>();

		private Dictionary<Guid, EstimuloTactil> m_TempEstimuloTactilTuchedDicc = new Dictionary<Guid, EstimuloTactil>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleSimpleAi = this.GetComponentEnRoot<FemaleSimpleAi>();
			if (m_FemaleSimpleAi == null)
			{
				throw new ArgumentNullException("m_FemaleSimpleAi", "m_FemaleSimpleAi null reference.");
			}
			m_FemaleChar.stared += M_FemaleChar_stared;
			PuppetPartes componentInChildren = m_FemaleChar.GetComponentInChildren<PuppetPartes>();
			if ((bool)componentInChildren)
			{
				componentInChildren.stared += Puppet_stared;
			}
			m_comparadorRecibidas = (((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular)) a, ((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular)) b) => b.Item1.Item1.prioridadGeneral.CompareTo(a.Item1.Item1.prioridadGeneral);
		}

		private void Puppet_stared(object obj)
		{
			PuppetPartes obj2 = obj as PuppetPartes;
			if (obj2 == null)
			{
				throw new ArgumentNullException("puppet", "puppet null reference.");
			}
			PartesDePuppet<PuppetPart> partes = obj2.partes;
			HashSetList<PuppetPart> hashSetList = new HashSetList<PuppetPart>();
			hashSetList.Add(partes.cadera);
			hashSetList.Add(partes.spine1);
			hashSetList.Add(partes.spine2);
			hashSetList.Add(partes.head);
			hashSetList.Add(partes.neck);
			foreach (PuppetPart item in partes.list)
			{
				hashSetList.Add(item);
			}
			m_listaPorPrioridadPartes = hashSetList.ToArray();
			m_handPuppetR = partes.manoR;
			m_handPuppetL = partes.manoL;
			m_foreArmPuppetR = partes.anteBrazoR;
			m_foreArmPuppetL = partes.anteBrazoL;
			m_armPuppetR = partes.brazoR;
			m_armPuppetL = partes.brazoL;
		}

		private void M_FemaleChar_stared(object obj)
		{
			FemaleSkins.HitSkins.Partes partes = m_FemaleChar.femaleSkins.hitSkins.partes;
			HashSetList<HitSkinBasica> hashSetList = new HashSetList<HitSkinBasica>();
			hashSetList.Add(partes.clitoris.a);
			hashSetList.Add(partes.clitoris.b);
			hashSetList.Add(partes.labioVaginaleBack);
			hashSetList.Add(partes.labiosVaginales.l);
			hashSetList.Add(partes.labiosVaginales.r);
			hashSetList.Add(partes.anusParedes);
			hashSetList.Add(partes.vagParedes);
			hashSetList.Add(partes.lengua);
			hashSetList.Add(partes.senos002.l);
			hashSetList.Add(partes.senos002.r);
			hashSetList.Add(partes.senos001.l);
			hashSetList.Add(partes.senos001.r);
			hashSetList.Add(partes.senos000.l);
			hashSetList.Add(partes.senos000.r);
			hashSetList.Add(partes.nalgas.l);
			hashSetList.Add(partes.nalgas.r);
			hashSetList.Add(partes.manos.l);
			hashSetList.Add(partes.manos.r);
			hashSetList.Add(partes.cabeza);
			hashSetList.Add(partes.piernas.l);
			hashSetList.Add(partes.piernas.r);
			hashSetList.Add(partes.torzo);
			hashSetList.Add(partes.pies.l);
			hashSetList.Add(partes.pies.r);
			hashSetList.Add(partes.canillas.l);
			hashSetList.Add(partes.canillas.r);
			hashSetList.Add(partes.brazos.l);
			hashSetList.Add(partes.brazos.r);
			hashSetList.Add(partes.anteBrazos.l);
			hashSetList.Add(partes.anteBrazos.r);
			foreach (HitSkinBasica hitSkin in m_FemaleChar.femaleSkins.hitSkins.hitSkins)
			{
				hashSetList.Add(hitSkin);
			}
			m_listaPorPrioridad = hashSetList.ToArray();
			HashSetList<SkinSensibleASemen> hashSetList2 = new HashSetList<SkinSensibleASemen>();
			HitSkinBasica[] listaPorPrioridad = m_listaPorPrioridad;
			foreach (HitSkinBasica hitSkinBasica in listaPorPrioridad)
			{
				if (!(hitSkinBasica == null))
				{
					SkinSensibleASemen component = hitSkinBasica.GetComponent<SkinSensibleASemen>();
					if ((bool)component)
					{
						hashSetList2.Add(component);
					}
				}
			}
			m_listaPorPrioridadSemen = hashSetList2.ToArray();
			m_handSkinR = partes.manos.r;
			m_handSkinL = partes.manos.l;
			m_foreArmSkinR = partes.anteBrazos.r;
			m_foreArmSkinL = partes.anteBrazos.l;
			m_armSkinR = partes.brazos.r;
			m_armSkinL = partes.brazos.l;
		}

		public void EstimulosProducidosPor(ICharacter productor, ICharTouchInformerV2User user, DictionaryDeEstimulosTactiles result)
		{
			for (int i = 0; i < m_listaPorPrioridad.Length; i++)
			{
				HitSkinBasica skin = m_listaPorPrioridad[i];
				ProcesarSkin(skin, productor, user, result);
			}
			for (int j = 0; j < m_listaPorPrioridadSemen.Length; j++)
			{
				SkinSensibleASemen skinSensibleASemen = m_listaPorPrioridadSemen[j];
				ProcesarSemenSkin(skinSensibleASemen, skinSensibleASemen.tocadoPorSemenDeMaleChar, productor, user, result);
			}
			for (int k = 0; k < m_listaPorPrioridadSemen.Length; k++)
			{
				SkinSensibleASemen skinSensibleASemen2 = m_listaPorPrioridadSemen[k];
				ProcesarSemenSkin(skinSensibleASemen2, skinSensibleASemen2.tocadoPorWaterDeMaleChar, productor, user, result);
			}
			for (int l = 0; l < m_listaPorPrioridadSemen.Length; l++)
			{
				SkinSensibleASemen skinSensibleASemen3 = m_listaPorPrioridadSemen[l];
				ProcesarSemenSkin(skinSensibleASemen3, skinSensibleASemen3.tocadoPorLubeDeMaleChar, productor, user, result);
			}
			for (int m = 0; m < m_listaPorPrioridadPartes.Length; m++)
			{
				PuppetPart parte = m_listaPorPrioridadPartes[m];
				ProcesarParte(parte, productor, user, result);
			}
			if (debug)
			{
				MonoBehaviour.print("****Estimulos Tactiles : " + result.Count);
				foreach (KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item in result)
				{
					foreach (ParteDelCuerpoHumano partesDelCuerpoHumanoEstimulada in item.Value.Item1.partesDelCuerpoHumanoEstimuladas)
					{
						MonoBehaviour.print("parte : " + partesDelCuerpoHumanoEstimulada);
					}
				}
			}
			if (!debugDraw)
			{
				return;
			}
			foreach (KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> item2 in result)
			{
				_ = item2;
			}
		}

		private void ProcesarSemenSkin(SkinSensibleASemen skin, SkinSensibleASemen.TocadoPorSemenDeChar tocadoPor, ICharacter productor, ICharTouchInformerV2User user, DictionaryDeEstimulosTactiles result)
		{
			if (skin == null || !skin.isActiveAndEnabled)
			{
				return;
			}
			ParteQuePuedeEstimular estimulante = ParteQuePuedeEstimular.semen;
			if (!tocadoPor.ContieneEstimuloV3<EstimuloTactilDeSemen>(productor, out var estimulo))
			{
				return;
			}
			if (result.TryGetValue(estimulo.tipo, estimulante, out (EstimuloTactil, (EstimuloTactil, int)) value))
			{
				value.Item1.AddPartesEstimuladas(estimulo.partesDelCuerpoHumanoEstimuladas);
				return;
			}
			EstimuloTactilDeSemen estimuloTactilDeSemen = user.ProducirInstancia<EstimuloTactilDeSemen>();
			if (estimuloTactilDeSemen == null)
			{
				throw new ArgumentNullException("instance", "instance null reference.");
			}
			estimulo.CopiarA(estimuloTactilDeSemen, convinarPartesEstimuladas: false);
			result.Add(estimuloTactilDeSemen.tipo, estimulante, (original: estimuloTactilDeSemen, (invertido: null, estimulanteInvertido: 0)));
		}

		private void ProcesarSkin(HitSkinBasica skin, ICharacter productor, ICharTouchInformerV2User user, DictionaryDeEstimulosTactiles result)
		{
			try
			{
				if (!(skin == null) && skin.isActiveAndEnabled)
				{
					bool flag = skin == m_handSkinR || skin == m_foreArmSkinR || skin == m_armSkinR;
					bool num = skin == m_handSkinL || skin == m_foreArmSkinL || skin == m_armSkinL;
					bool flag2 = false;
					if (flag)
					{
						flag2 |= m_FemaleSimpleAi.GetIsInteractingWithHerHandsMassage(Side.R);
					}
					if (num)
					{
						flag2 |= m_FemaleSimpleAi.GetIsInteractingWithHerHandsMassage(Side.L);
					}
					ProcesarSkin(productor, skin, m_TEMP_estimulosResult);
					if (m_TEMP_estimulosResult.Count > 1)
					{
						m_TEMP_estimulosResult.Sort(m_comparadorRecibidas);
					}
					if (m_TEMP_estimulosResult.Count > 0)
					{
						Procesar(user, flag2, result);
					}
				}
			}
			finally
			{
				m_TEMP_estimulosResult.Clear();
			}
		}

		private static void Procesar(ICharTouchInformerV2User user, bool necesitaCopiaInvertida, DictionaryDeEstimulosTactiles result)
		{
			for (int i = 0; i < m_TEMP_estimulosResult.Count; i++)
			{
				((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular)) pares = m_TEMP_estimulosResult[i];
				if (pares.Item1.Item2 == ParteQuePuedeEstimular.None)
				{
					break;
				}
				if (ProcesarReal(pares, user, result, out (int, int) key))
				{
					GenerarProcesarInvertida(pares, user, necesitaCopiaInvertida, result, key);
				}
			}
		}

		private static bool ProcesarReal(((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular)) pares, ICharTouchInformerV2User user, DictionaryDeEstimulosTactiles result, out (int direccion, int estimulante) key)
		{
			ParteQuePuedeEstimular item = pares.Item1.Item2;
			EstimuloTactil item2 = pares.Item1.Item1;
			key = (direccion: (int)item2.tipo, estimulante: (int)item);
			if (result.TryGetValue(key, out var value))
			{
				value.Item1.AddPartesEstimuladas(item2.partesDelCuerpoHumanoEstimuladas);
				return false;
			}
			EstimuloTactil estimuloTactil = user.ProducirInstancia<EstimuloTactil>();
			if (estimuloTactil == null)
			{
				throw new ArgumentNullException("instance", "instance null reference.");
			}
			item2.CopiarA(estimuloTactil, convinarPartesEstimuladas: false);
			EstimuloTactil estimuloTactil2 = null;
			if (item2.tieneCopiaInvertida)
			{
				EstimuloTactil item3 = pares.Item2.Item1;
				estimuloTactil2 = user.ProducirInstancia<EstimuloTactil>();
				if (estimuloTactil2 == null)
				{
					throw new ArgumentNullException("instanceInv", "instanceInv null reference.");
				}
				item3.CopiarA(estimuloTactil2, convinarPartesEstimuladas: false);
			}
			value = (estimuloTactil, (estimuloTactil2, (int)pares.Item2.Item2));
			result.Add(key, value);
			return true;
		}

		private static void GenerarProcesarInvertida(((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular)) pares, ICharTouchInformerV2User user, bool necesitaCopiaInvertida, DictionaryDeEstimulosTactiles result, (int direccion, int estimulante) key)
		{
			if (!necesitaCopiaInvertida)
			{
				return;
			}
			EstimuloTactil item = pares.Item1.Item1;
			if (!item.tieneCopiaInvertida && item.tipo != DireccionDeEstimulo.dada)
			{
				ParteQuePuedeEstimular parteEstimulante = pares.Item1.Item2;
				EstimuloTactil estimuloTactil = user.ProducirInstancia<EstimuloTactil>();
				if (estimuloTactil == null)
				{
					throw new ArgumentNullException("instance", "instance null reference.");
				}
				item.CopiarA(estimuloTactil, convinarPartesEstimuladas: false);
				((IInteracionEstimulanteReutilizable)estimuloTactil).GenerateNewID();
				AlternarADada(estimuloTactil, ref parteEstimulante);
				if (!result.TryGetValue(key, out var value))
				{
					Debug.LogError("deberia haber encotrado item");
					user.RetornarInstancia(estimuloTactil);
					return;
				}
				((IInteracionEstimulanteInversible)estimuloTactil).SetAsInvertedCopy((IInteracionEstimulanteBasica)value.Item1);
				estimuloTactil.SetTipoDeEstimuloTactil(TipoDeEstimuloTactilInvertido.massage);
				value.Item2 = (estimuloTactil, (int)parteEstimulante);
				result[key] = value;
			}
		}

		private static void AlternarADada(EstimuloTactil instance, ref ParteQuePuedeEstimular parteEstimulante)
		{
			instance.tipo = DireccionDeEstimulo.dada;
			ParteDelCuerpoHumano parteEstimulada = instance.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
			ParteDelCuerpoHumano parte = parteEstimulante.Switch();
			parteEstimulante = parteEstimulada.Switch();
			instance.ClearPartesEstimuladas();
			instance.AddParteEstimulada(parte);
			((IInteracionEstimulanteInversible)instance).SwitchReferencias();
		}

		private void ProcesarParte(PuppetPart parte, ICharacter productor, ICharTouchInformerV2User user, DictionaryDeEstimulosTactiles result)
		{
			try
			{
				if (!(parte == null) && parte.isActiveAndEnabled)
				{
					bool flag = parte == m_handPuppetR || parte == m_foreArmPuppetR || parte == m_armPuppetR;
					bool num = parte == m_handPuppetL || parte == m_foreArmPuppetL || parte == m_armPuppetL;
					bool flag2 = false;
					if (flag)
					{
						flag2 |= m_FemaleSimpleAi.GetIsInteractingWithHerHandsMassage(Side.R);
					}
					if (num)
					{
						flag2 |= m_FemaleSimpleAi.GetIsInteractingWithHerHandsMassage(Side.L);
					}
					ProcesarParte(productor, parte, m_TEMP_estimulosResult);
					if (m_TEMP_estimulosResult.Count > 1)
					{
						m_TEMP_estimulosResult.Sort(m_comparadorRecibidas);
					}
					if (m_TEMP_estimulosResult.Count > 0)
					{
						Procesar(user, flag2, result);
					}
				}
			}
			finally
			{
				m_TEMP_estimulosResult.Clear();
			}
		}

		private void ProcesarSkin(ICharacter productor, HitSkinBasica skin, List<((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular))> Result)
		{
			try
			{
				if (!skin.IsTouchedBy(productor, m_TempEstimuloTactilTuched))
				{
					return;
				}
				for (int i = 0; i < m_TempEstimuloTactilTuched.Count; i++)
				{
					EstimuloTactil estimuloTactil = m_TempEstimuloTactilTuched[i];
					m_TempEstimuloTactilTuchedDicc.Add(estimuloTactil.estimuloID, estimuloTactil);
				}
				for (int j = 0; j < m_TempEstimuloTactilTuched.Count; j++)
				{
					EstimuloTactil estimuloTactil2 = m_TempEstimuloTactilTuched[j];
					ParteQuePuedeEstimular estimulante = GetEstimulante(estimuloTactil2, productor, m_FemaleChar, puedeSerManos: true);
					if (!estimuloTactil2.esCopiaInvertida)
					{
						if (!estimuloTactil2.tieneCopiaInvertida)
						{
							Result.Add(((estimuloTactil2, estimulante), (null, ParteQuePuedeEstimular.None)));
							continue;
						}
						EstimuloTactil estimuloTactil3 = m_TempEstimuloTactilTuchedDicc[estimuloTactil2.estimuloInvertidoID];
						ParteQuePuedeEstimular estimulante2 = GetEstimulante(estimuloTactil3, productor, m_FemaleChar, puedeSerManos: true);
						Result.Add(((estimuloTactil2, estimulante), (estimuloTactil3, estimulante2)));
					}
				}
			}
			finally
			{
				m_TempEstimuloTactilTuchedDicc.Clear();
				m_TempEstimuloTactilTuched.Clear();
			}
		}

		private void ProcesarParte(ICharacter productor, PuppetPart parte, List<((EstimuloTactil, ParteQuePuedeEstimular), (EstimuloTactil, ParteQuePuedeEstimular))> Result)
		{
			try
			{
				if (!parte.IsTouchedBy(productor, m_TempEstimuloTactilTuched))
				{
					return;
				}
				for (int i = 0; i < m_TempEstimuloTactilTuched.Count; i++)
				{
					EstimuloTactil estimuloTactil = m_TempEstimuloTactilTuched[i];
					m_TempEstimuloTactilTuchedDicc.Add(estimuloTactil.estimuloID, estimuloTactil);
				}
				for (int j = 0; j < m_TempEstimuloTactilTuched.Count; j++)
				{
					EstimuloTactil estimuloTactil2 = m_TempEstimuloTactilTuched[j];
					ParteQuePuedeEstimular estimulante = GetEstimulante(estimuloTactil2, productor, m_FemaleChar, puedeSerManos: false);
					if (!estimuloTactil2.esCopiaInvertida)
					{
						if (!estimuloTactil2.tieneCopiaInvertida)
						{
							Result.Add(((estimuloTactil2, estimulante), (null, ParteQuePuedeEstimular.None)));
							continue;
						}
						EstimuloTactil estimuloTactil3 = m_TempEstimuloTactilTuchedDicc[estimuloTactil2.estimuloInvertidoID];
						ParteQuePuedeEstimular estimulante2 = GetEstimulante(estimuloTactil3, productor, m_FemaleChar, puedeSerManos: false);
						Result.Add(((estimuloTactil2, estimulante), (estimuloTactil3, estimulante2)));
					}
				}
			}
			finally
			{
				m_TempEstimuloTactilTuchedDicc.Clear();
				m_TempEstimuloTactilTuched.Clear();
			}
		}

		private static ParteQuePuedeEstimular GetEstimulante(EstimuloTactil est, ICharacter productor, FemaleChar m_FemaleChar, bool puedeSerManos)
		{
			ParteQuePuedeEstimular parteQuePuedeEstimular;
			if (((IInteracionEstimulanteBasica)est)?.esCopiaInvertida == true)
			{
				parteQuePuedeEstimular = m_FemaleChar.ParteQuePuedeEstimularDeTransform(est.transformEstimulante);
			}
			else
			{
				parteQuePuedeEstimular = productor.ParteQuePuedeEstimularDeTransform(est.transformEstimulante);
				if (!puedeSerManos && parteQuePuedeEstimular == ParteQuePuedeEstimular.manos)
				{
					parteQuePuedeEstimular = ParteQuePuedeEstimular.torzo;
				}
			}
			return parteQuePuedeEstimular;
		}
	}
}
