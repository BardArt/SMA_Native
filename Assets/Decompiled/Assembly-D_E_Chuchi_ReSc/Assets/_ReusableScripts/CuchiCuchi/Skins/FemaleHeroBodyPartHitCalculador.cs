using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins.Scriptables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public sealed class FemaleHeroBodyPartHitCalculador : Singleton<FemaleHeroBodyPartHitCalculador>
	{
		public abstract class PartsBase
		{
			public class Comparer : IEqualityComparer<Vector3>
			{
				public static readonly Comparer @default = new Comparer();

				public bool Equals(Vector3 a, Vector3 b)
				{
					return a == b;
				}

				public int GetHashCode(Vector3 a)
				{
					return a.GetHashCode();
				}
			}

			[SerializeField]
			protected GameObject m_PartsPrefab;

			public GameObject prefab => m_PartsPrefab;

			public virtual void OnInit()
			{
				if (m_PartsPrefab == null)
				{
					throw new ArgumentNullException("m_BodyPartsPrefab", "m_BodyPartsPrefab null reference.");
				}
			}

			protected virtual void AddToBodyPart(PartBase part, string name)
			{
				InitParte(part, name);
			}

			protected abstract void InitParte(PartBase part, string name);
		}

		public abstract class PartsGenericBase<Tpar, Tpart, Tenum> : PartsBase where Tpar : ParBase<Tpart> where Tpart : PartGenericBase<Tenum>
		{
			public Dictionary<int, Tpart> enumPartsDic = new Dictionary<int, Tpart>();

			public Dictionary<string, Tpart> partsDic = new Dictionary<string, Tpart>();

			public Dictionary<Vector3, PartesDeVertice<Tenum>> verticesDic = new Dictionary<Vector3, PartesDeVertice<Tenum>>(Comparer.@default);

			protected abstract int Convertir(Tenum enu);

			protected virtual void AddToBodyPart(Tpar par, BoneNameIndexPar namePar)
			{
				AddToBodyPart(par.l, namePar.l);
				AddToBodyPart(par.r, namePar.r);
			}

			protected override void AddToBodyPart(PartBase part, string name)
			{
				base.AddToBodyPart(part, name);
				try
				{
					Tpart val = (Tpart)part;
					AddToVertices(val);
					try
					{
						enumPartsDic.Add(Convertir(val.partEnum), val);
					}
					catch (Exception ex)
					{
						Debug.LogWarning("Exception agregando parte a deccionario, parte repetida : " + val.partEnum);
						throw ex;
					}
					try
					{
						partsDic.Add(name, val);
					}
					catch (Exception ex2)
					{
						Debug.LogWarning("Exception agregando parte a deccionario, parte repetida : " + name);
						throw ex2;
					}
				}
				catch (Exception ex3)
				{
					Debug.LogWarning("Exception en AddToBodyPart: " + ex3.Message);
					throw ex3;
				}
			}

			protected virtual void AddToBodyPart(PartBase part, MapaDeHitParts.SingleWithMainBone name)
			{
				AddToBodyPart(part, name.name);
			}

			protected virtual void AddToBodyPart(ParHitPart par, MapaDeHitParts.ParWithMainBone namePar)
			{
				AddToBodyPart(par.l, namePar.l);
				AddToBodyPart(par.r, namePar.r);
			}

			protected void AddToVertices(PartGenericBase<Tenum> part)
			{
				Vector3[] vertices = part.vertices;
				foreach (Vector3 vector in vertices)
				{
					if (!verticesDic.TryGetValue(vector, out var value))
					{
						value = new PartesDeVertice<Tenum>(vector);
						verticesDic.Add(vector, value);
					}
					value.AddParte(part);
				}
			}
		}

		[Serializable]
		public class BodyParts : PartsGenericBase<ParBodyPart, BodyPart, BodyPartEnum>
		{
			[Serializable]
			public class Partes
			{
				public BodyPart cabeza = new BodyPart(BodyPartEnum.cabeza);

				public BodyPart cuello = new BodyPart(BodyPartEnum.cuello);

				public BodyPart mandibula = new BodyPart(BodyPartEnum.mandibula);

				public BodyPart boca = new BodyPart(BodyPartEnum.boca);

				public BodyPart bocaInterno = new BodyPart(BodyPartEnum.bocaInterno);

				public BodyPart nariz = new BodyPart(BodyPartEnum.nariz);

				public ParBodyPart mejillas = new ParBodyPart(BodyPartEnum.mejilla_L, BodyPartEnum.mejilla_R);

				public ParBodyPart ojos = new ParBodyPart(BodyPartEnum.ojo_L, BodyPartEnum.ojo_R);

				public ParBodyPart ojosInterno = new ParBodyPart(BodyPartEnum.ojoInterno_L, BodyPartEnum.ojoInterno_R);

				public ParBodyPart cejas = new ParBodyPart(BodyPartEnum.ceja_L, BodyPartEnum.ceja_R);

				public ParBodyPart cienes = new ParBodyPart(BodyPartEnum.ciene_L, BodyPartEnum.ciene_R);

				public BodyPart frente = new BodyPart(BodyPartEnum.frente);

				public BodyPart pecho = new BodyPart(BodyPartEnum.pecho);

				public BodyPart espalda = new BodyPart(BodyPartEnum.espalda);

				public ParBodyPart hombros = new ParBodyPart(BodyPartEnum.hombro_L, BodyPartEnum.hombro_R);

				public ParBodyPart axilas = new ParBodyPart(BodyPartEnum.axila_L, BodyPartEnum.axila_R);

				public ParBodyPart brazos = new ParBodyPart(BodyPartEnum.brazo_L, BodyPartEnum.brazo_R);

				public ParBodyPart anteBrazos = new ParBodyPart(BodyPartEnum.anteBrazo_L, BodyPartEnum.anteBrazo_R);

				public ParBodyPart manos = new ParBodyPart(BodyPartEnum.mano_L, BodyPartEnum.mano_R);

				public ParBodyPart senos = new ParBodyPart(BodyPartEnum.seno_L, BodyPartEnum.seno_R);

				public ParBodyPart pezones = new ParBodyPart(BodyPartEnum.pezon_L, BodyPartEnum.pezon_R);

				public BodyPart abdomen = new BodyPart(BodyPartEnum.abdomen);

				public BodyPart cintura = new BodyPart(BodyPartEnum.cintura);

				public ParBodyPart caderas = new ParBodyPart(BodyPartEnum.cadera_L, BodyPartEnum.cadera_R);

				public BodyPart coxis = new BodyPart(BodyPartEnum.coxis);

				public BodyPart vientre = new BodyPart(BodyPartEnum.vientre);

				public ParBodyPart nalgas = new ParBodyPart(BodyPartEnum.nalga_L, BodyPartEnum.nalga_R);

				public BodyPart vagina = new BodyPart(BodyPartEnum.vagina);

				public BodyPart perineo = new BodyPart(BodyPartEnum.perineo);

				public BodyPart anoHole = new BodyPart(BodyPartEnum.anoHole);

				public BodyPart vagHole = new BodyPart(BodyPartEnum.vagHole);

				public BodyPart hombligo = new BodyPart(BodyPartEnum.hombligo);

				public ParBodyPart piernas = new ParBodyPart(BodyPartEnum.pierna_L, BodyPartEnum.pierna_R);

				public ParBodyPart rodillas = new ParBodyPart(BodyPartEnum.rodilla_L, BodyPartEnum.rodilla_R);

				public ParBodyPart canillas = new ParBodyPart(BodyPartEnum.canilla_L, BodyPartEnum.canilla_R);

				public ParBodyPart pies = new ParBodyPart(BodyPartEnum.pie_L, BodyPartEnum.pie_R);
			}

			[SerializeField]
			private MapaDeBodyParts m_mapa;

			[NonSerialized]
			[ReadOnlyUI]
			public Partes partes = new Partes();

			protected Dictionary<string, MeshFilter> m_rendersDic;

			public override void OnInit()
			{
				base.OnInit();
				List<MeshFilter> list = new List<MeshFilter>(70);
				m_PartsPrefab.GetComponentsInChildren(includeInactive: true, list);
				m_rendersDic = new Dictionary<string, MeshFilter>(list.Count);
				list.ForEach(delegate(MeshFilter r)
				{
					m_rendersDic.Add(r.name, r);
				});
				if (m_mapa == null)
				{
					throw new ArgumentNullException("m_mapa", "m_mapa null reference.");
				}
				AddToBodyPart(partes.cabeza, m_mapa.cabeza.cabeza);
				AddToBodyPart(partes.cuello, m_mapa.cabeza.cuello);
				AddToBodyPart(partes.mandibula, m_mapa.cabeza.mandibula);
				AddToBodyPart(partes.boca, m_mapa.cabeza.boca);
				AddToBodyPart(partes.bocaInterno, m_mapa.cabeza.bocaInterno);
				AddToBodyPart(partes.nariz, m_mapa.cabeza.nariz);
				AddToBodyPart(partes.mejillas, m_mapa.cabeza.mejillas);
				AddToBodyPart(partes.ojos, m_mapa.cabeza.ojos);
				AddToBodyPart(partes.ojosInterno, m_mapa.cabeza.ojosInterno);
				AddToBodyPart(partes.cejas, m_mapa.cabeza.cejas);
				AddToBodyPart(partes.cienes, m_mapa.cabeza.cienes);
				AddToBodyPart(partes.frente, m_mapa.cabeza.frente);
				AddToBodyPart(partes.pecho, m_mapa.cuerpo.pecho);
				AddToBodyPart(partes.espalda, m_mapa.cuerpo.espalda);
				AddToBodyPart(partes.hombros, m_mapa.cuerpo.hombros);
				AddToBodyPart(partes.axilas, m_mapa.cuerpo.axilas);
				AddToBodyPart(partes.brazos, m_mapa.cuerpo.brazos);
				AddToBodyPart(partes.anteBrazos, m_mapa.cuerpo.anteBrazos);
				AddToBodyPart(partes.manos, m_mapa.cuerpo.manos);
				AddToBodyPart(partes.senos, m_mapa.cuerpo.senos);
				AddToBodyPart(partes.pezones, m_mapa.cuerpo.pezones);
				AddToBodyPart(partes.abdomen, m_mapa.cuerpo.abdomen);
				AddToBodyPart(partes.cintura, m_mapa.cuerpo.cintura);
				AddToBodyPart(partes.caderas, m_mapa.cuerpo.caderas);
				AddToBodyPart(partes.coxis, m_mapa.cuerpo.coxis);
				AddToBodyPart(partes.vientre, m_mapa.cuerpo.vientre);
				AddToBodyPart(partes.nalgas, m_mapa.cuerpo.nalgas);
				AddToBodyPart(partes.vagina, m_mapa.cuerpo.vagina);
				AddToBodyPart(partes.perineo, m_mapa.cuerpo.perineo);
				AddToBodyPart(partes.anoHole, m_mapa.cuerpo.anoHole);
				AddToBodyPart(partes.vagHole, m_mapa.cuerpo.vagHole);
				AddToBodyPart(partes.hombligo, m_mapa.cuerpo.hombligo);
				AddToBodyPart(partes.piernas, m_mapa.cuerpo.piernas);
				AddToBodyPart(partes.rodillas, m_mapa.cuerpo.rodillas);
				AddToBodyPart(partes.canillas, m_mapa.cuerpo.canillas);
				AddToBodyPart(partes.pies, m_mapa.cuerpo.pies);
			}

			protected override int Convertir(BodyPartEnum enu)
			{
				return (int)enu;
			}

			protected override void InitParte(PartBase part, string name)
			{
				MeshFilter meshFilter = m_rendersDic[name];
				Mesh sharedMesh = meshFilter.sharedMesh;
				part.Init(meshFilter, sharedMesh.triangles, sharedMesh.vertices);
			}
		}

		[Serializable]
		public class HitSkins : PartsGenericBase<ParHitPart, HitPart, HitPartEnum>
		{
			[Serializable]
			public class Partes
			{
				[NonSerialized]
				[Obsolete("", true)]
				public HitPart torzoCabezaPiernas;

				public HitPart torzo = new HitPart(HitPartEnum.torzo);

				public HitPart cabeza = new HitPart(HitPartEnum.cabeza);

				public ParHitPart brazos = new ParHitPart(HitPartEnum.brazo_L, HitPartEnum.brazo_R);

				public ParHitPart anteBrazos = new ParHitPart(HitPartEnum.anteBrazo_L, HitPartEnum.anteBrazo_R);

				public ParHitPart senos000 = new ParHitPart(HitPartEnum.seno000_L, HitPartEnum.seno000_R);

				public ParHitPart senos001 = new ParHitPart(HitPartEnum.seno001_L, HitPartEnum.seno001_R);

				public ParHitPart nalgas = new ParHitPart(HitPartEnum.nalga_L, HitPartEnum.nalga_R);

				public ParHitPart piernas = new ParHitPart(HitPartEnum.pierna_L, HitPartEnum.pierna_R);

				public ParHitPart canillas = new ParHitPart(HitPartEnum.canilla_L, HitPartEnum.canilla_R);
			}

			[SerializeField]
			private MapaDeHitParts m_mapa;

			[NonSerialized]
			[ReadOnlyUI]
			public Partes partes = new Partes();

			protected Dictionary<string, SkinnedMeshRenderer> m_rendersDic;

			public MapaDeHitParts mapa => m_mapa;

			public void OnInit(BodyParts bodyParts)
			{
				OnInit();
			}

			protected override int Convertir(HitPartEnum enu)
			{
				return (int)enu;
			}

			public override void OnInit()
			{
				base.OnInit();
				List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>(70);
				m_PartsPrefab.GetComponentsInChildren(includeInactive: true, list);
				m_rendersDic = new Dictionary<string, SkinnedMeshRenderer>(list.Count);
				list.ForEach(delegate(SkinnedMeshRenderer r)
				{
					m_rendersDic.Add(r.name, r);
				});
				if (m_mapa == null)
				{
					throw new ArgumentNullException("m_mapa", "m_mapa null reference.");
				}
				AddToBodyPart(partes.torzo, m_mapa.partes.torzo);
				AddToBodyPart(partes.cabeza, m_mapa.partes.cabeza);
				AddToBodyPart(partes.brazos, m_mapa.partes.brazos);
				AddToBodyPart(partes.anteBrazos, m_mapa.partes.anteBrazos);
				AddToBodyPart(partes.senos000, m_mapa.partes.senos000);
				AddToBodyPart(partes.senos001, m_mapa.partes.senos001);
				AddToBodyPart(partes.nalgas, m_mapa.partes.nalgas);
				AddToBodyPart(partes.piernas, m_mapa.partes.piernas);
				AddToBodyPart(partes.canillas, m_mapa.partes.canillas);
			}

			protected override void InitParte(PartBase part, string name)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = m_rendersDic[name];
				Mesh sharedMesh = skinnedMeshRenderer.sharedMesh;
				part.Init(skinnedMeshRenderer, sharedMesh.triangles, sharedMesh.vertices);
			}
		}

		public class PartesDeVertice<Tenum>
		{
			private HashSet<PartGenericBase<Tenum>> partesSet = new HashSet<PartGenericBase<Tenum>>();

			private List<PartGenericBase<Tenum>> partesLista = new List<PartGenericBase<Tenum>>();

			public Vector3 vertice { get; private set; }

			public PartesDeVertice(Vector3 vertice)
			{
				this.vertice = vertice;
			}

			public bool AddParte(PartGenericBase<Tenum> parte)
			{
				if (partesSet.Add(parte))
				{
					partesLista.Add(parte);
					return true;
				}
				return false;
			}

			public bool Contains(PartGenericBase<Tenum> parte)
			{
				return partesSet.Contains(parte);
			}

			public PartGenericBase<Tenum> ObtenerRepetido(PartesDeVertice<Tenum> a, PartesDeVertice<Tenum> b)
			{
				for (int i = 0; i < partesLista.Count; i++)
				{
					PartGenericBase<Tenum> partGenericBase = partesLista[i];
					if (a.Contains(partGenericBase) && b.Contains(partGenericBase))
					{
						return partGenericBase;
					}
				}
				return null;
			}
		}

		public class ParBase<T> where T : PartBase
		{
			public T r;

			public T l;
		}

		[Serializable]
		public class ParBodyPart : ParBase<BodyPart>
		{
			public ParBodyPart(BodyPartEnum l, BodyPartEnum r)
			{
				base.l = new BodyPart(l);
				base.r = new BodyPart(r);
			}
		}

		[Serializable]
		public class ParHitPart : ParBase<HitPart>
		{
			public ParHitPart(HitPartEnum l, HitPartEnum r)
			{
				base.l = new HitPart(l);
				base.r = new HitPart(r);
			}
		}

		public abstract class PartBase
		{
			private int[] m_triangles;

			private Vector3[] m_vertices;

			[SerializeField]
			[ReadOnlyUI]
			private UnityEngine.Object m_meshReferenceHolder;

			public Vector3[] vertices => m_vertices;

			public int[] triangles => m_triangles;

			public void Init(UnityEngine.Object MeshReferenceHolder, int[] Triangles, Vector3[] Vertices)
			{
				m_meshReferenceHolder = MeshReferenceHolder;
				m_triangles = Triangles;
				m_vertices = Vertices;
			}
		}

		public abstract class PartGenericBase<Tenum> : PartBase
		{
			[SerializeField]
			[ReadOnlyUI]
			private Tenum m_partEnum;

			public Tenum partEnum => m_partEnum;

			public PartGenericBase(Tenum partEnum)
			{
				m_partEnum = partEnum;
			}
		}

		[Serializable]
		public class BodyPart : PartGenericBase<BodyPartEnum>
		{
			public HitPart owner { get; private set; }

			public BodyPart(BodyPartEnum bpartEnum)
				: base(bpartEnum)
			{
			}

			public void SetOwner(HitPart ow)
			{
				owner = ow;
			}
		}

		[Serializable]
		public class HitPart : PartGenericBase<HitPartEnum>
		{
			public HashSet<BodyPart> partesSet { get; private set; }

			public List<BodyPart> partes { get; private set; }

			public HitPart(HitPartEnum bpartEnum)
				: base(bpartEnum)
			{
				partesSet = new HashSet<BodyPart>();
				partes = new List<BodyPart>();
			}

			public void AddBodyParts(BodyPart part)
			{
				if (partesSet.Add(part))
				{
					partes.Add(part);
					part.SetOwner(this);
				}
			}

			public void AddBodyParts(params BodyPart[] partes)
			{
				foreach (BodyPart part in partes)
				{
					AddBodyParts(part);
				}
			}
		}

		[SerializeField]
		private BodyParts m_BodyParts;

		[SerializeField]
		private HitSkins m_HitSkins;

		public bool debug;

		public HitSkins hitSkins => m_HitSkins;

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				text = "Check si Partes y Skins son compatibles",
				playTimeVisible = false
			};
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
			Dictionary<Vector3, List<SkinnedMeshRenderer>> dictionary = new Dictionary<Vector3, List<SkinnedMeshRenderer>>(PartsBase.Comparer.@default);
			HashSet<Vector3> hashSet = new HashSet<Vector3>(PartsBase.Comparer.@default);
			MeshFilter[] componentsInChildren = m_BodyParts.prefab.GetComponentsInChildren<MeshFilter>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Vector3[] vertices = componentsInChildren[i].sharedMesh.vertices;
				foreach (Vector3 item in vertices)
				{
					hashSet.Add(item);
				}
			}
			SkinnedMeshRenderer[] componentsInChildren2 = m_HitSkins.prefab.GetComponentsInChildren<SkinnedMeshRenderer>();
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren2)
			{
				Vector3[] vertices = skinnedMeshRenderer.sharedMesh.vertices;
				foreach (Vector3 key in vertices)
				{
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = new List<SkinnedMeshRenderer>();
						dictionary.Add(key, value);
					}
					value.Add(skinnedMeshRenderer);
				}
			}
			HashSet<SkinnedMeshRenderer> hashSet2 = new HashSet<SkinnedMeshRenderer>();
			foreach (KeyValuePair<Vector3, List<SkinnedMeshRenderer>> item2 in dictionary)
			{
				if (hashSet.Contains(item2.Key))
				{
					continue;
				}
				Debug.LogError("vertex No existe en body partes " + item2.Key.ToString(), this);
				Vector3 vector = Vector3.zero;
				float num = float.MaxValue;
				foreach (Vector3 item3 in hashSet)
				{
					float num2 = Vector3.Distance(item3, item2.Key);
					if (num2 < num)
					{
						num = num2;
						vector = item3;
					}
				}
				Debug.LogError("vertex mas cercano " + vector.ToString() + ". a distancia: " + num, this);
				for (int k = 0; k < item2.Value.Count; k++)
				{
					hashSet2.Add(item2.Value[k]);
				}
			}
			foreach (SkinnedMeshRenderer item4 in hashSet2)
			{
				Debug.LogError("Hit skin: " + item4.name + ". no es compatible con body partes", this);
			}
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				m_BodyParts.OnInit();
				m_HitSkins.OnInit(m_BodyParts);
			}
		}

		public HitPartEnum ObtenerParteEnumDeHitPart(string Name)
		{
			try
			{
				return m_HitSkins.partsDic[Name].partEnum;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("ObtenerParteEnumDeHitPart: no se encontro " + typeof(HitPartEnum).Name + " de " + Name);
				throw ex;
			}
		}

		private BodyPartEnum ObtenerBodyPartDeTriangulo(HitPartEnum hitPart, int triangleIndex, Collider own, out bool encontrado)
		{
			return ObtenerBodyPartDeTriangulo(m_HitSkins.enumPartsDic[(int)hitPart], triangleIndex, own, out encontrado);
		}

		private BodyPartEnum ObtenerBodyPartDeTriangulo(HitPart hitPart, int triangleIndex, Collider own, out bool encontrado)
		{
			BodyPartEnum result = DefaultResult(hitPart.partEnum);
			if (!hitPart.triangles.ContieneIndex(triangleIndex))
			{
				Debug.LogError("Indice Fuera de Range: " + triangleIndex + ", en collider: " + own.name);
				encontrado = false;
				return result;
			}
			int num = triangleIndex * 3;
			int num2;
			int num3;
			int num4;
			try
			{
				num2 = hitPart.triangles[num];
				num3 = hitPart.triangles[num + 1];
				num4 = hitPart.triangles[num + 2];
			}
			catch (Exception ex)
			{
				Debug.LogError("Indice Fuera de Range: " + triangleIndex + ", en collider: " + own.name);
				throw ex;
			}
			Vector3 key = hitPart.vertices[num2];
			Vector3 key2 = hitPart.vertices[num3];
			Vector3 key3 = hitPart.vertices[num4];
			if (!m_BodyParts.verticesDic.TryGetValue(key, out var value))
			{
				encontrado = false;
				return result;
			}
			if (!m_BodyParts.verticesDic.TryGetValue(key2, out var value2))
			{
				encontrado = false;
				return result;
			}
			if (!m_BodyParts.verticesDic.TryGetValue(key3, out var value3))
			{
				encontrado = false;
				return result;
			}
			PartGenericBase<BodyPartEnum> partGenericBase = value.ObtenerRepetido(value2, value3);
			if (partGenericBase == null)
			{
				encontrado = false;
				return result;
			}
			encontrado = true;
			result = partGenericBase.partEnum;
			if (debug)
			{
				MonoBehaviour.print("***parte: " + partGenericBase.partEnum);
			}
			return result;
		}

		public bool CalcularParteImpactada(HitPartEnum hitPart, RaycastHit hit, out BodyPartEnum result)
		{
			result = DefaultResult(hitPart);
			if (hit.collider == null)
			{
				return false;
			}
			try
			{
				bool encontrado;
				BodyPartEnum bodyPartEnum = ObtenerBodyPartDeTriangulo(hitPart, hit.triangleIndex, hit.collider, out encontrado);
				if (!encontrado)
				{
					return false;
				}
				result = bodyPartEnum;
				return true;
			}
			catch (Exception ex)
			{
				Debug.LogWarning(ex.Message);
				throw ex;
			}
		}

		public bool CalcularPartesImpactadas(HitPartEnum hitPart, Collider collider, RaycastHit colliderHit, IList<BodyPartEnum> result)
		{
			MeshCollider meshCollider = collider as MeshCollider;
			if (meshCollider == null)
			{
				Debug.LogWarning("solo se puede CalcularPartesImpactadas de  MeshColliders.");
				return false;
			}
			if (meshCollider.convex)
			{
				throw new InvalidOperationException("no se puede calcular la parte impactada de un MeshCollider convexo");
			}
			if (colliderHit.collider != collider)
			{
				throw new InvalidOperationException("no se puede calcular la parte impactada sin un hit de collider: " + collider.name);
			}
			try
			{
				if (colliderHit.collider == null)
				{
					Debug.LogWarning("RaycastHit defectuosa, se devolvera false, collider: " + collider.name + ", hit part enum: " + hitPart);
					return false;
				}
				bool encontrado;
				BodyPartEnum item = ObtenerBodyPartDeTriangulo(hitPart, colliderHit.triangleIndex, colliderHit.collider, out encontrado);
				result.Add(item);
				return true;
			}
			catch (Exception ex)
			{
				Debug.LogWarning(ex.Message);
				throw ex;
			}
			finally
			{
				if (result.Count == 0)
				{
					BodyPartEnum item2 = DefaultResult(hitPart);
					result.Add(item2);
				}
			}
		}

		public BodyPartEnum DefaultResult(HitPartEnum hitPart)
		{
			return hitPart switch
			{
				HitPartEnum.torzo => BodyPartEnum.pecho, 
				HitPartEnum.cabeza => BodyPartEnum.cabeza, 
				HitPartEnum.pierna_L => BodyPartEnum.pierna_L, 
				HitPartEnum.pierna_R => BodyPartEnum.pierna_R, 
				HitPartEnum.brazo_L => BodyPartEnum.brazo_L, 
				HitPartEnum.brazo_R => BodyPartEnum.brazo_R, 
				HitPartEnum.anteBrazo_L => BodyPartEnum.anteBrazo_R, 
				HitPartEnum.anteBrazo_R => BodyPartEnum.anteBrazo_R, 
				HitPartEnum.seno000_L => BodyPartEnum.seno_L, 
				HitPartEnum.seno000_R => BodyPartEnum.seno_R, 
				HitPartEnum.seno001_L => BodyPartEnum.pezon_L, 
				HitPartEnum.seno001_R => BodyPartEnum.pezon_R, 
				HitPartEnum.nalga_L => BodyPartEnum.nalga_L, 
				HitPartEnum.nalga_R => BodyPartEnum.nalga_R, 
				HitPartEnum.canilla_L => BodyPartEnum.canilla_L, 
				HitPartEnum.canilla_R => BodyPartEnum.canilla_R, 
				HitPartEnum.mano_L => BodyPartEnum.mano_L, 
				HitPartEnum.mano_R => BodyPartEnum.mano_R, 
				HitPartEnum.pie_L => BodyPartEnum.pie_L, 
				HitPartEnum.pie_R => BodyPartEnum.pie_R, 
				HitPartEnum.lengua => BodyPartEnum.lengua, 
				_ => throw new ArgumentOutOfRangeException(hitPart.ToString()), 
			};
		}
	}
}
