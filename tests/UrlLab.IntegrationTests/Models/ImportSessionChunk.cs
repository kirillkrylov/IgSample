#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Import session chunks
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("ImportSessionChunk")]
	public class ImportSessionChunk: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		/// <summary>
		/// Chunk data type
		/// </summary>
		[SchemaProperty("Type")]
		public int Type { get; set; }

		/// <summary>
		/// Chunk state
		/// </summary>
		[SchemaProperty("State")]
		public int State { get; set; }

		/// <summary>
		/// Chunk data
		/// </summary>
		[SchemaProperty("ImportParameters")]
		public Guid ImportParametersId { get; set; }

		[LookupProperty("ImportParameters")]
		public virtual FileImportParameters ImportParameters { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ChunkProcessResult by column ImportSessionChunkId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChunkProcessResult">See more about the ChunkProcessResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChunkProcessResult.ImportSessionChunkId))]
		public virtual List<ChunkProcessResult> CollectionOfChunkProcessResultByImportSessionChunk { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
