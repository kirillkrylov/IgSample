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
public sealed class UsrProductEntityEventListenerIntegrationTests : CreatioIntegrationFixture {
	[Test]
	[Description("Inserting a Product recalculates the linked User's persisted product count.")]
	[AllureName("Product insert recalculates the linked User count")]
	[AllureDescription("Creates one lab User and one Product through ATF.Repository, then verifies the persisted count maintained by the stateless listener.")]
	public void InsertingProduct_RecalculatesLinkedUserCount() {
		UsrUser user = CreateUser("Insert user");
		CreateProduct(user.Id, "Inserted product");

		ReadUser(user.Id).UsrProductCount.Should().Be(1,
			because: "the listener must count the Product after it has been inserted");
	}

	[Test]
	[Description("Updating a Product recalculates the linked User's persisted product count.")]
	[AllureName("Product update recalculates the linked User count")]
	[AllureDescription("Updates a Product name through ATF.Repository and verifies that the stateless listener recalculates the current User.")]
	public void UpdatingProduct_RecalculatesLinkedUserCount() {
		UsrUser user = CreateUser("Update user");
		UsrProduct product = CreateProduct(user.Id, "Original product");
		SetProductCount(user.Id, 0);
		ReadUser(user.Id).UsrProductCount.Should().Be(0,
			because: "the update scenario must prove the Product listener restores the count");
		product.UsrName = $"Updated product {Guid.NewGuid():N}";

		DataContext.Save().Success.Should().BeTrue(because: "ATF.Repository must persist the Product update");
		ReadUser(user.Id).UsrProductCount.Should().Be(1,
			because: "the listener must recalculate the current User after an update");
	}

	[Test]
	[Description("Deleting a Product recalculates the linked User's persisted product count.")]
	[AllureName("Product delete recalculates the linked User count")]
	[AllureDescription("Creates and deletes one Product through ATF.Repository, then verifies the stateless listener-maintained count is zero.")]
	public void DeletingProduct_RecalculatesLinkedUserCount() {
		UsrUser user = CreateUser("Delete user");
		UsrProduct product = CreateProduct(user.Id, "Deleted product");
		ReadUser(user.Id).UsrProductCount.Should().Be(1,
			because: "inserting the Product must first increment its linked User count");

		DataContext.DeleteModel(product);
		DataContext.Save().Success.Should().BeTrue(because: "ATF.Repository must persist the Product deletion");
		ReadUser(user.Id).UsrProductCount.Should().Be(0,
			because: "the listener must count no Products after deletion");
	}

	[AllureStep("Create lab User '{name}' through ATF.Repository")]
	private UsrUser CreateUser(string name) {
		UsrUser user = DataContext.CreateModel<UsrUser>();
		user.UsrName = $"{name} {Guid.NewGuid():N}";
		DataContext.Save().Success.Should().BeTrue(because: "the lab User is required for the relationship scenario");
		return user;
	}

	[AllureStep("Create lab Product '{name}' linked to User '{userId}' through ATF.Repository")]
	private UsrProduct CreateProduct(Guid userId, string name) {
		UsrProduct product = DataContext.CreateModel<UsrProduct>();
		product.UsrName = $"{name} {Guid.NewGuid():N}";
		product.UsrUserId = userId;
		DataContext.Save().Success.Should().BeTrue(because: "the Product insert must trigger the listener");
		return product;
	}

	[AllureStep("Read persisted User '{userId}' through ATF.Repository")]
	private UsrUser ReadUser(Guid userId) => AppDataContextFactory.GetAppDataContext(DataProvider).Models<UsrUser>()
		.ToList()
		.Single(user => user.Id == userId);

	[AllureStep("Reset persisted User '{userId}' product count to {productCount}")]
	private void SetProductCount(Guid userId, int productCount) {
		IAppDataContext freshContext = AppDataContextFactory.GetAppDataContext(DataProvider);
		UsrUser user = freshContext.Models<UsrUser>().ToList().Single(item => item.Id == userId);
		user.UsrProductCount = productCount;
		freshContext.Save().Success.Should().BeTrue(because: "the update scenario must reset the persisted count before exercising the Product listener");
	}
}
