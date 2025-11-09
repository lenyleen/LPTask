using System.Threading;
using Cysharp.Threading.Tasks;

namespace Lenyk.DataLoader
{
    public interface ILoadedDataProvider<T> where T : ILoadedData
    {
        public UniTask<T> LoadData(CancellationToken cancellationToken = default);

        public UniTask SaveData(T dataToSave, CancellationToken cancellationToken = default);
    }
}