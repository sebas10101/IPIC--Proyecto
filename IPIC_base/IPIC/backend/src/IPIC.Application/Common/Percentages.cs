namespace IPIC.Application.Common;

internal static class Percentages
{
    public static double Of(int part, int total) => total == 0 ? 0 : Math.Round(part * 100.0 / total, 1);
}
