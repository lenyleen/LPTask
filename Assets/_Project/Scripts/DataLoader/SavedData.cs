using System;

namespace Lenyk.DataLoader
{
    [Serializable]
    public class SavedData<T> where T : ILoadedData
    {
        public T LoadedData { get; set; }
        
        public SavedData(T loadedData)
        {
            LoadedData = loadedData;
        }
    }
}