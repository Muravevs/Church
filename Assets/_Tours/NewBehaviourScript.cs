using HybridCLR;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class NewBehaviourScript : MonoBehaviour
{
    private Assembly hotAssembly;
    private string path = "file:///C:/Unity_Project/TestBundle/Bundle/Tour-3-ChurchSurgut.bundle";

    private void Start()
    {
        StartCoroutine(LoadHotUpdateAssembly());    
    }

    private IEnumerator LoadHotUpdateAssembly()
    {
        //using var request = UnityWebRequestAssetBundle.GetAssetBundle(path);
        //yield return request.SendWebRequest();

        //if (request.result != UnityWebRequest.Result.Success)
        //{
        //    Debug.LogError($"Ошибка загрузки AssetBundle: {request.error}");
        //    yield break;
        //}

        //AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(request);
        var dllAsset = Addressables.LoadAssetAsync<TextAsset>("Tour-3-ChurchSurgut.dll");
        yield return dllAsset;

        if (dllAsset.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("Не удалось загрузить DLL через Addressables!");
            yield break;
        }

        byte[] dllBytes = dllAsset.Result.bytes;

        hotAssembly = Assembly.Load(dllBytes);

        RuntimeApi.LoadMetadataForAOTAssembly(dllBytes, HomologousImageMode.SuperSet);
        //bundle.Unload(false);
        Addressables.Release(dllAsset);
    }

    [ContextMenu("StartScene")]
    public void StartScene()
    {
        Addressables.LoadSceneAsync("Tour_5_Scene_1(Church)");
    }
}
