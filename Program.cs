using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;

namespace OptionsPatternDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    services.Configure<MyAppSettings>(context.Configuration.GetSection("MyAppSettings"));
                    services.AddTransient<WeatherService>();
                })
                .Build();

            var weatherService = host.Services.GetRequiredService<WeatherService>();
            weatherService.DisplaySettings();
        }
    }
}