using System;
using System.Collections.Generic;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using UrlLabApp;
using App = UrlLabApp.UrlLabApp;

namespace UrlLab.Tests {
	[TestFixture(Category = "UnitTests")]
	public class UrlLabAppTests : BaseComposableAppTestFixture {
		protected override void SetUp() {
			base.SetUp();
			App.InjectedServices = new List<Func<IServiceCollection, IServiceCollection>> {
				services => {
					services.AddSingleton("default");
					services.AddSingleton<IEnumerable<int>>(new[] { 1 });
					services.AddSingleton<IEnumerable<int>>(new[] { 2 });
					services.AddKeyedSingleton("key", "keyed");
					return services;
				}
			};
			App.Instance.Reset();
		}

		protected override void TearDown() {
			App.InjectedServices = null;
			App.Instance.Reset();
			base.TearDown();
		}

		[Test]
		[Description("UrlLabApp forwards ordinary and keyed DI resolution to its service provider")]
		public void ServiceAccessors_ReturnRegisteredServices() {
			// Arrange
			App sut = App.Instance;

			// Act
			string required = sut.GetRequiredService<string>();
			string optional = sut.GetService<string>();
			string keyed = sut.GetKeyedService<string>("key");
			string requiredKeyed = sut.GetRequiredKeyedService<string>("key");
			IEnumerable<IEnumerable<int>> all = sut.GetServices<IEnumerable<int>>();

			// Assert
			required.Should().Be("default", because: "required resolution forwards to the package provider");
			optional.Should().Be("default", because: "optional resolution forwards to the package provider");
			keyed.Should().Be("keyed", because: "keyed resolution forwards the supplied key");
			requiredKeyed.Should().Be("keyed", because: "required keyed resolution forwards the supplied key");
			all.Should().HaveCount(2, because: "multi-service resolution preserves every registration");
		}
	}
}
