using System.Net.Http.Headers;
using System.Text;

namespace GraphQLClient.Auth
{
    public class AuthProvider : IAuthProvider
    {
        private readonly HttpClient _httpClient;

        public AuthProvider(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public void BasicAuth(string tokenId, string token)
        {
            var authBytes = Encoding.UTF8.GetBytes($"{tokenId}:{token}");
            var authHeader = Convert.ToBase64String(authBytes);

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeader);
        }
    }
}
