using System;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RevitOSA.Application.Settings;
using Path = System.IO.Path;

namespace RevitOSA.Application;

/// <summary>
///     Хост сервисов приложения: управляет жизненным циклом DI-контейнера и загрузкой пользовательских настроек.
/// </summary>
public static class Host
{
    private static IHost? _host;

    /// <summary>
    ///     Папка пользовательских настроек: %LOCALAPPDATA%/RevitOSA.
    /// </summary>
    private static readonly string LocalSettingsDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RevitOSA");

    /// <summary>
    ///     Полный путь к файлу настроек пользователя.
    /// </summary>
    private static readonly string LocalSettingsFile = Path.Combine(LocalSettingsDir, "appsettings.json");

    /// <summary>
    ///     Регистрирует сервисы плагина, настраивает конфигурацию и запускает хост.
    /// </summary>
    /// <returns>Задача, представляющая асинхронный запуск хоста.</returns>
    public static async Task StartAsync()
    {
        HostApplicationBuilder builder = new(new HostApplicationBuilderSettings
        {
            ApplicationName = "RevitOSA.Application",
            ContentRootPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
            DisableDefaults = true
        });

        // Общие сервисы (логирование, диагностика) из RevitOSA.ServiceDefaults
        builder.AddServiceDefaults();

        // Настройки: при первом запуске копируем бандл рядом с DLL в %LOCALAPPDATA%/RevitOSA
        EnsureLocalSettingsFile(builder.Environment.ContentRootPath);
        builder.Configuration.AddJsonFile(LocalSettingsFile, optional: true, reloadOnChange: true);
        RegisterSettings(builder.Services, builder.Configuration);

        // ↓ сюда позже добавишь регистрации сервисов модулей
        // builder.Services.AddSingleton<...>();

        _host = builder.Build();
        await _host.StartAsync();
    }

    /// <summary>
    ///     Останавливает хост и его <see cref="IHostedService" />-сервисы.
    /// </summary>
    /// <returns>Задача, представляющая асинхронную остановку хоста.</returns>
    public static async Task StopAsync()
    {
        if (_host is null)
        {
            return;
        }

        await _host.StopAsync();
    }

    /// <summary>
    ///     Возвращает сервис указанного типа из контейнера.
    /// </summary>
    /// <typeparam name="T">Тип сервиса.</typeparam>
    /// <returns>Экземпляр сервиса.</returns>
    /// <exception cref="System.InvalidOperationException">Сервис типа <typeparamref name="T" /> не зарегистрирован.</exception>
    /// <remarks>Для разрешения требуется запущенный хост.</remarks>
    public static T GetService<T>() where T : class
    {
        return _host!.Services.GetRequiredService<T>();
    }

    /// <summary>
    ///     Регистрирует POCO-настройки как <see cref="Microsoft.Extensions.Options.IOptions{T}" /> из секций конфигурации.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация хоста.</param>
    private static void RegisterSettings(IServiceCollection services, ConfigurationManager configuration)
    {
        services.Configure<AnnotationsSettings>(configuration.GetSection(nameof(AnnotationsSettings)));
        services.Configure<DocsSettings>(configuration.GetSection(nameof(DocsSettings)));
        services.Configure<DrawingsSettings>(configuration.GetSection(nameof(DrawingsSettings)));
        services.Configure<ElementParametersAssistantSettings>(configuration.GetSection(nameof(ElementParametersAssistantSettings)));
        services.Configure<ModellingSettings>(configuration.GetSection(nameof(ModellingSettings)));
        services.Configure<ReinforcementSettings>(configuration.GetSection(nameof(ReinforcementSettings)));
        services.Configure<SchedulesSettings>(configuration.GetSection(nameof(SchedulesSettings)));
    }

    /// <summary>
    ///     Создаёт папку настроек и копирует бандл appsettings.json при первом запуске.
    /// </summary>
    /// <param name="contentRootPath">Папка с DLL плагина (источник бандла).</param>
    private static void EnsureLocalSettingsFile(string contentRootPath)
    {
        if (File.Exists(LocalSettingsFile))
        {
            return;
        }

        Directory.CreateDirectory(LocalSettingsDir);
        string bundledFile = Path.Combine(contentRootPath, "appsettings.json");
        if (File.Exists(bundledFile))
        {
            File.Copy(bundledFile, LocalSettingsFile);
        }
    }
}
