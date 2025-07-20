using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sahmie.Core.ApplicationServices.Users.DomainServices.SSO
{
    public class SSO
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public SSO(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _configuration = configuration;
        }

        public async Task<string> GetTokenAsync()
        {
            //var serviceUrl = "https://auth.haj.ir/connect/token"; //_configuration.GetSection("SingleWindowToken").Value; // _configuration["SingleWindowToken"];

            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://auth.haj.ir/connect/token");
            request.Headers.Add("Cookie", "SERVER_USED=S99; cookiesession1=678B77A514ED5F84B5380F745E7C47D5");
            var collection = new List<KeyValuePair<string, string>>();
            collection.Add(new("client_id", "CreateUsersso"));
            collection.Add(new("client_secret", "1qaz@WSX"));
            collection.Add(new("username", "admin"));
            collection.Add(new("password", "a_A123456"));
            collection.Add(new("grant_type", "password"));
            var content = new FormUrlEncodedContent(collection);
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            Console.WriteLine(await response.Content.ReadAsStringAsync());

            if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                string error = "error عدم دسترسی سداد " + response.StatusCode + await response.Content.ReadAsStringAsync();
                return error;
            }

            string json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<AccessToken>(json);
            return result?.Token;
        }

        public async Task<Result> GetUserAsync(string text)
        {
            var res = new Result();

            try
            {
                string token = await GetTokenAsync();
                string baseUrl = "https://auth.haj.ir/apiauth/api/Users"; //_configuration["SingleWindowGetUser"];
                string url = $"{baseUrl}?searchText={text}";

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await _httpClient.SendAsync(request);
                string content = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    res.isError = "false";
                    res.errorMessage = content;
                    return res;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    res.isError = "true";

                    var match = Regex.Match(content, @"InvalidOperationException:\s*(.*)");
                    res.errorMessage = match.Success ? match.Groups[1].Value : "خطا در دریافت اطلاعات";

                    return res;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
                {
                    res.isError = "true";

                    try
                    {
                        JObject jsonObject = JObject.Parse(content);
                        string detailField = jsonObject["Detail"]?.ToString();

                        var match = Regex.Match(detailField ?? "", @"(?<=Detail=).*?(?=\))");
                        res.errorMessage = match.Success ? match.Groups[0].Value : "خطا در دریافت اطلاعات از پنجره واحد";
                    }
                    catch
                    {
                        res.errorMessage = "خطا در پردازش پاسخ سرور";
                    }

                    return res;
                }

                return res;
            }
            catch (Exception ex)
            {
                res.isError = "true";
                res.errorMessage = ex.Message;
                return res;
            }
        }

        public async Task<Result> GetUserClaimsAsync(string id)
        {
            var res = new Result();

            try
            {
                string token = await GetTokenAsync();
                string baseUrl = "https://auth.haj.ir/apiauth/api/Users"; //_configuration["SingleWindowGetUser"];
                string url = $"{baseUrl}/{id}/Claims?page=1&pageSize=100";

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await _httpClient.SendAsync(request);
                string content = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    res.isError = "false";
                    res.errorMessage = content;
                    return res;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    res.isError = "true";

                    var match = Regex.Match(content, @"InvalidOperationException:\s*(.*)");
                    res.errorMessage = match.Success ? match.Groups[1].Value : "خطا در دریافت اطلاعات";

                    return res;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
                {
                    res.isError = "true";

                    try
                    {
                        JObject jsonObject = JObject.Parse(content);
                        string detailField = jsonObject["Detail"]?.ToString();

                        var match = Regex.Match(detailField ?? "", @"(?<=Detail=).*?(?=\))");
                        res.errorMessage = match.Success ? match.Groups[0].Value : "خطا در دریافت اطلاعات از پنجره واحد";
                    }
                    catch
                    {
                        res.errorMessage = "خطا در پردازش پاسخ سرور";
                    }

                    return res;
                }

                return res;
            }
            catch (Exception ex)
            {
                res.isError = "true";
                res.errorMessage = ex.Message;
                return res;
            }
        }

        public class resUser
        {
            public int pageSize { get; set; }
            public int totalCount { get; set; }
            public List<SSOUser> users { get; set; }
        }

        public class resClaims
        {
            public int pageSize { get; set; }
            public int totalCount { get; set; }
            public List<Claim> claims { get; set; }
        }

        public class Claim
        {
            public long claimId { get; set; }
            public string userId { get; set; }
            public string claimType { get; set; }
            public string claimValue { get; set; }
        }

        public class SSOUser
        {
            public string userName { get; set; }
            public string email { get; set; }
            public bool emailConfirmed { get; set; }
            public string phoneNumber { get; set; }
            public bool phoneNumberConfirmed { get; set; }
            public bool lockoutEnabled { get; set; }
            public bool twoFactorEnabled { get; set; }
            public int accessFailedCount { get; set; }
            public DateTime? lockoutEnd { get; set; }
            public string id { get; set; }
        }

        public class Result
        {
            public string isError { get; set; }
            public string errorMessage { get; set; }
        }

        public class AccessToken
        {
            [JsonProperty("access_token")]
            public string Token { get; set; }
        }
    }
}
