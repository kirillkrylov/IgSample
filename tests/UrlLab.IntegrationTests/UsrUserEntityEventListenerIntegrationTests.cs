using System;
using System.Linq;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using ATF.Repository;
using FluentAssertions;
using NUnit.Framework;
using UrlLab.IntegrationTests.Infrastructure;
using UrlLab.IntegrationTests.Models;

namespace UrlLab.IntegrationTests;

[TestFixture]
[NonParallelizable]
[AllureNUnit]
public sealed class UsrUserEntityEventListenerIntegrationTests : CreatioIntegrationFixture {
	[Test]
	[Description("Updating the User name refreshes its product count without reacting to the listener's calculated-field update.")]
	[AllureName("User listener ignores its calculated-field update")]
	[AllureDescription("Resets a User product count, updates only the User name, and verifies the listener restores the count without an endless self-trigger.")]
	public void UpdatingUserName_RecalculatesProductCountWithoutLoop() {
		// Arrange
		UsrUser user = CreateUser();
		CreateProduct(user.Id);
		SetProductCount(user.Id, 0);

		// Act
		RenameUser(user.Id);

		// Assert
		ReadUser(user.Id).UsrProductCount.Should().Be(1,
			because: "the User-name change must refresh the count while the nested count update is ignored");
	}

	[AllureStep("Create a lab User through ATF.Repository")]
	private UsrUser CreateUser() {
		UsrUser user = DataContext.CreateModel<UsrUser>();
		user.UsrName = $"Loop prevention user {Guid.NewGuid():N}";
		DataContext.Save().Success.Should().BeTrue(because: "the User is required for the loop-prevention scenario");
		return user;
	}

	[AllureStep("Create a Product linked to User '{userId}'")]
	private void CreateProduct(Guid userId) {
		UsrProduct product = DataContext.CreateModel<UsrProduct>();
		product.UsrName = $"Loop prevention product {Guid.NewGuid():N}";
		product.UsrUserId = userId;
		DataContext.Save().Success.Should().BeTrue(because: "the Product establishes the count to be recalculated");
	}

	[AllureStep("Reset persisted User '{userId}' product count to zero")]
	private void SetProductCount(Guid userId, int productCount) {
		IAppDataContext context = AppDataContextFactory.GetAppDataContext(DataProvider);
		UsrUser user = context.Models<UsrUser>().ToList().Single(item => item.Id == userId);
		user.UsrProductCount = productCount;
		context.Save().Success.Should().BeTrue(because: "the scenario must establish a stale count before the User update");
	}

	[AllureStep("Update User '{userId}' name")]
	private void RenameUser(Guid userId) {
		IAppDataContext context = AppDataContextFactory.GetAppDataContext(DataProvider);
		UsrUser user = context.Models<UsrUser>().ToList().Single(item => item.Id == userId);
		user.UsrName = $"Renamed loop prevention user {Guid.NewGuid():N}";
		context.Save().Success.Should().BeTrue(because: "the User name update must reach the entity event listener");
	}

	[AllureStep("Read persisted User '{userId}'")]
	private UsrUser ReadUser(Guid userId) => AppDataContextFactory.GetAppDataContext(DataProvider).Models<UsrUser>()
		.ToList()
		.Single(user => user.Id == userId);
}
