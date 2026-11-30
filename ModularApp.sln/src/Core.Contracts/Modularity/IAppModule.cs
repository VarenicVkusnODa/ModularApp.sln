using System.Windows;
namespace Core.Contracts.Modularity;
public interface IAppModule { string Id { get; } string Name { get; } Version ContractVersion { get; } IReadOnlyList<string> DependsOn { get; } void RegisterUi(IAppUiRegistry registry); }
public interface IAppUiRegistry { void RegisterScreen(string id, string title, Func<FrameworkElement> viewFactory); }