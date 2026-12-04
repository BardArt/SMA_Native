using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders.DeMateriales
{
	[LabelLocalizado("<i>Materials:</i> Head", "US")]
	public sealed class AlteracionesDeMateralesDeCabezaGeneral : HolderTetraDeAlteradores<AlteradorGenericoDeIndex, AlteradorGenericoDirectoQuadrupleConInicial, AlteradorGenericoDirectoTripleConInicial, AlteradorGenericoDirectoSingleConInicial>
	{
		[Serializable]
		public class Rangos
		{
			[Serializable]
			public class Rango
			{
				[Range(0f, 1f)]
				public float min;

				[Range(0f, 5f)]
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

			public Rango cejasNormal = new Rango
			{
				min = 0.25f,
				max = 5f
			};

			public Rango cejasOcclusion = new Rango
			{
				min = 0.75f,
				max = 1.5f
			};

			public Rango labiosNormal = new Rango
			{
				min = 0.5f,
				max = 2f
			};

			public Rango labiosSegundaryNormal = new Rango
			{
				min = 0.5f,
				max = 2f
			};

			public Rango labiosBrillo = new Rango
			{
				min = 0f,
				max = 1.75f
			};

			public RangosDecolor labios = new RangosDecolor
			{
				minHue = -100f,
				maxHue = 40f,
				minSaturation = 50f,
				maxSaturation = 100f,
				minBrightness = 0f,
				maxBrightness = 100f
			};

			public RangosDecolor dientes = new RangosDecolor
			{
				minHue = 50f,
				maxHue = 70f,
				minSaturation = 0f,
				maxSaturation = 4f,
				minBrightness = 85f,
				maxBrightness = 100f
			};

			public RangosDecolor cejas = new RangosDecolor
			{
				minHue = 0f,
				maxHue = 360f,
				minSaturation = 80f,
				maxSaturation = 100f,
				minBrightness = 0f,
				maxBrightness = 90f,
				minAlpha = 50f
			};

			public RangosDecolor eyeLashes = new RangosDecolor
			{
				minSaturation = 80f,
				maxSaturation = 100f,
				maxBrightness = 10f,
				minAlpha = 70f
			};
		}

		public bool usarColoreadorDeLabios = true;

		public bool usarColoreadorDeCejas = true;

		public bool syncCejasACabelloColorSiEsRequerido = true;

		public Rangos rangos = new Rangos();

		private ControlladorDeFemalePiel m_PielController;

		private ControlladorDeFemaleCejasApariencia m_cejasController;

		private ControlladorDeFemaleEyeLashesApariencia m_eyeLashesController;

		private ControlladorDeFemaleMakeUp m_ControlladorDeFemaleMakeUp;

		private ControlladorDeFemalePielBrillo m_ControlladorDeFemalePielBrillo;

		private ControlladorDeFemalePielNormal m_ControlladorDeFemalePielNormal;

		private ModificadorDeFloat m_normalLabiosMod;

		private ModificadorDeFloat m_normalSegundariaLabiosMod;

		private ModificadorDeFloat m_brilloLabiosMod;

		private ModificadorDeFloat m_normalCejasMod;

		[NonSerialized]
		private AlteradorGenericoDirectoQuadrupleConInicial m_alteradorDeColorDeCejas;

		[NonSerialized]
		private AlteradorGenericoDirectoQuadrupleConInicial m_alteradorDeColorDeLabios;

		private IHolderDeAlteradoresDeColorDeCabello m_AlteradoresDeColorDeCabello;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		public event Action onCejasColorChanged;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_cejasController = this.GetComponentEnCharacter<ControlladorDeFemaleCejasApariencia>();
			m_eyeLashesController = this.GetComponentEnCharacter<ControlladorDeFemaleEyeLashesApariencia>();
			m_PielController = this.GetComponentEnCharacter<ControlladorDeFemalePiel>();
			m_ControlladorDeFemaleMakeUp = this.GetComponentEnCharacter<ControlladorDeFemaleMakeUp>();
			m_AlteradoresDeColorDeCabello = this.GetComponentEnCharacter<IHolderDeAlteradoresDeColorDeCabello>();
			if (m_PielController == null)
			{
				throw new ArgumentNullException("m_PielController", "m_PielController null reference.");
			}
			if (m_cejasController == null)
			{
				throw new ArgumentNullException("m_cejasController", "m_cejasController null reference.");
			}
			if (m_eyeLashesController == null)
			{
				throw new ArgumentNullException("m_pestañasController", "m_pestañasController null reference.");
			}
			if (m_ControlladorDeFemaleMakeUp == null)
			{
				throw new ArgumentNullException("m_ControlladorDeFemaleMakeUp", "m_ControlladorDeFemaleMakeUp null reference.");
			}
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
			if (m_AlteradoresDeColorDeCabello != null)
			{
				m_AlteradoresDeColorDeCabello.onAlteradorDeColorChanged += M_AlteradoresDeColorDeCabello_onAlteradorDeColorChanged;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_normalLabiosMod?.TryRemoverDeOwner();
			m_normalSegundariaLabiosMod?.TryRemoverDeOwner();
			m_brilloLabiosMod?.TryRemoverDeOwner();
			m_normalCejasMod?.TryRemoverDeOwner();
			if (Singleton<ConfiguracionGeneralDeGamePlay>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeGamePlay>.instance.changed -= Instance_changed;
			}
			if (m_AlteradoresDeColorDeCabello != null)
			{
				m_AlteradoresDeColorDeCabello.onAlteradorDeColorChanged -= M_AlteradoresDeColorDeCabello_onAlteradorDeColorChanged;
			}
		}

		private void M_AlteradoresDeColorDeCabello_onAlteradorDeColorChanged()
		{
			if (m_alteradorDeColorDeCejas != null)
			{
				m_alteradorDeColorDeCejas.flagForceUpdate = true;
			}
		}

		private void Instance_changed(ConfiguracionGeneralDeGamePlay obj)
		{
			if (m_alteradorDeColorDeCejas != null)
			{
				m_alteradorDeColorDeCejas.flagForceUpdate = true;
			}
			if (m_alteradorDeColorDeLabios != null)
			{
				m_alteradorDeColorDeLabios.flagForceUpdate = true;
			}
		}

		public void GetValoresDeAlteradorDeColorDeCejas(out float a, out float b, out float c)
		{
			if (m_alteradorDeColorDeCejas == null)
			{
				a = 0f;
				b = 0f;
				c = 0f;
			}
			else
			{
				a = m_alteradorDeColorDeCejas.a;
				b = m_alteradorDeColorDeCejas.b;
				c = m_alteradorDeColorDeCejas.c;
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDeIndex> resultado)
		{
			AlteradorGenericoDeIndex item = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_HeadDecals, this, () => m_ControlladorDeFemaleMakeUp.indexDeTexture, () => m_ControlladorDeFemaleMakeUp.cantidadDeTexturas, delegate(int v)
			{
				m_ControlladorDeFemaleMakeUp.ChangeTo(v);
			});
			resultado.Add(item);
			AlteradorGenericoDeIndex item2 = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_Ceja_L, this, () => m_cejasController.indexDeMainTextureL, () => m_cejasController.cantidadDeTexturas, delegate(int v)
			{
				m_cejasController.ChangeLTo(v);
			});
			AlteradorGenericoDeIndex item3 = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_Ceja_R, this, () => m_cejasController.indexDeMainTextureR, () => m_cejasController.cantidadDeTexturas, delegate(int v)
			{
				m_cejasController.ChangeRTo(v);
			});
			AlteradorGenericoDeIndex item4 = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_EyeLashes, this, () => m_eyeLashesController.indexDeMainTexture, () => m_eyeLashesController.cantidadDeTexturas, delegate(int v)
			{
				m_eyeLashesController.ChangeTo(v);
			});
			AlteradorGenericoDeIndex item5 = new AlteradorGenericoDeIndex(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_NormalLabios, this, () => m_ControlladorDeFemalePielNormal.indexDeLabiosNormalTexture, () => m_ControlladorDeFemalePielNormal.cantidadDeLabiosTexture, delegate(int v)
			{
				m_ControlladorDeFemalePielNormal.ChangeLabiosNormalTo(v);
			});
			resultado.Add(item2);
			resultado.Add(item3);
			resultado.Add(item4);
			resultado.Add(item5);
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoDirectoQuadrupleConInicial> resultado)
		{
			if (usarColoreadorDeLabios)
			{
				m_alteradorDeColorDeLabios = new AlteradorGenericoDirectoQuadrupleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Labios, this, delegate(float a, float b, float c, float d)
				{
					Color input = Color.HSVToRGB(a, b, c);
					input = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.lipstickHueConstraint.Apply(input);
					Color.RGBToHSV(input, out a, out b, out c);
					m_PielController.colorDeLabios.hue.SetBase(a);
					m_PielController.colorDeLabios.saturation.SetBase(b);
					m_PielController.colorDeLabios.value.SetBase(c);
					m_PielController.colorDeLabios.alpha.SetBase(d);
					m_PielController.ActualizarColorLabios();
				}, GetterColorLabios, rangos.labios.minHue / 360f, rangos.labios.maxHue / 360f, rangos.labios.minSaturation / 100f, rangos.labios.maxSaturation / 100f, rangos.labios.minBrightness / 100f, rangos.labios.maxBrightness / 100f, rangos.labios.minAlpha / 100f, rangos.labios.maxAlpha / 100f);
				resultado.Add(m_alteradorDeColorDeLabios);
			}
			if (usarColoreadorDeCejas)
			{
				m_alteradorDeColorDeCejas = new AlteradorGenericoDirectoQuadrupleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Cejas, this, delegate(float a, float b, float c, float d)
				{
					if (syncCejasACabelloColorSiEsRequerido && Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.syncHairAndEyebrowColors && m_AlteradoresDeColorDeCabello != null)
					{
						m_AlteradoresDeColorDeCabello.GetValoresDeAlteradorDeColorDeCabello(out var a2, out var b2, out var c2);
						a = Mathf.Lerp(a, a2 / 100f, 0.95f);
						b = Mathf.Lerp(b, b2 / 100f, 0.666f);
						c = Mathf.Lerp(c, c2 / 100f, 0.666f);
					}
					Color input = Color.HSVToRGB(a, b, c);
					input = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.eyebrowHueConstraint.Apply(input);
					Color.RGBToHSV(input, out a, out b, out c);
					m_cejasController.colorDeCejas.hue.baseSetter = a;
					m_cejasController.colorDeCejas.saturation.baseSetter = b;
					m_cejasController.colorDeCejas.value.baseSetter = c;
					m_cejasController.colorDeCejas.alpha.baseSetter = d;
					m_cejasController.ActualizarColorCejas();
					this.onCejasColorChanged?.Invoke();
				}, GetterColorCejas, rangos.cejas.minHue / 360f, rangos.cejas.maxHue / 360f, rangos.cejas.minSaturation / 100f, rangos.cejas.maxSaturation / 100f, rangos.cejas.minBrightness / 100f, rangos.cejas.maxBrightness / 100f, rangos.cejas.minAlpha / 100f, rangos.cejas.maxAlpha / 100f);
				resultado.Add(m_alteradorDeColorDeCejas);
			}
			AlteradorGenericoDirectoQuadrupleConInicial item = new AlteradorGenericoDirectoQuadrupleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_EyeLashes, this, delegate(float a, float b, float c, float d)
			{
				m_eyeLashesController.color.hue.baseSetter = a;
				m_eyeLashesController.color.saturation.baseSetter = b;
				m_eyeLashesController.color.value.baseSetter = c;
				m_eyeLashesController.color.alpha.baseSetter = d;
				m_eyeLashesController.ActualizarColor();
			}, GetterColorEyeLash, rangos.eyeLashes.minHue / 360f, rangos.eyeLashes.maxHue / 360f, rangos.eyeLashes.minSaturation / 100f, rangos.eyeLashes.maxSaturation / 100f, rangos.eyeLashes.minBrightness / 100f, rangos.eyeLashes.maxBrightness / 100f, rangos.eyeLashes.minAlpha / 100f, rangos.eyeLashes.maxAlpha / 100f);
			resultado.Add(item);
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoDirectoTripleConInicial> resultado)
		{
			AlteradorGenericoDirectoTripleConInicial alteradorGenericoDirectoTripleConInicial = new AlteradorGenericoDirectoTripleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_Dientes, this, delegate(float a, float b, float c)
			{
				m_PielController.colorDeDientes.hue.SetBase(a);
				m_PielController.colorDeDientes.saturation.SetBase(b);
				m_PielController.colorDeDientes.value.SetBase(c);
				m_PielController.ActualizarColorDientes();
			}, GetterColorDientes, rangos.dientes.minHue / 360f, rangos.dientes.maxHue / 360f, rangos.dientes.minSaturation / 100f, rangos.dientes.maxSaturation / 100f, rangos.dientes.minBrightness / 100f, rangos.dientes.maxBrightness / 100f);
			alteradorGenericoDirectoTripleConInicial.esVolatil = true;
			resultado.Add(alteradorGenericoDirectoTripleConInicial);
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoDirectoSingleConInicial> resultado)
		{
			m_normalLabiosMod = m_ControlladorDeFemalePielNormal.labios.ObtenerModificadorNotNull(this);
			m_normalSegundariaLabiosMod = m_ControlladorDeFemalePielNormal.labiosDetail.ObtenerModificadorNotNull(this);
			m_brilloLabiosMod = m_ControlladorDeFemalePielBrillo.labios.ObtenerModificadorNotNull(this);
			m_normalCejasMod = m_cejasController.normal.ObtenerModificadorNotNull(this);
			AlteradorGenericoDirectoSingleConInicial item = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Textureador_HeadDecalsAlpha, this, delegate(float a)
			{
				m_ControlladorDeFemaleMakeUp.alpha.baseSetter = a;
				m_ControlladorDeFemaleMakeUp.ActualizarMateriales();
			}, () => m_ControlladorDeFemaleMakeUp.alpha.@base, 0f, 1f);
			resultado.Add(item);
			AlteradorGenericoDirectoSingleConInicial item2 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalCejas, this, delegate(float a)
			{
				m_normalCejasMod.valor.valor = a;
				m_cejasController.ActualizarNormal();
			}, () => m_normalCejasMod.valor.valor, rangos.cejasNormal.min, rangos.cejasNormal.max);
			resultado.Add(item2);
			AlteradorGenericoDirectoSingleConInicial item3 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalLabios, this, delegate(float a)
			{
				m_normalLabiosMod.valor.valor = a;
				m_ControlladorDeFemalePielNormal.ActualizarLabios();
			}, () => m_normalLabiosMod.valor.valor, rangos.labiosNormal.min, rangos.labiosNormal.max);
			AlteradorGenericoDirectoSingleConInicial item4 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_NormalSecondaryLabios, this, delegate(float a)
			{
				m_normalSegundariaLabiosMod.valor.valor = a;
				m_ControlladorDeFemalePielNormal.ActualizarLabiosDetail();
			}, () => m_normalSegundariaLabiosMod.valor.valor, rangos.labiosSegundaryNormal.min, rangos.labiosSegundaryNormal.max);
			AlteradorGenericoDirectoSingleConInicial item5 = new AlteradorGenericoDirectoSingleConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.Coloreador_BrilloSecondaryLabios, this, delegate(float a)
			{
				m_brilloLabiosMod.valor.valor = a;
				m_ControlladorDeFemalePielBrillo.ActualizarLabios();
			}, () => m_brilloLabiosMod.valor.valor, rangos.labiosBrillo.min, rangos.labiosBrillo.max);
			resultado.Add(item3);
			resultado.Add(item4);
			resultado.Add(item5);
		}

		private void GetterColorLabios(out float a, out float b, out float c, out float d)
		{
			a = m_PielController.colorDeLabios.hue.@base;
			b = m_PielController.colorDeLabios.saturation.@base;
			c = m_PielController.colorDeLabios.value.@base;
			d = m_PielController.colorDeLabios.alpha.@base;
		}

		private void GetterColorCejas(out float a, out float b, out float c, out float d)
		{
			a = m_cejasController.colorDeCejas.hue.@base;
			b = m_cejasController.colorDeCejas.saturation.@base;
			c = m_cejasController.colorDeCejas.value.@base;
			d = m_cejasController.colorDeCejas.alpha.@base;
		}

		private void GetterColorEyeLash(out float a, out float b, out float c, out float d)
		{
			a = m_eyeLashesController.color.hue.@base;
			b = m_eyeLashesController.color.saturation.@base;
			c = m_eyeLashesController.color.value.@base;
			d = m_eyeLashesController.color.alpha.@base;
		}

		private void GetterColorDientes(out float a, out float b, out float c)
		{
			a = m_PielController.colorDeDientes.hue.@base;
			b = m_PielController.colorDeDientes.saturation.@base;
			c = m_PielController.colorDeDientes.value.@base;
		}
	}
}
