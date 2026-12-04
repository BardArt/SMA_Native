using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Alteradores;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Rangos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders.DeMateriales
{
	[LabelLocalizado("<i>Materials:</i> Body 2", "US")]
	public sealed class AlteracionesDeMateralesDeCuerpoGeneral : HolderTetraDeAlteradores<AlteradorGenericoDirectoTripleConInicial, AlteradorGenericoDirectoQuadrupleConInicial, AlteradorGenericoDirectoSingleConInicial, AlteradorGenericoDeIndex>
	{
		[Serializable]
		public class Rangos
		{
			[Serializable]
			public class Rango
			{
				[Range(0f, 1f)]
				public float min;

				[Range(0f, 2f)]
				public float max = 1f;
			}

			[Serializable]
			public class RangosDecolor
			{
				[Range(-360f, 360f)]
				public float minHue;

				[Range(-360f, 360f)]
				public float maxHue = 360f;

				[Range(0f, 100f)]
				public float minSaturation;

				[Range(0f, 100f)]
				public float maxSaturation = 100f;

				[Range(0f, 100f)]
				public float minBrightness;

				[Range(0f, 100f)]
				public float maxBrightness = 100f;

				[Range(0f, 100f)]
				public float minAlpha;

				[Range(0f, 100f)]
				public float maxAlpha = 100f;
			}

			public Rango normalSegundariaPezones = new Rango
			{
				min = 0.625f,
				max = 1.6f
			};

			public Rango normalSegundariaVag = new Rango
			{
				min = 0.33f,
				max = 3f
			};

			public Rango normalSegundariaAnus = new Rango
			{
				min = 0.33f,
				max = 3f
			};

			public Rango brilloSegundariaPezones = new Rango
			{
				min = 0.666f,
				max = 1.5f
			};

			public Rango brilloSegundariaVag = new Rango
			{
				min = 0.666f,
				max = 1.5f
			};

			public Rango brilloSegundariaAnus = new Rango
			{
				min = 0.666f,
				max = 1.5f
			};

			public RangosDecolor pezones = new RangosDecolor
			{
				minHue = -10f,
				maxHue = 25f,
				minSaturation = 50f,
				maxSaturation = 100f,
				minBrightness = 30f,
				maxBrightness = 75f
			};

			public RangosDecolor vag = new RangosDecolor
			{
				minHue = -10f,
				maxHue = 25f,
				minSaturation = 0f,
				maxSaturation = 60f,
				minBrightness = 50f,
				maxBrightness = 100f
			};

			public RangosDecolor anus = new RangosDecolor
			{
				minHue = -10f,
				maxHue = 35f,
				minSaturation = 0f,
				maxSaturation = 40f,
				minBrightness = 45f,
				maxBrightness = 100f
			};

			public RangosDecolor nails = new RangosDecolor
			{
				minSaturation = 9f,
				minBrightness = 10f
			};
		}

		public bool syncPubesACejasAColorSiEsRequerido = true;

		public bool usarColoreadorDePezones = true;

		public Rangos rangos = new Rangos();

		private ControlladorDeFemalePiel m_PielController;

		private ControlladorDeFemalePubesApariencia m_pubesController;

		private ControlladorDeFemalePielBrillo m_ControlladorDeFemalePielBrillo;

		private ControlladorDeFemalePielNormal m_ControlladorDeFemalePielNormal;

		private ModificadorDeFloat m_normalPezonesMod;

		private ModificadorDeFloat m_normalSegundariaVagMod;

		private ModificadorDeFloat m_normalSegundariaAnusMod;

		private ModificadorDeFloat m_brilloSegundariaPezonesMod;

		private ModificadorDeFloat m_brilloSegundariaVagMod;

		private ModificadorDeFloat m_brilloSegundariaAnusMod;

		[NonSerialized]
		private AlteradorGenericoDirectoQuadrupleConInicial m_alteradorDeColorDeNipples;

		[NonSerialized]
		private AlteradorGenericoDirectoTripleConInicial m_alteradorDeColorDePubes;

		private AlteracionesDeMateralesDeCabezaGeneral m_AlteracionesDeMateralesDeCabezaGeneral;

		private IHolderDeAlteradoresDeColorDeCabello m_AlteradoresDeColorDeCabello;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AlteracionesDeMateralesDeCabezaGeneral = this.GetComponentEnCharacter<AlteracionesDeMateralesDeCabezaGeneral>();
			m_AlteradoresDeColorDeCabello = this.GetComponentEnCharacter<IHolderDeAlteradoresDeColorDeCabello>();
			m_PielController = this.GetComponentEnCharacter<ControlladorDeFemalePiel>();
			if (m_PielController == null)
			{
				throw new ArgumentNullException("m_PielController", "m_PielController null reference.");
			}
			m_pubesController = this.GetComponentEnCharacter<ControlladorDeFemalePubesApariencia>();
			m_ControlladorDeFemalePielBrillo = this.GetComponentEnCharacter<ControlladorDeFemalePielBrillo>();
			if (m_ControlladorDeFemalePielBrillo == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePielBrillo", "m_ControlladorDeFemalePielBrillo null reference.");
			}
			m_ControlladorDeFemalePielNormal = this.GetComponentEnCharacter<ControlladorDeFemalePielNormal>();
			if (m_ControlladorDeFemalePielNormal == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemalePielNormal", "m_ControlladorDeFemalePielNormal null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed += Instance_changed;
			if (m_AlteracionesDeMateralesDeCabezaGeneral != null)
			{
				m_AlteracionesDeMateralesDeCabezaGeneral.onCejasColorChanged += M_AlteracionesDeMateralesDeCabezaGeneral_onCejasColorChanged;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_normalPezonesMod?.TryRemoverDeOwner();
			m_normalSegundariaVagMod?.TryRemoverDeOwner();
			m_normalSegundariaAnusMod?.TryRemoverDeOwner();
			m_brilloSegundariaPezonesMod?.TryRemoverDeOwner();
			m_brilloSegundariaVagMod?.TryRemoverDeOwner();
			m_brilloSegundariaAnusMod?.TryRemoverDeOwner();
			if (Singleton<ConfiguracionGeneralDeGamePlay>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed -= Instance_changed;
			}
			if (m_AlteracionesDeMateralesDeCabezaGeneral != null)
			{
				m_AlteracionesDeMateralesDeCabezaGeneral.onCejasColorChanged -= M_AlteracionesDeMateralesDeCabezaGeneral_onCejasColorChanged;
			}
		}

		private void Instance_changed(ConfiguracionGeneralDeGamePlay obj)
		{
			if (m_alteradorDeColorDeNipples != null)
			{
				m_alteradorDeColorDeNipples.flagForceUpdate = true;
			}
			if (m_alteradorDeColorDePubes != null)
			{
				m_alteradorDeColorDePubes.flagForceUpdate = true;
			}
		}

		private void M_AlteracionesDeMateralesDeCabezaGeneral_onCejasColorChanged()
		{
			if (m_alteradorDeColorDePubes != null)
			{
				m_alteradorDeColorDePubes.flagForceUpdate = true;
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDirectoTripleConInicial> resultado)
		{
			AlteradorGenericoDirectoTripleConInicial item = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_FingerNails, this, delegate(float a, float b, float c)
			{
				m_PielController.colorDeFingerNails.hue.SetBase(a);
				m_PielController.colorDeFingerNails.saturation.SetBase(b);
				m_PielController.colorDeFingerNails.value.SetBase(c);
				m_PielController.ActualizarColorFingerNails();
			}, GetterColorFingerNails, rangos.nails.minHue / 360f, rangos.nails.maxHue / 360f, rangos.nails.minSaturation / 100f, rangos.nails.maxSaturation / 100f, rangos.nails.minBrightness / 100f, rangos.nails.maxBrightness / 100f);
			AlteradorGenericoDirectoTripleConInicial item2 = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_ToeNails, this, delegate(float a, float b, float c)
			{
				m_PielController.colorDeToeNails.hue.SetBase(a);
				m_PielController.colorDeToeNails.saturation.SetBase(b);
				m_PielController.colorDeToeNails.value.SetBase(c);
				m_PielController.ActualizarColorToeNails();
			}, GetterColorToeNails, rangos.nails.minHue / 360f, rangos.nails.maxHue / 360f, rangos.nails.minSaturation / 100f, rangos.nails.maxSaturation / 100f, rangos.nails.minBrightness / 100f, rangos.nails.maxBrightness / 100f);
			resultado.Add(item);
			resultado.Add(item2);
			if (!(m_pubesController != null))
			{
				return;
			}
			m_alteradorDeColorDePubes = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Pubes, this, delegate(float a, float b, float c)
			{
				if (syncPubesACejasAColorSiEsRequerido && Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.syncEyebrowAndPubesColors && m_AlteracionesDeMateralesDeCabezaGeneral != null)
				{
					float a2;
					float b2;
					float c2;
					if (Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.syncHairAndEyebrowColors && m_AlteradoresDeColorDeCabello != null)
					{
						m_AlteradoresDeColorDeCabello.GetValoresDeAlteradorDeColorDeCabello(out a2, out b2, out c2);
					}
					else
					{
						m_AlteracionesDeMateralesDeCabezaGeneral.GetValoresDeAlteradorDeColorDeCejas(out a2, out b2, out c2);
					}
					a = a2 / 100f;
					b = b2 / 100f;
					c = c2 / 100f;
				}
				Color input = Color.HSVToRGB(a, b, c);
				input = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.pubesHueConstraint.Apply(input);
				Color.RGBToHSV(input, out a, out b, out c);
				m_pubesController.colorDePubes.hue.SetBase(a);
				m_pubesController.colorDePubes.saturation.SetBase(b);
				m_pubesController.colorDePubes.value.SetBase(c);
				m_pubesController.ActualizarColorPubes();
			}, GetterColorPubes, DiccionarioDeRangosDeColores.pubes.minHue / 360f, DiccionarioDeRangosDeColores.pubes.maxHue / 360f, DiccionarioDeRangosDeColores.pubes.minSaturation / 100f, DiccionarioDeRangosDeColores.pubes.maxSaturation / 100f, DiccionarioDeRangosDeColores.pubes.minBrightness / 100f, DiccionarioDeRangosDeColores.pubes.maxBrightness / 100f);
			resultado.Add(m_alteradorDeColorDePubes);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoQuadrupleConInicial> resultado)
		{
			if (usarColoreadorDePezones)
			{
				m_alteradorDeColorDeNipples = new AlteradorGenericoDirectoQuadrupleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Pezones, this, delegate(float a, float b, float c, float d)
				{
					Color input = Color.HSVToRGB(a, b, c);
					input = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.nippleHueConstraint.Apply(input);
					Color.RGBToHSV(input, out a, out b, out c);
					m_PielController.colorDePezones.hue.SetBase(a);
					m_PielController.colorDePezones.saturation.SetBase(b);
					m_PielController.colorDePezones.value.SetBase(c);
					m_PielController.colorDePezones.alpha.SetBase(1f);
					m_PielController.ActualizarColorPezones();
				}, GetterColorPezones, rangos.pezones.minHue / 360f, rangos.pezones.maxHue / 360f, rangos.pezones.minSaturation / 100f, rangos.pezones.maxSaturation / 100f, rangos.pezones.minBrightness / 100f, rangos.pezones.maxBrightness / 100f, rangos.pezones.minAlpha / 100f, rangos.pezones.maxAlpha / 100f);
				resultado.Add(m_alteradorDeColorDeNipples);
			}
			AlteradorGenericoDirectoQuadrupleConInicial item = new AlteradorGenericoDirectoQuadrupleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Vag, this, delegate(float a, float b, float c, float d)
			{
				m_PielController.colorDeVag.hue.SetBase(a);
				m_PielController.colorDeVag.saturation.SetBase(b);
				m_PielController.colorDeVag.value.SetBase(c);
				m_PielController.colorDeVag.alpha.SetBase(1f);
				m_PielController.ActualizarColorVag();
			}, GetterColorVag, rangos.vag.minHue / 360f, rangos.vag.maxHue / 360f, rangos.vag.minSaturation / 100f, rangos.vag.maxSaturation / 100f, rangos.vag.minBrightness / 100f, rangos.vag.maxBrightness / 100f, rangos.vag.minAlpha / 100f, rangos.vag.maxAlpha / 100f);
			AlteradorGenericoDirectoQuadrupleConInicial item2 = new AlteradorGenericoDirectoQuadrupleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Ano, this, delegate(float a, float b, float c, float d)
			{
				m_PielController.colorDeAnus.hue.SetBase(a);
				m_PielController.colorDeAnus.saturation.SetBase(b);
				m_PielController.colorDeAnus.value.SetBase(c);
				m_PielController.colorDeAnus.alpha.SetBase(1f);
				m_PielController.ActualizarColorAnus();
			}, GetterColorAnus, rangos.anus.minHue / 360f, rangos.anus.maxHue / 360f, rangos.anus.minSaturation / 100f, rangos.anus.maxSaturation / 100f, rangos.anus.minBrightness / 100f, rangos.anus.maxBrightness / 100f, rangos.anus.minAlpha / 100f, rangos.anus.maxAlpha / 100f);
			resultado.Add(item);
			resultado.Add(item2);
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoDirectoSingleConInicial> resultado)
		{
			m_normalPezonesMod = m_ControlladorDeFemalePielNormal.pezones.ObtenerModificadorNotNull(this);
			m_normalSegundariaVagMod = m_ControlladorDeFemalePielNormal.vagDetail.ObtenerModificadorNotNull(this);
			m_normalSegundariaAnusMod = m_ControlladorDeFemalePielNormal.anusDetail.ObtenerModificadorNotNull(this);
			m_brilloSegundariaPezonesMod = m_ControlladorDeFemalePielBrillo.pezonesDetail.ObtenerModificadorNotNull(this);
			m_brilloSegundariaVagMod = m_ControlladorDeFemalePielBrillo.vagDetail.ObtenerModificadorNotNull(this);
			m_brilloSegundariaAnusMod = m_ControlladorDeFemalePielBrillo.anusDetail.ObtenerModificadorNotNull(this);
			AlteradorGenericoDirectoSingleConInicial item = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalSecondaryPezones, this, delegate(float a)
			{
				m_normalPezonesMod.valor.valor = a;
				m_ControlladorDeFemalePielNormal.ActualizarPezones();
			}, () => m_normalPezonesMod.valor.valor, rangos.normalSegundariaPezones.min, rangos.normalSegundariaPezones.max);
			AlteradorGenericoDirectoSingleConInicial item2 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalSecondaryVag, this, delegate(float a)
			{
				m_normalSegundariaVagMod.valor.valor = a;
				m_ControlladorDeFemalePielNormal.ActualizarVagDetail();
			}, () => m_normalSegundariaVagMod.valor.valor, rangos.normalSegundariaVag.min, rangos.normalSegundariaVag.max);
			AlteradorGenericoDirectoSingleConInicial item3 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalSecondaryAnus, this, delegate(float a)
			{
				m_normalSegundariaAnusMod.valor.valor = a;
				m_ControlladorDeFemalePielNormal.ActualizarAnusDetail();
			}, () => m_normalSegundariaAnusMod.valor.valor, rangos.normalSegundariaAnus.min, rangos.normalSegundariaAnus.max);
			AlteradorGenericoDirectoSingleConInicial item4 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_BrilloSecondaryPezones, this, delegate(float a)
			{
				m_brilloSegundariaPezonesMod.valor.valor = a;
				m_ControlladorDeFemalePielBrillo.ActualizarPezonesDetail();
			}, () => m_brilloSegundariaPezonesMod.valor.valor, rangos.brilloSegundariaPezones.min, rangos.brilloSegundariaPezones.max);
			AlteradorGenericoDirectoSingleConInicial item5 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_BrilloSecondaryVag, this, delegate(float a)
			{
				m_brilloSegundariaVagMod.valor.valor = a;
				m_ControlladorDeFemalePielBrillo.ActualizarVagDetail();
			}, () => m_brilloSegundariaVagMod.valor.valor, rangos.brilloSegundariaVag.min, rangos.brilloSegundariaVag.max);
			AlteradorGenericoDirectoSingleConInicial item6 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_BrilloSecondaryAnus, this, delegate(float a)
			{
				m_brilloSegundariaAnusMod.valor.valor = a;
				m_ControlladorDeFemalePielBrillo.ActualizarAnusDetail();
			}, () => m_brilloSegundariaAnusMod.valor.valor, rangos.brilloSegundariaAnus.min, rangos.brilloSegundariaAnus.max);
			resultado.Add(item);
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
			resultado.Add(item5);
			resultado.Add(item6);
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoDeIndex> resultado)
		{
			if (m_pubesController != null)
			{
				AlteradorGenericoDeIndex item = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_Pubes, this, delegate
				{
					if (m_pubesController.indexDeMainTexture < 0)
					{
						int num = UnityEngine.Random.Range(0, m_pubesController.cantidadDeTexturas);
						m_pubesController.ChangeTo(num);
						return num;
					}
					return m_pubesController.indexDeMainTexture;
				}, () => m_pubesController.cantidadDeTexturas, delegate(int v)
				{
					m_pubesController.ChangeTo(v);
				});
				resultado.Add(item);
			}
			AlteradorGenericoDeIndex item2 = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_Pezones, this, delegate
			{
				if (m_PielController.indexDePezonesTexture < 0)
				{
					int num = UnityEngine.Random.Range(0, m_PielController.cantidadDeTexturasPezones);
					m_PielController.ChangePezonesTexturesTo(num);
					return num;
				}
				return m_PielController.indexDePezonesTexture;
			}, () => m_PielController.cantidadDeTexturasPezones, delegate(int v)
			{
				m_PielController.ChangePezonesTexturesTo(v);
			});
			resultado.Add(item2);
		}

		private void GetterColorPubes(out float a, out float b, out float c)
		{
			a = m_pubesController.colorDePubes.hue.@base;
			b = m_pubesController.colorDePubes.saturation.@base;
			c = m_pubesController.colorDePubes.value.@base;
		}

		private void GetterColorVag(out float a, out float b, out float c, out float d)
		{
			a = m_PielController.colorDeVag.hue.@base;
			b = m_PielController.colorDeVag.saturation.@base;
			c = m_PielController.colorDeVag.value.@base;
			d = m_PielController.colorDeVag.alpha.@base;
		}

		private void GetterColorAnus(out float a, out float b, out float c, out float d)
		{
			a = m_PielController.colorDeAnus.hue.@base;
			b = m_PielController.colorDeAnus.saturation.@base;
			c = m_PielController.colorDeAnus.value.@base;
			d = m_PielController.colorDeAnus.alpha.@base;
		}

		private void GetterColorPezones(out float a, out float b, out float c, out float d)
		{
			a = m_PielController.colorDePezones.hue.@base;
			b = m_PielController.colorDePezones.saturation.@base;
			c = m_PielController.colorDePezones.value.@base;
			d = m_PielController.colorDePezones.alpha.@base;
		}

		private void GetterColorFingerNails(out float a, out float b, out float c)
		{
			a = m_PielController.colorDeFingerNails.hue.@base;
			b = m_PielController.colorDeFingerNails.saturation.@base;
			c = m_PielController.colorDeFingerNails.value.@base;
		}

		private void GetterColorToeNails(out float a, out float b, out float c)
		{
			a = m_PielController.colorDeToeNails.hue.@base;
			b = m_PielController.colorDeToeNails.saturation.@base;
			c = m_PielController.colorDeToeNails.value.@base;
		}
	}
}
