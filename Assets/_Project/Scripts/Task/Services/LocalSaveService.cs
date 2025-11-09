using System;
using Cysharp.Threading.Tasks;
using Lenyk.DataLoader;
using Newtonsoft.Json;
using UnityEngine;

namespace Lenyk.CalculatorRealization.Services
{
    public class LocalSaveService : ISaveService
    {
        public UniTask SaveData<T>(T data, string key) where T : class, ILoadedData
        {
            var dataToSave = new SavedData<T>(data);

            var json = JsonConvert.SerializeObject(dataToSave);
            PlayerPrefs.SetString(key, json);
            return UniTask.CompletedTask;
        }

        public UniTask<DataSaveGetResult<T>> TryLoadData<T>(string key) where T : class, ILoadedData
        {
            try
            {
                var savedData = PlayerPrefs.GetString(key);

                if (string.IsNullOrEmpty(savedData))
                    return UniTask.FromResult(new DataSaveGetResult<T>(false, null));

                var data = JsonConvert.DeserializeObject<SavedData<T>>(savedData);

                if (data?.LoadedData != null) 
                    return UniTask.FromResult(new DataSaveGetResult<T>(true, data));
                
                Debug.LogWarning($"[SaveService] No valid data found for key: {key}");
                return UniTask.FromResult(new DataSaveGetResult<T>(false, null));

            }
            catch (JsonException e)
            {
                Debug.LogWarning($"[SaveService] JSON parse error: {e.Message}");
                return UniTask.FromResult(new DataSaveGetResult<T>(false, null));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveService] Unexpected error while loading: {e.Message}");
                return UniTask.FromResult(new DataSaveGetResult<T>(false, null));
            }
        }
    }
}