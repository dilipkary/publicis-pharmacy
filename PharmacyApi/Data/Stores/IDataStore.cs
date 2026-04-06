namespace PharmacyApi.Data.Stores;

public interface IDataStore<T> where T : class
{
    Task<List<T>> ReadAllAsync();
    Task WriteAllAsync(List<T> items);
    Task<TResult> UpdateAsync<TResult>(Func<List<T>, TResult> updateAction);
}
