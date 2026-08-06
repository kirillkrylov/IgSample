#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SocialMessage")]
	public class SocialMessage: BaseModel {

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

		[SchemaProperty("EntitySchemaUId")]
		public Guid EntitySchemaUId { get; set; }

		[SchemaProperty("EntityId")]
		public Guid EntityId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Message")]
		public string Message { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SocialMessage Parent { get; set; }

		[SchemaProperty("LikeCount")]
		public int LikeCount { get; set; }

		[SchemaProperty("CommentCount")]
		public int CommentCount { get; set; }

		[SchemaProperty("LastActionOn")]
		public DateTime LastActionOn { get; set; }

		[SchemaProperty("UserAccess")]
		public int UserAccess { get; set; }

		[SchemaProperty("ExternalCommentCount")]
		public int ExternalCommentCount { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ESNNotification by column SocialMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ESNNotification">See more about the ESNNotification model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ESNNotification.SocialMessageId))]
		public virtual List<ESNNotification> CollectionOfESNNotificationBySocialMessage { get; set; }

		/// <summary>
		/// Collection of SocialLike by column SocialMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialLike">See more about the SocialLike model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialLike.SocialMessageId))]
		public virtual List<SocialLike> CollectionOfSocialLikeBySocialMessage { get; set; }

		/// <summary>
		/// Collection of SocialMention by column SocialMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMention">See more about the SocialMention model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMention.SocialMessageId))]
		public virtual List<SocialMention> CollectionOfSocialMentionBySocialMessage { get; set; }

		/// <summary>
		/// Collection of SocialMessage by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMessage">See more about the SocialMessage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMessage.ParentId))]
		public virtual List<SocialMessage> CollectionOfSocialMessageByParent { get; set; }

		/// <summary>
		/// Collection of SocialMessageEntity by column SocialMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialMessageEntity">See more about the SocialMessageEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialMessageEntity.SocialMessageId))]
		public virtual List<SocialMessageEntity> CollectionOfSocialMessageEntityBySocialMessage { get; set; }

		/// <summary>
		/// Collection of VwSocialSubscription by column SocialMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialSubscription">See more about the VwSocialSubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialSubscription.SocialMessageId))]
		public virtual List<VwSocialSubscription> CollectionOfVwSocialSubscriptionBySocialMessage { get; set; }

		/// <summary>
		/// Collection of VwSocialUnsubscription by column SocialMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription">See more about the VwSocialUnsubscription model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSocialUnsubscription.SocialMessageId))]
		public virtual List<VwSocialUnsubscription> CollectionOfVwSocialUnsubscriptionBySocialMessage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
