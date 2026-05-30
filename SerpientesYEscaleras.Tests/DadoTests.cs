using SerpientesYEscaleras.Core;
using Xunit;

namespace SerpientesYEscaleras.Tests;

public class DadoTests
{
    [Fact]
    public void Lanzar_RetornaValorEntre1Y6()
    {
        var dado = new Dado();

        for (int i = 0; i < 100; i++)
        {
            int valor = dado.Lanzar();
            Assert.InRange(valor, 1, 6);
        }
    }
}
