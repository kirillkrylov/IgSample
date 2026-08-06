#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MessageNotifier")]
	public class MessageNotifier: BaseModel {

		#region Schema Columns

		[SchemaProperty("CreatedOn")]
		public DateTime CreatedOn { get; set; }

		[SchemaProperty("CreatedBy")]
		public Guid CreatedById { get; set; }

		[LookupProperty("CreatedBy")]
		public virtual Contact CreatedBy { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		[SchemaProperty("ModifiedBy")]
		public Guid ModifiedById { get; set; }

		[LookupProperty("ModifiedBy")]
		public virtual Contact ModifiedBy { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SchemaUId")]
		public Guid SchemaUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ClassName")]
		public string ClassName { get; set; }

		[SchemaProperty("AliasNotifier")]
		public Guid AliasNotifierId { get; set; }

		[LookupProperty("AliasNotifier")]
		public virtual MessageNotifier AliasNotifier { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HistoryV2ClassName")]
		public string HistoryV2ClassName { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of BaseMessageHistory by column MessageNotifierId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseMessageHistory">See more about the BaseMessageHistory model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseMessageHistory.MessageNotifierId))]
		public virtual List<BaseMessageHistory> CollectionOfBaseMessageHistoryByMessageNotifier { get; set; }

		/// <summary>
		/// Collection of ListenerByNotifier by column MessageNotifierId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ListenerByNotifier">See more about the ListenerByNotifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ListenerByNotifier.MessageNotifierId))]
		public virtual List<ListenerByNotifier> CollectionOfListenerByNotifierByMessageNotifier { get; set; }

		/// <summary>
		/// Collection of MessageNotifier by column AliasNotifierId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageNotifier">See more about the MessageNotifier model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageNotifier.AliasNotifierId))]
		public virtual List<MessageNotifier> CollectionOfMessageNotifierByAliasNotifier { get; set; }

		/// <summary>
		/// Collection of MessageNotifierBySection by column MessageNotifierId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MessageNotifierBySection">See more about the MessageNotifierBySection model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MessageNotifierBySection.MessageNotifierId))]
		public virtual List<MessageNotifierBySection> CollectionOfMessageNotifierBySectionByMessageNotifier { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
