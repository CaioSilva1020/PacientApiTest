using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.Http.Json;
using PatientApi.Models;

namespace PatientApi.IntegrationTests
{
    [TestClass]
    public class PatientApiIntegrationTests
    {
        private static WebApplicationFactory<Program> _factory = null!;
        private HttpClient _client = null!;

        [ClassInitialize]
        public static void ClassInit(TestContext context)
        {
            _factory = new WebApplicationFactory<Program>();
        }

        [TestInitialize]
        public void Setup()
        {
            _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = true
            });
        }

        [TestMethod]
        public async Task GetSwagger_ReturnsSuccess()
        {
            // No .NET 9 + Swashbuckle, a rota raiz deve carregar o Swagger se configurado
            var response = await _client.GetAsync("/");

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            // Verifica se contém algo relacionado ao Swagger UI
            Assert.IsTrue(content.Contains("swagger", StringComparison.OrdinalIgnoreCase) || content.Contains("SwaggerUI", StringComparison.OrdinalIgnoreCase), "Swagger UI não foi encontrado na raiz.");
        }

        [TestMethod]
        public async Task SearchPatients_ReturnsPatients()
        {
            var response = await _client.GetAsync("/api/patients/search?name=João");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var patients = await response.Content.ReadFromJsonAsync<List<Patient>>();
            Assert.IsNotNull(patients);
            Assert.IsTrue(patients.Count > 0);
            Assert.AreEqual("João Silva", patients[0].Name);
        }

        [TestMethod]
        public async Task GetPatientPhones_ReturnsPhones()
        {
            var response = await _client.GetAsync("/api/patients/1/phones");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var phones = await response.Content.ReadFromJsonAsync<List<string>>();
            Assert.IsNotNull(phones);
            Assert.IsTrue(phones.Count > 0);
        }

        [TestMethod]
        public async Task GetPatientPhones_InvalidId_ReturnsNotFound()
        {
            var response = await _client.GetAsync("/api/patients/999/phones");

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            _factory.Dispose();
        }
    }
}
