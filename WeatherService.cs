using Microsoft.Extensions.Options;
using System;

namespace OptionsPatternDemo
{
    public class WeatherService
    {
        private readonly MyAppSettings _settings;

        public WeatherService(IOptions<MyAppSettings> options)
        {
            _settings = options.Value;
        }

        public void DisplaySettings()
        {
            Console.WriteLine("Weather Service Configuration:");
            Console.WriteLine($"API Key: {_settings.ApiKey}");
            Console.WriteLine($"Base URL: {_settings.BaseUrl}");
            Console.WriteLine($"Refresh Interval: {_settings.RefreshInterval} seconds");
        }
    }
}