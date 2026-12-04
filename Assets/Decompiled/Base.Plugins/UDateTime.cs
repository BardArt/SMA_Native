using System;
using System.Globalization;
using UnityEngine;

[Serializable]
public class UDateTime : ISerializationCallbackReceiver
{
	[HideInInspector]
	public DateTime dateTime;

	[ReadOnlyUI]
	[SerializeField]
	private string _dateTime;

	public string serialTime
	{
		get
		{
			OnBeforeSerialize();
			return _dateTime;
		}
	}

	public static implicit operator DateTime(UDateTime udt)
	{
		udt.OnAfterDeserialize();
		return udt.dateTime;
	}

	public static implicit operator UDateTime(DateTime dt)
	{
		UDateTime uDateTime = new UDateTime();
		uDateTime.dateTime = dt;
		uDateTime.OnBeforeSerialize();
		return uDateTime;
	}

	public static implicit operator UDateTime(string serialized)
	{
		UDateTime uDateTime = new UDateTime();
		uDateTime._dateTime = serialized;
		uDateTime.OnAfterDeserialize();
		return uDateTime;
	}

	public void OnAfterDeserialize()
	{
		dateTime = Deserialize(_dateTime);
	}

	public void OnBeforeSerialize()
	{
		_dateTime = Serialize(dateTime);
	}

	public string Serialized()
	{
		OnBeforeSerialize();
		return _dateTime;
	}

	public static string Serialize(DateTime dateTime)
	{
		return dateTime.ToString("o", CultureInfo.InvariantCulture);
	}

	public static DateTime Deserialize(string date)
	{
		if (string.IsNullOrWhiteSpace(date))
		{
			return DateTime.MinValue;
		}
		if (DateTime.TryParseExact(date, "o", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return result;
		}
		if (DateTime.TryParse(date, out result))
		{
			return result;
		}
		return DateTime.MinValue;
	}

	public static bool IsCorrupted(UDateTime udt)
	{
		if (string.IsNullOrWhiteSpace(udt._dateTime))
		{
			return true;
		}
		if (DateTime.TryParseExact(udt._dateTime, "o", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return false;
		}
		if (DateTime.TryParse(udt._dateTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
		{
			return false;
		}
		return true;
	}
}
