using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace ServerManagement.StateStore
{
    public class SessionStorage
    {
        private readonly ProtectedSessionStorage _protectedSessionStorage;
        private readonly ProtectedLocalStorage _protectedLocalStorage;

        public SessionStorage(ProtectedSessionStorage protectedSessionStorage,ProtectedLocalStorage protectedLocalStorage)
        {
            _protectedSessionStorage = protectedSessionStorage;
            _protectedLocalStorage = protectedLocalStorage;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var result = await this._protectedSessionStorage.GetAsync<T>(key);
            return result.Success ? result.Value : default(T);
        }

        public async Task SetAsync<T>(string key, T value)
        {
            if(value !=null) 
                await this._protectedSessionStorage.SetAsync(key, value);
        }
    }
}
