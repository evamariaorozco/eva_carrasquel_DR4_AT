namespace AgenciaTurismo.Web.Services;

public delegate decimal CalculateDelegate(decimal preco);

public static class CalculosPacote
{
        public static decimal AplicarDescontoDezPorCento(decimal precoDiaria)
    {
        return precoDiaria * 0.90m;
    }

    public static CalculateDelegate Desconto = AplicarDescontoDezPorCento;

    public static Func<int, int, decimal> CalcularTotal =
        (numeroDiarias, precoDiariaEmCentavos) => numeroDiarias * precoDiariaEmCentavos / 100m;

    public static int EmCentavos(decimal preco) => (int)Math.Round(preco * 100);
}