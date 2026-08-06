using System;
using System.IO;
using System.Text.Json;

namespace UrlLab.IntegrationTests.Infrastructure;

public sealed class CreatioTestSettings {
	private CreatioTestSettings(Uri url, bool isNetCore, string username, string password, string accessToken) {
		Url = url;
		IsNetCore = isNetCore;
		Username = username;
		Password = password;
		AccessToken = accessToken;
	}

	public Uri Url { get; }
	public bool IsNetCore { get; }
	public string Username { get; }
	public string Password { get; }
	public string AccessToken { get; }
	public bool UsesAccessToken => !string.IsNullOrWhiteSpace(AccessToken);
	public string RestEndpoint(string serviceRoute) => IsNetCore
		? $"rest/{serviceRoute}"
		: $"0/rest/{serviceRoute}";
	public string EndpointUrl(string serviceRoute) =>
		$"{Url.ToString().TrimEnd('/')}/{RestEndpoint(serviceRoute)}";
	public override string ToString() => $"Creatio URL: {Url}; IsNetCore: {IsNetCore}; Authentication: {(UsesAccessToken ? "access token" : "username/password")}";

	public static CreatioTestSettings Load() {
		string testSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
		using JsonDocument testSettings = JsonDocument.Parse(File.ReadAllText(testSettingsPath));
		string environmentName = testSettings.RootElement.GetProperty("ClioEnvironment").GetString();
		string clioSettingsPath = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"creatio", "clio", "appsettings.json");
		using JsonDocument clioSettings = JsonDocument.Parse(File.ReadAllText(clioSettingsPath));
		JsonElement environment = clioSettings.RootElement
			.GetProperty("Environments")
			.GetProperty(environmentName);
		string Read(string name) => environment.TryGetProperty(name, out JsonElement value) ? value.GetString() : null;
		string url = Read("Uri");
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri applicationUrl)) {
			throw new InvalidOperationException("Set CREATIO_URL to an absolute Creatio application URL.");
		}
		if (!environment.TryGetProperty("IsNetCore", out JsonElement netCoreValue)) {
			throw new InvalidOperationException($"Clio environment '{environmentName}' does not define IsNetCore.");
		}
		bool isNetCore = netCoreValue.GetBoolean();
		string token = Read("AccessToken");
		string username = Read("Login");
		string password = Read("Password");
		bool hasToken = !string.IsNullOrWhiteSpace(token);
		bool hasPassword = !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password);
		if (hasToken == hasPassword) {
			throw new InvalidOperationException(
				$"Clio environment '{environmentName}' must contain either AccessToken or Login and Password.");
		}
		return new CreatioTestSettings(applicationUrl, isNetCore, username, password, token);
	}
}
