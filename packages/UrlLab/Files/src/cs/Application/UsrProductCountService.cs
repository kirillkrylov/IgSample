using System;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;

namespace UrlLabApp.Application {
	/// <summary>
	/// Recalculates the denormalized product count stored on one lab user.
	/// </summary>
	internal interface IUsrProductCountService {
		void Recalculate(UserConnection userConnection, Guid userId);
	}

	internal sealed class UsrProductCountService : IUsrProductCountService {
		public void Recalculate(UserConnection userConnection, Guid userId) {
			EntitySchemaQuery products = new EntitySchemaQuery(userConnection.EntitySchemaManager, "UsrProduct");
			products.AddColumn("Id");
			products.Filters.Add(products.CreateFilterWithParameters(
				FilterComparisonType.Equal, "UsrUser", userId));
			int productCount = products.GetEntityCollection(userConnection).Count;

			new Update(userConnection, "UsrUser")
				.Set("UsrProductCount", Column.Parameter(productCount))
				.Where("Id").IsEqual(Column.Parameter(userId))
				.Execute();
		}
	}
}
