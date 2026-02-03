using ThermostatUi;

var hardware = new HardwareController();

Screen[] screens =
{
    new TemperatureSettingsScreen(hardware),
    new EcoModeScreen(hardware)
};

foreach (var screen in screens)
{
    screen.Show();
}
