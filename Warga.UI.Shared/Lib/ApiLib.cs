using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Telerik.Blazor.Components;
using Warga.Lib.Models.DataClass;

namespace Warga.UI.Shared.Lib
{
    public class ApiLib
    {
        private readonly HttpClient _httpClient;
        public ApiLib(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        private static string? _szToken { get; set; } = default;
        public async Task SaveToken(string? szToken, UserData userLogin)
        {
            _szToken = szToken;
            _IsLogin = true;
            _user = userLogin;
            await Task.CompletedTask;
        }

        private static bool _IsLogin { get; set; } = default;

        public  bool IsLogin
        {
            get 
            {
                return _IsLogin;
            }
        }

        private static UserData? _user { get; set; } = default!;

        public UserData? UserLogin
        {
            get
            {
                return _user;
            }
        }

        public async Task Logout()
        {
            _szToken = null;
            _IsLogin = false;
            await Task.CompletedTask;
        }

        async Task pAssignToken()
        {
            if (!string.IsNullOrEmpty(_szToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _szToken);
            }
            await Task.CompletedTask;
        }

        public async Task<T?> MyPostApi<T>(string url, object data)
        {
            await pAssignToken();
            url = _httpClient.BaseAddress + url;
            var response = await _httpClient.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            var szJsonResult = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResultData>(szJsonResult);
            if (result!.IsSuccess == true)
            {
                var oResult = result!.oResultData!.ToString();
                return JsonConvert.DeserializeObject<T>(oResult!);
            }
            else
            {
                throw new Exception(result!.Message);
            }
        }

        public async Task<T?> MyGetApi<T>(string url)
        {
            await pAssignToken();
            url = _httpClient.BaseAddress + url;
            var response = await _httpClient.GetFromJsonAsync<ApiResultData>(url);
            if (response!.IsSuccess == true)
            {
                var oResult = response!.oResultData!.ToString();
                return JsonConvert.DeserializeObject<T>(oResult!);
            }
            else
            {
                throw new Exception(response!.Message);
            }
        }

        public async Task<bool> MyDeleteApi(string url)
        {
            await pAssignToken();
            url = _httpClient.BaseAddress + url;
            var response = await _httpClient.DeleteFromJsonAsync<ApiResultData>(url);
            return response!.IsSuccess == true;

        }

        public async Task<T?> MyUpdateApi<T>(string url, object data)
        {
            await pAssignToken();
            url = _httpClient.BaseAddress + url;
            var response = await _httpClient.PutAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            var szJsonResult = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResultData>(szJsonResult);
            if (result!.IsSuccess == true)
            {
                var oResult = result!.oResultData!.ToString();
                return JsonConvert.DeserializeObject<T>(oResult!);
            }
            else
            {
                throw new Exception(result!.Message);
            }
        }

        public async Task<string?> MyGetImageArray(string url)
        {
            await pAssignToken();
            url = _httpClient.BaseAddress + url;
            var response = await _httpClient.GetByteArrayAsync(url);
            var ImageString = Convert.ToBase64String(response);
            return $"data:image/png;base64,{ImageString}";
            //if (response!.IsSuccess == true)
            //{
            //    var oResult = response!.oResultData!.ToString();
            //    return JsonConvert.DeserializeObject<T>(oResult!);
            //}
            //else
            //{
            //    throw new Exception(response!.Message);
            //}
        }

        public string Url
        {
            get
            {
                return _httpClient!.BaseAddress!.AbsoluteUri;
            }
        }
    }
}
