#if UNITY_EDITOR || UNITY_EDITOR_64 || UNITY_EDITOR_OSX
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

[CustomEditor(typeof(EzSaverLoader))]
[CanEditMultipleObjects]
public class EzSaverLoaderEditor : Editor
{
	private EzSaverLoader loader;

	private SerializedProperty debugProperty;
	private SerializedProperty generateFileName;
	private SerializedProperty fileName;
	private SerializedProperty saveAsProperty;
	private SerializedProperty gameObjectProperty;
	private SerializedProperty encryptProperty;
	private SerializedProperty encryptPasswordProperty;
	private SerializedProperty autosaveProperty;
	private SerializedProperty autosaveIntervalProperty;
	
	
	private GameObject[] objectsToSave;
	private string[] names = new string[0];

	private List<SerializedObject[]> allSavableScripts;
	private EzSaverLoader.SaveType _saveType;
	private bool _generated;
	private int objectToDisplay = 0;

	void OnEnable()
	{
		this.loader = target as EzSaverLoader;

		generateFileName = serializedObject.FindProperty("generateFileName");
		fileName = serializedObject.FindProperty("fileName");
		saveAsProperty = serializedObject.FindProperty("saveAs");
		gameObjectProperty = serializedObject.FindProperty("objectsToSave");
		encryptProperty = serializedObject.FindProperty("encrypt");
		encryptPasswordProperty = serializedObject.FindProperty("secretKey");
		autosaveProperty = serializedObject.FindProperty("autosave");
		autosaveIntervalProperty = serializedObject.FindProperty("autosaveInterval");
		debugProperty = serializedObject.FindProperty("debugMode");
		
		if (loader != null)
			loader.Load();
		
		UpdateCache();
	}

	private void UpdateCache()
	{
		loader.Log("Updating editor cache..");
		this.objectsToSave = loader.objectsToSave;
		_saveType = loader.saveAs;
		
		allSavableScripts = new List<SerializedObject[]>();
		if (objectsToSave != null)
		{
			foreach (var obj in objectsToSave)
			{
				if (obj == null)
					continue;
				
				var temp = obj.GetComponents<MonoBehaviour>().Where(script =>
						script.GetType().GetCustomAttributes(typeof(SerializableAttribute), false).Length > 0)
					.Select(script => new SerializedObject(script)).ToArray();
				
				allSavableScripts.Add(temp);
			}
			
			names = objectsToSave.Select(obj => obj == null ? "Not Set" : obj.name).ToArray();
		}
	}


	public override void OnInspectorGUI()
	{
		if (loader.generateFileName && !_generated)
		{
			using (MD5 md5 = MD5.Create())
			{
				byte[] hash = md5.ComputeHash(Encoding.Default.GetBytes(Application.identifier));
				Guid result = new Guid(hash);

				loader.fileName = result + ".json";
				_generated = true;
			}
		} 
		else if (!loader.generateFileName && _generated)
		{
			_generated = false;
		}
		
		
		serializedObject.Update();

		EditorGUI.BeginChangeCheck ();
		EditorGUILayout.PropertyField(generateFileName);
		
		GUI.enabled = !loader.generateFileName;
		EditorGUILayout.PropertyField(fileName);
		GUI.enabled = true;
		
		EditorGUILayout.PropertyField(gameObjectProperty, true);
		
		EditorGUILayout.PropertyField(saveAsProperty);
		EditorGUILayout.PropertyField(encryptProperty);

		GUI.enabled = loader.encrypt;
		EditorGUILayout.PropertyField(encryptPasswordProperty);
		GUI.enabled = true;

		EditorGUILayout.PropertyField(autosaveProperty);
		
		GUI.enabled = loader.autosave;
		EditorGUILayout.PropertyField(autosaveIntervalProperty);
		GUI.enabled = true;
		
		if (EditorGUI.EndChangeCheck())
		{
			UpdateCache();
		}

		if (allSavableScripts != null) {
			this.objectToDisplay = GUILayout.Toolbar (this.objectToDisplay, names);

			if (objectToDisplay < allSavableScripts.Count) {
				//MonoBehaviour[] forceSave = loader.forceSave[objectToDisplay];

				//EditorGUILayout.ObjectField("Include", forceSave, typeof(MonoBehaviour[]));
			
				var scripts = allSavableScripts [objectToDisplay];
				if (scripts != null) {
					foreach (SerializedObject s in scripts) {
						var obj = s.targetObject;

						int ovalue = EditorGUI.indentLevel;
					
						bool firstItem = true;
						var prop = s.GetIterator ();
						if (!prop.NextVisible (true))
							continue;
						do {
							if (firstItem)
								firstItem = false;
							else if (!firstItem && ovalue == EditorGUI.indentLevel)
								EditorGUI.indentLevel++;
						
							if (prop.isArray)
								EditorGUILayout.PropertyField (prop, true);
							else
								EditorGUILayout.PropertyField (prop);
						} while (prop.NextVisible (false));

						s.ApplyModifiedProperties ();

						DiscoverChildrenFor (obj);
					
						if (ovalue != EditorGUI.indentLevel)
							EditorGUI.indentLevel--;
					}

				}
			}
		}

		if (GUILayout.Button("Save"))
		{
			loader.Save();
		}

		if (GUILayout.Button("Load"))
		{
			loader.Load();
		}

		if (GUILayout.Button("Clear Cache"))
		{
			loader.UpdateCache();
			UpdateCache();
		}
		
		
		EditorGUILayout.PropertyField(debugProperty);
		
		serializedObject.ApplyModifiedProperties();
	}

	void DiscoverChildrenFor(UnityEngine.Object obj)
	{
		if (obj == null)
			return;
		
		var fields = obj.GetType().GetFields();

		foreach (var field in fields)
		{
			if (field.FieldType.IsClass)
			{
				if (!loader.IsClassSerializable(field.FieldType))
					continue;


				var c = field.GetValue(obj);

				if (!(c is UnityEngine.Object))
				{
					//loader.Log("Could not draw " + obj.name + "." + field.Name + " because it's not a UnityEngine.Object !");
					continue;
				}
				
				var child = c as UnityEngine.Object;
				if (!child)
				{
					loader.Log("Could not draw property of None object!");
					continue;
				}

				EditorGUI.indentLevel++;
				CreateEditorFor(child);
				DiscoverChildrenFor(child);
				EditorGUI.indentLevel--;
			}
		}
	}

	void CreateEditorFor(UnityEngine.Object obj)
	{
		var s = new SerializedObject(obj);
		
		
		var prop = s.GetIterator();
		if (!prop.NextVisible(true)) return;
		do
		{
			if (prop.isArray)
				EditorGUILayout.PropertyField(prop, true);
			else
				EditorGUILayout.PropertyField(prop);
		} while (prop.NextVisible(false));

		s.ApplyModifiedProperties();
	}
}
#endif
