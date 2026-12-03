using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using Assets.Scripts.Interface;



#if UNITY_EDITOR
using UnityEditor;
#endif

namespace EditorUtilities
{

    [Serializable]
    public class ScriptAttachEntry
    {
#if UNITY_EDITOR
        [Tooltip("VR GameObject에 부착할 MonoBehaviour 스크립트 에셋(.cs)입니다.")]
        [SerializeField] private MonoScript scriptAsset;
#endif

        [Tooltip("이 항목을 적용할지 여부입니다.")]
        [SerializeField] private bool enabled = true;

        [Tooltip("대상 오브젝트에 이미 같은 컴포넌트가 있으면 건너뜁니다.")]
        [SerializeField] private bool preventDuplicate = true;

        [Tooltip("빌드 환경에서 타입을 복원하기 위해 자동 저장되는 AssemblyQualifiedName입니다.")]
        [SerializeField, HideInInspector] private string serializedComponentTypeName;

        public bool IsEnabled => enabled;
        public bool PreventDuplicate => preventDuplicate;

#if UNITY_EDITOR
        public void SyncTypeFromAsset(UnityEngine.Object owner)
        {
            if (scriptAsset == null)
            {
                serializedComponentTypeName = string.Empty;
                return;
            }

            Type scriptType = scriptAsset.GetClass();
            if (scriptType != null && typeof(MonoBehaviour).IsAssignableFrom(scriptType))
            {
                serializedComponentTypeName = scriptType.AssemblyQualifiedName;
            }
            else
            {
                Debug.LogWarning($"[{scriptAsset.name}]은(는) MonoBehaviour를 상속한 스크립트 에셋이 아닙니다.", owner);
                serializedComponentTypeName = string.Empty;
            }
        }
#endif

        public Type ResolveComponentType()
        {
#if UNITY_EDITOR
            if (scriptAsset != null)
            {
                Type editorType = scriptAsset.GetClass();
                if (editorType != null && typeof(MonoBehaviour).IsAssignableFrom(editorType))
                {
                    return editorType;
                }
            }
#endif
            if (!string.IsNullOrWhiteSpace(serializedComponentTypeName))
            {
                Type runtimeType = Type.GetType(serializedComponentTypeName);
                if (runtimeType != null && typeof(MonoBehaviour).IsAssignableFrom(runtimeType))
                {
                    return runtimeType;
                }
            }

            return null;
        }
    }

    public class ScriptAttacher : MonoBehaviour
    {
        [Tooltip("XR Origin에 순서대로 부착할 스크립트 컨테이너 리스트입니다.")]
        [SerializeField] private List<ScriptAttachEntry> scriptEntries = new List<ScriptAttachEntry>();

        [Tooltip("XR Origin을 우선 찾을 태그 이름입니다.")]
        [SerializeField, TagSelector] private string xrOriginTag = "XR Origin";
       

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (scriptEntries == null)
            {
                return;
            }

            for (int i = 0; i < scriptEntries.Count; i++)
            {
                scriptEntries[i]?.SyncTypeFromAsset(this);
            }
        }
#endif

        private void Start()
        {
            AttachScriptsToVrOrigin();
        }

        public List<Component> AttachScriptsToVrOrigin()
        {
            var addedComponents = new List<Component>();

            if (scriptEntries == null || scriptEntries.Count == 0)
            {
                Debug.LogWarning("부착할 스크립트 리스트가 비어 있습니다.");
                return addedComponents;
            }

            if (!IsVrDeviceConnected())
            {
                Debug.LogWarning("연결된 VR 기기를 찾지 못했습니다.");
                return addedComponents;
            }

            GameObject xrOrigin = FindXrOriginGameObject();
            if (xrOrigin == null)
            {
                Debug.LogWarning("씬에서 XR Origin GameObject를 찾지 못했습니다.");
                return addedComponents;
            }

            Debug.Log("추가 시작");

            for (int i = 0; i < scriptEntries.Count; i++)
            {
                ScriptAttachEntry entry = scriptEntries[i];
                if (entry == null || !entry.IsEnabled)
                {
                    continue;
                }

                Type componentType = entry.ResolveComponentType();
                if (componentType == null)
                {
                    Debug.LogWarning($"[{i}번 항목] 유효한 MonoBehaviour 타입을 찾지 못해 건너뜁니다.");
                    continue;
                }

                Component existing = xrOrigin.GetComponent(componentType);
                if (entry.PreventDuplicate && existing != null)
                {
                    Debug.Log($"{xrOrigin.name}에 이미 {componentType.Name} 컴포넌트가 있어 건너뜁니다.");
                    addedComponents.Add(existing);
                    continue;
                }

                Component added = xrOrigin.AddComponent(componentType);
                addedComponents.Add(added);
                Debug.Log($"{xrOrigin.name}에 {componentType.Name} 컴포넌트를 추가했습니다.");
            }

            foreach (Component comp in addedComponents)
            {
                if (comp is IVrInitializable initializable)
                {
                    initializable.InitializeAfterAttach();
                }
            }

            return addedComponents;
        }

        private bool IsVrDeviceConnected()
        {
            if (XRSettings.isDeviceActive)
            {
                return true;
            }

            var devices = new List<InputDevice>();
            InputDevices.GetDevices(devices);
            return devices.Count > 0;
        }

        private GameObject FindXrOriginGameObject()
        {
            if (!string.IsNullOrWhiteSpace(xrOriginTag) && HasTag(xrOriginTag))
            {
                GameObject tagged = GameObject.FindGameObjectWithTag(xrOriginTag);
                if (tagged != null)
                {
                    return tagged;
                }
            }

            foreach (GameObject go in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go.name.Contains("XR Origin") || go.name.Contains("VR Rig"))
                {
                    return go;
                }
            }

            return null;
        }

        private static bool HasTag(string tagName)
        {
            try
            {
                GameObject.FindGameObjectWithTag(tagName);
                return true;
            }
            catch (UnityException)
            {
                return false;
            }
        }
    }
}