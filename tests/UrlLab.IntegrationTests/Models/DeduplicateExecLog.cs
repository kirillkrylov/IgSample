#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("DeduplicateExecLog")]
	public class DeduplicateExecLog: BaseModel {

		#region Schema Columns

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ProcedureName")]
		public string ProcedureName { get; set; }

		[SchemaProperty("CreatedOn")]
		public DateTime CreatedOn { get; set; }

		[SchemaProperty("ExecutedOn")]
		public DateTime ExecutedOn { get; set; }

		[SchemaProperty("CompletedOn")]
		public DateTime CompletedOn { get; set; }

		[SchemaProperty("SqlErrorCode")]
		public int SqlErrorCode { get; set; }

		[SchemaProperty("SqlErrorMessage")]
		public string SqlErrorMessage { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of DeduplicateExecLocker by column ConversationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateExecLocker">See more about the DeduplicateExecLocker model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateExecLocker.ConversationId))]
		public virtual List<DeduplicateExecLocker> CollectionOfDeduplicateExecLockerByConversation { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
