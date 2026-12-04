using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public static class AnimatorParamsDicc
	{
		private const string alegria = "FACE_Alegria";

		private const string placer = "FACE_Placer";

		private const string dolor = "FACE_Dolor";

		private const string rabia = "FACE_Rabia";

		private const string miedo = "FACE_Fear";

		private const string sorpresa = "FACE_Sorpresa";

		private const string aburrimiento = "FACE_Aburrimiento";

		private const string bocaW = "FACE_Boca_Emo_w";

		private const string bocaDiscurso = "FACE_Boca_discurso_w";

		private const string faceX = "FACE_cara_x";

		private const string faceY = "FACE_cara_y";

		private const string bocaX = "FACE_Boca_x";

		private const string bocaY = "FACE_Boca_y";

		private static int? m_bocaEmoHash;

		private static int? m_bocaDiscursoHash;

		private static int? m_faceXHash;

		private static int? m_faceYHash;

		private static int? m_bocaXHash;

		private static int? m_bocaYHash;

		private static Dictionary<int, int> m_tipoToHash;

		public static int bocaEmoHash
		{
			get
			{
				if (!m_bocaEmoHash.HasValue)
				{
					m_bocaEmoHash = Animator.StringToHash("FACE_Boca_Emo_w");
				}
				return m_bocaEmoHash.Value;
			}
		}

		public static int bocaDiscursoHash
		{
			get
			{
				if (!m_bocaDiscursoHash.HasValue)
				{
					m_bocaDiscursoHash = Animator.StringToHash("FACE_Boca_discurso_w");
				}
				return m_bocaDiscursoHash.Value;
			}
		}

		public static int faceXHash
		{
			get
			{
				if (!m_faceXHash.HasValue)
				{
					m_faceXHash = Animator.StringToHash("FACE_cara_x");
				}
				return m_faceXHash.Value;
			}
		}

		public static int faceYHash
		{
			get
			{
				if (!m_faceYHash.HasValue)
				{
					m_faceYHash = Animator.StringToHash("FACE_cara_y");
				}
				return m_faceYHash.Value;
			}
		}

		public static int bocaXHash
		{
			get
			{
				if (!m_bocaXHash.HasValue)
				{
					m_bocaXHash = Animator.StringToHash("FACE_Boca_x");
				}
				return m_bocaXHash.Value;
			}
		}

		public static int bocaYHash
		{
			get
			{
				if (!m_bocaYHash.HasValue)
				{
					m_bocaYHash = Animator.StringToHash("FACE_Boca_y");
				}
				return m_bocaYHash.Value;
			}
		}

		public static Dictionary<int, int> tipoToHash
		{
			get
			{
				if (m_tipoToHash == null)
				{
					m_tipoToHash = new Dictionary<int, int>
					{
						{
							0,
							Animator.StringToHash("FACE_Alegria")
						},
						{
							1,
							Animator.StringToHash("FACE_Placer")
						},
						{
							2,
							Animator.StringToHash("FACE_Dolor")
						},
						{
							3,
							Animator.StringToHash("FACE_Rabia")
						},
						{
							4,
							Animator.StringToHash("FACE_Sorpresa")
						},
						{
							5,
							Animator.StringToHash("FACE_Aburrimiento")
						},
						{
							6,
							Animator.StringToHash("FACE_Fear")
						}
					};
				}
				return m_tipoToHash;
			}
		}

		public static int Hash(this ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo)
		{
			try
			{
				return tipoToHash[(int)tipo];
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exception ahead");
				throw ex;
			}
		}
	}
}
