using System;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using UrlLabApp.Application;

namespace UrlLabApp.EntryPoints.EntityEventListeners {
	/// <summary>
	/// Reassignment-aware listener for the Question 6 example.
	/// </summary>
	[EntityEventListener(SchemaName = "UsrProduct")]
	public sealed class UsrProductReassignmentListenerExample : BaseEntityEventListener {
		private Guid _previousUserId;

		public override void OnUpdating(object sender, EntityBeforeEventArgs e) {
			base.OnUpdating(sender, e);
			Entity product = (Entity)sender;
			_previousUserId = product.GetTypedOldColumnValue<Guid>("UsrUserId");
		}

		public override void OnDeleting(object sender, EntityBeforeEventArgs e) {
			base.OnDeleting(sender, e);
			Entity product = (Entity)sender;
			_previousUserId = product.GetTypedColumnValue<Guid>("UsrUserId");
		}

		public override void OnInserted(object sender, EntityAfterEventArgs e) {
			base.OnInserted(sender, e);
			if (!Constants.UseReassignmentAwareProductCountListener) {
				return;
			}
			RecalculateCurrentUser((Entity)sender);
		}

		public override void OnUpdated(object sender, EntityAfterEventArgs e) {
			base.OnUpdated(sender, e);
			if (!Constants.UseReassignmentAwareProductCountListener) {
				return;
			}
			Entity product = (Entity)sender;
			Guid currentUserId = product.GetTypedColumnValue<Guid>("UsrUserId");
			Recalculate(product, _previousUserId);
			if (currentUserId != _previousUserId) {
				Recalculate(product, currentUserId);
			}
		}

		public override void OnDeleted(object sender, EntityAfterEventArgs e) {
			base.OnDeleted(sender, e);
			if (!Constants.UseReassignmentAwareProductCountListener) {
				return;
			}
			Recalculate((Entity)sender, _previousUserId);
		}

		private static void RecalculateCurrentUser(Entity product) =>
			Recalculate(product, product.GetTypedColumnValue<Guid>("UsrUserId"));

		private static void Recalculate(Entity product, Guid userId) {
			if (userId == Guid.Empty) {
				return;
			}
			new UsrProductCountService().Recalculate(product.UserConnection, userId);
		}
	}
}
