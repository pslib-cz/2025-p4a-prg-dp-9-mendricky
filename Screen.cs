namespace ThermostatUi;

public interface IHardwareController
{
    void ConnectSensors();
    void DisconnectSensors();
}

public sealed class HardwareController : IHardwareController
{
    private bool _connected;

    public void ConnectSensors()
    {
        if (_connected)
        {
            throw new InvalidOperationException("Sensors are already connected.");
        }

        // Simulated hardware initialization.
        _connected = true;
    }

    public void DisconnectSensors()
    {
        if (!_connected)
        {
            throw new InvalidOperationException("Sensors are not connected.");
        }

        // Simulated hardware teardown.
        _connected = false;
    }
}

public abstract class Screen
{
    private readonly IHardwareController _hardware;

    protected Screen(IHardwareController hardware)
    {
        _hardware = hardware;
    }

    // Template method: fixed, enforced order.
    public void Show()
    {
        InitializeHardware();
        try
        {
            RenderContent();
        }
        finally
        {
            ReleaseHardware();
        }
    }

    private void InitializeHardware()
    {
        _hardware.ConnectSensors();
    }

    protected abstract void RenderContent();

    private void ReleaseHardware()
    {
        _hardware.DisconnectSensors();
    }
}

public sealed class TemperatureSettingsScreen : Screen
{
    public TemperatureSettingsScreen(IHardwareController hardware) : base(hardware)
    {
    }

    protected override void RenderContent()
    {
        Console.WriteLine("Nastavení teploty: 21°C");
    }
}

public sealed class EcoModeScreen : Screen
{
    public EcoModeScreen(IHardwareController hardware) : base(hardware)
    {
    }

    protected override void RenderContent()
    {
        Console.WriteLine("Úsporný režim aktivní");
    }
}
