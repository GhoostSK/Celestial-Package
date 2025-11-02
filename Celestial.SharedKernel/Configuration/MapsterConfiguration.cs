using System.Reflection;
using Mapster;

namespace Celestial.SharedKernel.Configuration;

public static class MapsterConfiguration
{
    public static void RegisterMapster()
    {
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
    }
}