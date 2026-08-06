using System.Linq;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using UrlLabApp.Application;

namespace UrlLabApp.EntryPoints.EntityEventListeners {
	/// <summary>
	/// Refreshes a User's product count only when a business input column changes.
	/// </summary>
	[EntityEventListener(SchemaName = "UsrUser")]
	public sealed class UsrUserEntityEventListener : BaseEntityEventListener {
		public override void OnUpdated(object sender, EntityAfterEventArgs e) {
			base.OnUpdated(sender, e);
			Entity user = (Entity)sender;
			if (!user.GetChangedColumnValues().Any(value => value.Name == "UsrName")) {
				return;
			}

			new UsrProductCountService().Recalculate(user.UserConnection, user.PrimaryColumnValue);
		}
	}
}
