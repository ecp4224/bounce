using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using MiniJSON;

[ExecuteInEditMode]
public class EzSaverLoader : MonoBehaviour
{
	public enum SaveType { Json }

	private float nextUpdate;
	private bool _generated;
	public bool autosave = true;
	public bool debugMode = false;
	public float autosaveInterval = 1f;
	public bool generateFileName = true;
	public string fileName;
	public GameObject[] objectsToSave;
	public SaveType saveAs;
	public bool encrypt;
	public string secretKey = "ENCRYPT_PASSWORD";
	public Dictionary<int, MonoBehaviour[]> forceSave = new Dictionary<int, MonoBehaviour[]>();

	public event EventHandler OnSave;

	internal Dictionary<string, FieldInfo> fieldCache = new Dictionary<string, FieldInfo>();
	internal Dictionary<string, object> ownerCache = new Dictionary<string, object>();
	private MonoBehaviour[] allSavableScripts;

	public string DefaultFilePath
	{
		get { return Application.persistentDataPath + "/" + fileName; }
	}

	public bool HasDefaultSaveFile
	{
		get { return File.Exists(DefaultFilePath); }
	}

	// Use this for initialization
	void Start () {
		if (generateFileName)
		{
			using (MD5 md5 = MD5.Create())
			{
				byte[] hash = md5.ComputeHash(Encoding.Default.GetBytes(Application.identifier));
				Guid result = new Guid(hash);

				fileName = result + ".json";
			}
		}

		nextUpdate = Time.time + autosaveInterval;

		if (HasDefaultSaveFile)
		{
			Load();
		}
		else
		{
			UpdateCache();
		}
	}

	// Update is called once per frame
	void Update () {
		if (generateFileName && !_generated)
		{
			using (MD5 md5 = MD5.Create())
			{
				byte[] hash = md5.ComputeHash(Encoding.Default.GetBytes(Application.identifier));
				Guid result = new Guid(hash);

				fileName = result + ".json";
				_generated = true;
			}
		} 
		else if (!generateFileName && _generated)
		{
			_generated = false;
		}

		if (autosave)
		{
			if (Time.time >= nextUpdate)
			{
				Log("Auto-saving..");
				Save();
				nextUpdate = Time.time + autosaveInterval;
			}
		}
	}

	public void UpdateCache()
	{
		Log("Updating script cache..");
		ownerCache.Clear();
		fieldCache.Clear();

		for (int i = 0; i < objectsToSave.Length; i++)
		{
			MonoBehaviour[] forceSave = new MonoBehaviour[0];
			if (this.forceSave.ContainsKey(i))
			{
				forceSave = this.forceSave[i];
			}
			var gobj = objectsToSave[i];

			var scripts = gobj.GetComponents<MonoBehaviour>().Where(script =>
				script.GetType().GetCustomAttributes(typeof(SerializableAttribute), false).Length > 0 || forceSave.Contains(script))
				.ToArray();

			for (int s = 0; s < scripts.Length; s++)
			{
				BuildCache(scripts[s], "" + i);
			}
		}
	}

	public bool IsClassSerializable(Type t)
	{
		if (t.GetCustomAttributes(typeof(SerializableAttribute), false).Length > 0)
			return true;
		if (t.GetCustomAttributes(typeof(NonSerializedAttribute), false).Length > 0)
			return false;
		if (t == typeof(Vector2) || t == typeof(Vector2Int) || t == typeof(Vector3) || t == typeof(Vector3Int) ||
			t == typeof(Vector4))
			return true;
		if (t.BaseType == typeof(UnityEngine.Object))
			return true;
		return false;
	}

	private void BuildCache(object obj, string currentPath = "")
	{
		if (obj == null)
			return;
		var type = obj.GetType();
		string className = type.FullName;

		var fields = type.GetFields();

		foreach (var field in type.GetFields())
		{
			if (!field.IsPublic || field.IsLiteral)
				continue;

			string fieldName = field.Name;

			string path = currentPath + "." + className + "." + fieldName;
			if (field.FieldType.IsPrimitive)
			{
				//If primitive type, then simply save the path
				fieldCache.Add(path, field);
				ownerCache.Add(path, obj);
			} 
			else if (field.FieldType.IsArray)
			{
				var elementType = field.FieldType.GetElementType ();
				if (elementType.IsPrimitive) 
				{
					//If array type, then simply save the path
					fieldCache.Add (path, field);
					ownerCache.Add (path, obj);
				}
			}
			else if (field.FieldType.IsValueType)
			{
				if (!IsClassSerializable(field.FieldType))
					continue;

				var value = field.GetValue(obj);

				if (value == null)
				{
					//If it's null, still record the value
					fieldCache.Add(path, field);
					ownerCache.Add(path, obj);
				}
				else
				{
					BuildCache(value, path);
				}
			}
			else if (field.FieldType.IsClass)
			{
				if (!IsClassSerializable(field.FieldType) || field.FieldType == typeof(EzSaverLoader))
					continue;

				var val = field.GetValue(obj);

				if (val == null)
				{
					//If it's null, still record the value
					fieldCache.Add(path, field);
					ownerCache.Add(path, obj);
				}
				else
				{
					BuildCache(val, path);
				}

			}
		}
	}

	private Dictionary<string, object> Build()
	{
		//If the cache hasn't been built
		if (ownerCache.Count == 0)
			UpdateCache(); //Then build the cache


		var result = new Dictionary<string, object>();
		foreach (var path in fieldCache.Keys)
		{
			var field = fieldCache[path];
			var owner = ownerCache[path];

			result.Add(path, field.GetValue(owner));
		}

		return result;
	}

	private void Unpack(Dictionary<string, object> built)
	{
		//If the cache hasn't been built
		if (ownerCache.Count == 0)
			UpdateCache(); //Then build the cache

		foreach (var path in built.Keys)
		{
			//var index = int.Parse(path.Split('.')[0]);

			//var obj = objectsToSave[index];

			var value = built[path];
			var owner = ownerCache[path];
			var field = fieldCache[path];

			if (owner != null && field != null && value != null)
			{
				var valueField = value.GetType();

				if (field.FieldType != valueField.BaseType)
				{
					//If we got a list and the owner wants an array
					if (value is List<object> && field.FieldType.IsArray)
					{
						var elementType = field.FieldType.GetElementType();

						if (elementType.IsPrimitive) {
							//Force the array out
							List<object> list = (List<object>)value;
							object[] arr = list.ToArray ();

							//Now we have to create our new typed array
							Array destinationArray = Array.CreateInstance (elementType, arr.Length);

							//Now copy the contents
							Array.Copy (arr, destinationArray, arr.Length);

							//And finally set the field
							field.SetValue (owner, Convert.ChangeType (destinationArray, field.FieldType));
						}
					}
					else
					{
						//Attempt to cast
						field.SetValue(owner, Convert.ChangeType(value, field.FieldType));
					}

				}
				else
				{
					field.SetValue(owner, value);
				}
			}
		}
	}

	private string Encrypt(string json)
	{
		if (!encrypt)
			return json;

		return StringCipher.Encrypt(json, secretKey);
	}

	private string Decrypt(string json)
	{
		if (!encrypt)
			return json;

		return StringCipher.Decrypt(json, secretKey);
	}

	public bool HasSaveFile(string path)
	{
		return File.Exists(path);
	}

	public void Save()
	{
		Save(DefaultFilePath);
	}


	public void Save(string filePath)
	{
		switch (saveAs)
		{
		case SaveType.Json:
			if (OnSave != null)
				OnSave (this, new EventArgs());

			var toSave = Build();

			string json = Json.Serialize(toSave);
			//string json = UnityEngine.JsonUtility.ToJson(toSave);

			json = Encrypt(json);

			File.WriteAllText(filePath, json);

			Log("Saved " + json.Length + " bytes of data!");

			break;
		}
	}

	public void Load()
	{
		Load(DefaultFilePath);
	}

	public void Load(string filePath)
	{
		if (!HasSaveFile(filePath))
			return;

		switch (saveAs)
		{
		case SaveType.Json:
			string text = File.ReadAllText(filePath);

			text = Decrypt(text);

			Dictionary<string, object> dictionary = (Dictionary<string, object>) Json.Deserialize(text);
			//var dictionary = UnityEngine.JsonUtility.FromJson<Dictionary<string, object>>(text);

			Unpack(dictionary);

			Log("Loaded " + text.Length + " bytes of data!");
			break;
		}
	}

	public void Log(string message)
	{
		if (debugMode)
		{
			Debug.Log("[EzSaverLoader] " + message);
		}
	}
}
