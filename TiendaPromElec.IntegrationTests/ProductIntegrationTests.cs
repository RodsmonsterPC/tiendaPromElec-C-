using Xunit;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using ProductApi.Models;
using System.Net;
using System.Net.Http.Json;
using TiendaPromElec.Controllers;


namespace TiendaPromElec.IntegrationTests
{
    public class ProductIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ProductIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        //  Positiva: obtiene productos públicos
        [Fact]
        public async Task GetProducts_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/Product");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        //  Positiva: obtener producto existente
        [Fact]
        public async Task GetProduct_ReturnsOk()
        {
            // Suponiendo que el producto con Id=1 existe en la base de datos de pruebas
            var response = await _client.GetAsync("/api/Product/1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }



        //  Positiva: login y acceso a recurso protegido
        [Fact]
        public async Task Login_And_AccessProtectedEndpoint()
        {
           
            var login = new LoginDto { Email = "juan.perez@email.com" };

           
            var response = await _client.PostAsJsonAsync("/api/Auth/login", login);
            response.EnsureSuccessStatusCode();

           
            var json = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
            Assert.NotNull(json); // Confirmar que no es null

            string token = json!.Token; 

          
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // Acceder a un endpoint protegido
            var orderResponse = await _client.GetAsync("/api/Order");
            Assert.Equal(HttpStatusCode.OK, orderResponse.StatusCode);
        }


        //  Positiva: acceso a endpoint protegido con token válido
        [Fact]
        public async Task AccessProtectedEndpoint_WithToken_ReturnsOk()
        {
            // Login para obtener token
            var login = new LoginDto { Email = "juan.perez@email.com" };
            var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", login);
            loginResponse.EnsureSuccessStatusCode();

            var tokenDto = await loginResponse.Content.ReadFromJsonAsync<TokenResponseDto>();
            Assert.NotNull(tokenDto);
            string token = tokenDto!.Token;

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var protectedResponse = await _client.GetAsync("/api/Order");
            Assert.Equal(HttpStatusCode.OK, protectedResponse.StatusCode);
        }


        //  Negativa: obtener producto inexistente
        [Fact]
        public async Task GetProduct_NotFound()
        {
            var response = await _client.GetAsync("/api/Product/9999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        public class TokenResponseDto
        {
            public string Token { get; set; } = string.Empty;
            public DateTime Expires { get; set; }
        }

        //  Negativa: acceso sin token
        [Fact]
        public async Task AccessProtectedEndpoint_WithoutToken_Fails()
        {
            var response = await _client.GetAsync("/api/Order");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        //  Negativa: login con email inexistente
        [Fact]
        public async Task Login_InvalidUser_ReturnsUnauthorized()
        {
            var login = new LoginDto { Email = "inexistente@email.com" };
            var response = await _client.PostAsJsonAsync("/api/Auth/login", login);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
        //  Negativa: acceso a endpoint protegido sin token
        [Fact]
        public async Task AccessProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
        {
            var response = await _client.GetAsync("/api/Order");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        //  Negativa: acceso a endpoint protegido con token inválido
        [Fact]
        public async Task AccessProtectedEndpoint_WithInvalidToken_ReturnsUnauthorized()
        {
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "token_invalido");

            var response = await _client.GetAsync("/api/Order");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}