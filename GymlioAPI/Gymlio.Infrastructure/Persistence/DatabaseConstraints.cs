namespace Gymlio.Infrastructure.Persistence;

public static class DatabaseConstraints
{
    public const int StandardStringLength = 255;
    public const int DescriptiveStringLength = 2000;
    
    private const int DecimalPrecision = 10;
    private const int DecimalScale = 2;
        
    // Helper method to generate the decimal column type string
    public static string DecimalColumnType => $"decimal({DecimalPrecision},{DecimalScale})";
}