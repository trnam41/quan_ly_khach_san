using Microsoft.Extensions.DependencyInjection;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.View;

internal static class Program
{
    internal static User? CurrentUser { get; set; }

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddHotelServices();
        services.AddSingleton<IFormDialogs, ScopedFormDialogs>();
        services.AddTransient<frmChinh>(provider =>
            new frmChinh(provider.GetRequiredService<IFormDialogs>()));

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });

        using var mainScope = provider.CreateScope();
        var main = mainScope.ServiceProvider.GetRequiredService<frmChinh>();
        Application.Run(main);
    }

    private sealed class ScopedFormDialogs(IServiceScopeFactory scopes) : IFormDialogs
    {
        public TResult Show<TForm, TResult>(Func<TForm, TResult> show) where TForm : Form
        {
            using var scope = scopes.CreateScope();
            using var form = ActivatorUtilities.CreateInstance<TForm>(scope.ServiceProvider);
            return show(form);
        }
    }
}

internal interface IFormDialogs
{
    TResult Show<TForm, TResult>(Func<TForm, TResult> show) where TForm : Form;
}