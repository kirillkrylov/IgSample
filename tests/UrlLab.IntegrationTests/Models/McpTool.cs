#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("McpTool")]
	public class McpTool: BaseModel {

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
		/// Whether the tool is exposed in the server tool list.
		/// </summary>
		[SchemaProperty("IsEnabled")]
		public bool IsEnabled { get; set; }

		/// <summary>
		/// JSON annotations object per the MCP tool spec.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Annotations")]
		public string Annotations { get; set; }

		/// <summary>
		/// JSON output schema (manually edited).
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("OutputSchema")]
		public string OutputSchema { get; set; }

		/// <summary>
		/// JSON input schema (manually edited).
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("InputSchema")]
		public string InputSchema { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		/// <summary>
		/// Tool name exposed to the AI platform (MCP name).
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExternalName")]
		public string ExternalName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Title")]
		public string Title { get; set; }

		/// <summary>
		/// Parent server this tool belongs to.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("McpServer")]
		public Guid McpServerId { get; set; }

		/// <inheritdoc cref="McpServerId"/>
		[LookupProperty("McpServer")]
		public virtual McpServer McpServer { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ToolSourceType")]
		public Guid ToolSourceTypeId { get; set; }

		[LookupProperty("ToolSourceType")]
		public virtual McpToolSourceType ToolSourceType { get; set; }

		/// <summary>
		/// Business process this tool is based on (process schema).
		/// </summary>
		[SchemaProperty("Process")]
		public Guid ProcessId { get; set; }

		/// <inheritdoc cref="ProcessId"/>
		[LookupProperty("Process")]
		public virtual SysSchema Process { get; set; }

		[SchemaProperty("SourceCodeAction")]
		public string SourceCodeAction { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
