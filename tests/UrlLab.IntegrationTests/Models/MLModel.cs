#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MLModel")]
	public class MLModel: BaseModel {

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
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("TrainFrequency")]
		public int TrainFrequency { get; set; }

		[SchemaProperty("TrainedOn")]
		public DateTime TrainedOn { get; set; }

		[SchemaProperty("TriedToTrainOn")]
		public DateTime TriedToTrainOn { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MetaData")]
		public string MetaData { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MetaDataLcz")]
		public string MetaDataLcz { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TrainingSetQuery")]
		public string TrainingSetQuery { get; set; }

		[SchemaProperty("RootSchemaUId")]
		public Guid RootSchemaUId { get; set; }

		[SchemaProperty("State")]
		public Guid StateId { get; set; }

		[LookupProperty("State")]
		public virtual MLModelState State { get; set; }

		[SchemaProperty("InstanceMetric")]
		public decimal InstanceMetric { get; set; }

		[SchemaProperty("MetricThreshold")]
		public decimal MetricThreshold { get; set; }

		[SchemaProperty("PredictionEnabled")]
		public bool PredictionEnabled { get; set; }

		[SchemaProperty("TrainSessionId")]
		public Guid TrainSessionId { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("MLProblemType")]
		public Guid MLProblemTypeId { get; set; }

		[LookupProperty("MLProblemType")]
		public virtual MLProblemType MLProblemType { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ModelInstanceUId")]
		public string ModelInstanceUId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LastError")]
		public string LastError { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[SchemaProperty("BatchPredictedOn")]
		public DateTime BatchPredictedOn { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("BatchPredictionQuery")]
		public string BatchPredictionQuery { get; set; }

		[SchemaProperty("TargetColumnUId")]
		public Guid TargetColumnUId { get; set; }

		[SchemaProperty("BatchPredictionStartMethod")]
		public Guid BatchPredictionStartMethodId { get; set; }

		[LookupProperty("BatchPredictionStartMethod")]
		public virtual MLTaskStartMethod BatchPredictionStartMethod { get; set; }

		[SchemaProperty("TrainingMinimumRecordsCount")]
		public int TrainingMinimumRecordsCount { get; set; }

		[SchemaProperty("TrainingMaxRecordsCount")]
		public int TrainingMaxRecordsCount { get; set; }

		[SchemaProperty("PredictedResultColumnUId")]
		public Guid PredictedResultColumnUId { get; set; }

		[SchemaProperty("MLConfidentValueMethod")]
		public Guid MLConfidentValueMethodId { get; set; }

		[LookupProperty("MLConfidentValueMethod")]
		public virtual MLConfidentValueMethod MLConfidentValueMethod { get; set; }

		[SchemaProperty("ConfidentValueLowEdge")]
		public decimal ConfidentValueLowEdge { get; set; }

		[SchemaProperty("CFUserColumnPath")]
		public string CFUserColumnPath { get; set; }

		[SchemaProperty("CFItemColumnPath")]
		public string CFItemColumnPath { get; set; }

		[SchemaProperty("CFInteractionValueColumnPath")]
		public string CFInteractionValueColumnPath { get; set; }

		[SchemaProperty("ListPredictResultSchemaUId")]
		public Guid ListPredictResultSchemaUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ListPredictResultSubjectColumn")]
		public string ListPredictResultSubjectColumn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ListPredictResultObjectColumn")]
		public string ListPredictResultObjectColumn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ListPredictResultValueColumn")]
		public string ListPredictResultValueColumn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ListPredictResultModelColumn")]
		public string ListPredictResultModelColumn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ListPredictResultDateColumn")]
		public string ListPredictResultDateColumn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FactorsCounts")]
		public string FactorsCounts { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RegularizationValues")]
		public string RegularizationValues { get; set; }

		[SchemaProperty("PredictionSchemaUId")]
		public Guid PredictionSchemaUId { get; set; }

		[SchemaProperty("LowerScoreThreshold")]
		public decimal LowerScoreThreshold { get; set; }

		[SchemaProperty("LastTrainingError")]
		public Guid LastTrainingErrorId { get; set; }

		[LookupProperty("LastTrainingError")]
		public virtual MLError LastTrainingError { get; set; }

		[SchemaProperty("SequenceItemValueColumnPath")]
		public string SequenceItemValueColumnPath { get; set; }

		[SchemaProperty("SequenceItemPositionColumnPath")]
		public string SequenceItemPositionColumnPath { get; set; }

		[SchemaProperty("SequenceIdentifierColumnPath")]
		public string SequenceIdentifierColumnPath { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("OpenaiApiKey")]
		public string OpenaiApiKey { get; set; }

		[SchemaProperty("LlmModelPrompt")]
		public string LlmModelPrompt { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LlmModelName")]
		public string LlmModelName { get; set; }

		[SchemaProperty("LlmModelTemperature")]
		public decimal LlmModelTemperature { get; set; }

		[SchemaProperty("DocumentMaxChunkSize")]
		public int DocumentMaxChunkSize { get; set; }

		[SchemaProperty("DocumentChunkSizeOverlap")]
		public int DocumentChunkSizeOverlap { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of MLClassificationResult by column ModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLClassificationResult">See more about the MLClassificationResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLClassificationResult.ModelId))]
		public virtual List<MLClassificationResult> CollectionOfMLClassificationResultByModel { get; set; }

		/// <summary>
		/// Collection of MLModelColumn by column MLModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelColumn">See more about the MLModelColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelColumn.MLModelId))]
		public virtual List<MLModelColumn> CollectionOfMLModelColumnByMLModel { get; set; }

		/// <summary>
		/// Collection of MLModelFile by column MLModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFile">See more about the MLModelFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFile.MLModelId))]
		public virtual List<MLModelFile> CollectionOfMLModelFileByMLModel { get; set; }

		/// <summary>
		/// Collection of MLModelInFolder by column MLModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelInFolder">See more about the MLModelInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelInFolder.MLModelId))]
		public virtual List<MLModelInFolder> CollectionOfMLModelInFolderByMLModel { get; set; }

		/// <summary>
		/// Collection of MLModelInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelInTag">See more about the MLModelInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelInTag.EntityId))]
		public virtual List<MLModelInTag> CollectionOfMLModelInTagByEntity { get; set; }

		/// <summary>
		/// Collection of MLPrediction by column ModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLPrediction">See more about the MLPrediction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLPrediction.ModelId))]
		public virtual List<MLPrediction> CollectionOfMLPredictionByModel { get; set; }

		/// <summary>
		/// Collection of MLTrainSession by column MLModelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLTrainSession">See more about the MLTrainSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLTrainSession.MLModelId))]
		public virtual List<MLTrainSession> CollectionOfMLTrainSessionByMLModel { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
