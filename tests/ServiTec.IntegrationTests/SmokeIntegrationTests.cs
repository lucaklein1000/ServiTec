using System.Net;

namespace ServiTec.IntegrationTests;

public class SmokeIntegrationTests : IClassFixture<ServiTecApiFactory>
{
    private readonly HttpClient _client;

    public SmokeIntegrationTests(ServiTecApiFactory factory)
    {
        // Creamos un cliente HTTP que apunta directamente a tu API levantada en memoria
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Api_ConSqlServerEfimero_ArrancaYRespondeSwagger()
    {
        // Act: llamamos a Swagger (si no lo tienes activado en Testing, lo cambiaremos por un endpoint público)
        var response = await _client.GetAsync("/swagger/index.html");

        // Assert: comprobamos que la API responde 200 OK
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
