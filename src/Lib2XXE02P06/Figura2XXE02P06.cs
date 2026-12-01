public class Figura2XXE02P06
{
    // Perimetro del rectangulo
    public static double CalcularPerimetroRectangulo(double b, double a)
    {
        return 2 * (b + a);
    }

    // Area del rectangulo
    public static double CalcularAreaRectangulo(double b, double a)
    {
        return b * a;
    }

    // Volumen del prisma rectangular
    public static double CalcularVolumenPrismaRectangular(double area, double hPrisma)
    {
        return area * hPrisma;
    }
}