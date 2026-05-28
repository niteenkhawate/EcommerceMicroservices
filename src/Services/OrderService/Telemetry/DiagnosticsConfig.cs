using System.Diagnostics;

namespace OrderService.Telemetry;

public static class DiagnosticsConfig
{
    public static ActivitySource ActivitySource =
        new("OrderService");
}