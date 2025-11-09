using System;
using Cysharp.Threading.Tasks;

namespace Lenyk.DataLoader
{
    public interface ISaveService
    {
        public UniTask SaveData<T>(T data,string key) where T : class, ILoadedData;

        public UniTask<DataSaveGetResult<T>> TryLoadData<T>(string key) where T : class,ILoadedData;
    }
}