using ATF.Repository;
using ATF.Repository.Providers;
using Creatio.Client;
using NUnit.Framework;

namespace UrlLab.IntegrationTests.Infrastructure;

public abstract class CreatioIntegrationFixture {
	protected CreatioTestSettings Settings { get; private set; }
	protected IDataProvider DataProvider { get; private set; }
	protected IAppDataContext DataContext { get; private set; }
	protected IAppProcessContext ProcessContext { get; private set; }
	protected ICreatioClient CreatioClient { get; private set; }

	[OneTimeSetUp]
	public void CreateContexts() {
		Settings = CreatioTestSettings.Load();
		DataProvider = Settings.UsesAccessToken
			? new RemoteDataProvider(Settings.Url.ToString(), Settings.AccessToken, Settings.IsNetCore)
			: new RemoteDataProvider(Settings.Url.ToString(), Settings.Username, Settings.Password, Settings.IsNetCore);
		DataContext = AppDataContextFactory.GetAppDataContext(DataProvider);
		ProcessContext = AppProcessContextFactory.GetAppProcessContext(DataProvider);
		CreatioClient = Settings.UsesAccessToken
			? new CreatioClient(Settings.Url.ToString(), Settings.AccessToken, Settings.IsNetCore)
			: new CreatioClient(Settings.Url.ToString(), Settings.Username, Settings.Password, Settings.IsNetCore);
		TestContext.Progress.WriteLine($"Creatio URL: {Settings.Url}; IsNetCore: {Settings.IsNetCore}");
	}
}
