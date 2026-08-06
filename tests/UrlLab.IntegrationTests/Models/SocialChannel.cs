#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SocialChannel")]
	public class SocialChannel: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Title")]
		public string Title { get; set; }

		[SchemaProperty("Image")]
		public string ImageId { get; set; }

		[LookupProperty("Image")]
		public virtual SysImage Image { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("PublisherRightKind")]
		public bool PublisherRightKind { get; set; }

		[SchemaProperty("Color")]
		public string Color { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SocialChannelInFolder by column SocialChannelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelInFolder">See more about the SocialChannelInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelInFolder.SocialChannelId))]
		public virtual List<SocialChannelInFolder> CollectionOfSocialChannelInFolderBySocialChannel { get; set; }

		/// <summary>
		/// Collection of SocialChannelInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelInTag">See more about the SocialChannelInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelInTag.EntityId))]
		public virtual List<SocialChannelInTag> CollectionOfSocialChannelInTagByEntity { get; set; }

		/// <summary>
		/// Collection of SocialChannelPublisher by column ChannelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelPublisher">See more about the SocialChannelPublisher model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelPublisher.ChannelId))]
		public virtual List<SocialChannelPublisher> CollectionOfSocialChannelPublisherByChannel { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
