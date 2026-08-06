using System;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using UrlLabApp.Application;

namespace UrlLabApp.EntryPoints.EntityEventListeners {
	/// <summary>
	/// Recalculates the current User's product count after a Product change.
	/// This is the simple Question 5 listener; it deliberately does not handle reassignment.
	/// </summary>
	[EntityEventListener(SchemaName = "UsrProduct")]
	public sealed class UsrProductStatelessEntityEventListener : BaseEntityEventListener {
		public override void OnInserted(object sender, EntityAfterEventArgs e) {
			base.OnInserted(sender, e);
			if (Constants.UseReassignmentAwareProductCountListener) {
				return;
			}
			RecalculateCurrentUser((Entity)sender);
		}

		public override void OnUpdated(object sender, EntityAfterEventArgs e) {
			base.OnUpdated(sender, e);
			if (Constants.UseReassignmentAwareProductCountListener) {
				return;
			}
			RecalculateCurrentUser((Entity)sender);
		}

		public override void OnDeleted(object sender, EntityAfterEventArgs e) {
			base.OnDeleted(sender, e);
			if (Constants.UseReassignmentAwareProductCountListener) {
				return;
			}
			RecalculateCurrentUser((Entity)sender);
		}

		private static void RecalculateCurrentUser(Entity product) {
			Guid userId = product.GetTypedColumnValue<Guid>("UsrUserId");
			if (userId != Guid.Empty) {
				new UsrProductCountService().Recalculate(product.UserConnection, userId);
			}
		}
	}
}
