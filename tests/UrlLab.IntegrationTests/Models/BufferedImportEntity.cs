#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("BufferedImportEntity")]
	public class BufferedImportEntity: BaseModel {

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

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column1")]
		public string Column1 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column2")]
		public string Column2 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column3")]
		public string Column3 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column4")]
		public string Column4 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column5")]
		public string Column5 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column6")]
		public string Column6 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column7")]
		public string Column7 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column8")]
		public string Column8 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column9")]
		public string Column9 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column10")]
		public string Column10 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column11")]
		public string Column11 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column12")]
		public string Column12 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column13")]
		public string Column13 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column14")]
		public string Column14 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column15")]
		public string Column15 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column16")]
		public string Column16 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column17")]
		public string Column17 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column18")]
		public string Column18 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column19")]
		public string Column19 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column20")]
		public string Column20 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column21")]
		public string Column21 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column22")]
		public string Column22 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column23")]
		public string Column23 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column24")]
		public string Column24 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column25")]
		public string Column25 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column26")]
		public string Column26 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column27")]
		public string Column27 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column28")]
		public string Column28 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column29")]
		public string Column29 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column30")]
		public string Column30 { get; set; }

		[SchemaProperty("ImportSessionId")]
		public Guid ImportSessionId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column31")]
		public string Column31 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column32")]
		public string Column32 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column33")]
		public string Column33 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column34")]
		public string Column34 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column35")]
		public string Column35 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column36")]
		public string Column36 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column37")]
		public string Column37 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column38")]
		public string Column38 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column39")]
		public string Column39 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column40")]
		public string Column40 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column41")]
		public string Column41 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column42")]
		public string Column42 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column43")]
		public string Column43 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column44")]
		public string Column44 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column45")]
		public string Column45 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column46")]
		public string Column46 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column47")]
		public string Column47 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column48")]
		public string Column48 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column49")]
		public string Column49 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Column50")]
		public string Column50 { get; set; }

		[SchemaProperty("ImportExcelRowIndex")]
		public int ImportExcelRowIndex { get; set; }

		[SchemaProperty("ColumnGuid10")]
		public Guid ColumnGuid10 { get; set; }

		[SchemaProperty("ColumnGuid9")]
		public Guid ColumnGuid9 { get; set; }

		[SchemaProperty("ColumnGuid8")]
		public Guid ColumnGuid8 { get; set; }

		[SchemaProperty("ColumnGuid7")]
		public Guid ColumnGuid7 { get; set; }

		[SchemaProperty("ColumnGuid6")]
		public Guid ColumnGuid6 { get; set; }

		[SchemaProperty("ColumnGuid5")]
		public Guid ColumnGuid5 { get; set; }

		[SchemaProperty("ColumnGuid4")]
		public Guid ColumnGuid4 { get; set; }

		[SchemaProperty("ColumnGuid3")]
		public Guid ColumnGuid3 { get; set; }

		[SchemaProperty("ColumnGuid2")]
		public Guid ColumnGuid2 { get; set; }

		[SchemaProperty("ColumnGuid1")]
		public Guid ColumnGuid1 { get; set; }

		[SchemaProperty("ColumnDecimal10")]
		public decimal ColumnDecimal10 { get; set; }

		[SchemaProperty("ColumnDecimal9")]
		public decimal ColumnDecimal9 { get; set; }

		[SchemaProperty("ColumnDecimal8")]
		public decimal ColumnDecimal8 { get; set; }

		[SchemaProperty("ColumnDecimal7")]
		public decimal ColumnDecimal7 { get; set; }

		[SchemaProperty("ColumnDecimal6")]
		public decimal ColumnDecimal6 { get; set; }

		[SchemaProperty("ColumnDecimal5")]
		public decimal ColumnDecimal5 { get; set; }

		[SchemaProperty("ColumnDecimal4")]
		public decimal ColumnDecimal4 { get; set; }

		[SchemaProperty("ColumnDecimal3")]
		public decimal ColumnDecimal3 { get; set; }

		[SchemaProperty("ColumnDecimal2")]
		public decimal ColumnDecimal2 { get; set; }

		[SchemaProperty("ColumnDecimal1")]
		public decimal ColumnDecimal1 { get; set; }

		[SchemaProperty("ColumnBoolean10")]
		public bool ColumnBoolean10 { get; set; }

		[SchemaProperty("ColumnBoolean9")]
		public bool ColumnBoolean9 { get; set; }

		[SchemaProperty("ColumnBoolean8")]
		public bool ColumnBoolean8 { get; set; }

		[SchemaProperty("ColumnBoolean7")]
		public bool ColumnBoolean7 { get; set; }

		[SchemaProperty("ColumnBoolean6")]
		public bool ColumnBoolean6 { get; set; }

		[SchemaProperty("ColumnBoolean5")]
		public bool ColumnBoolean5 { get; set; }

		[SchemaProperty("ColumnBoolean4")]
		public bool ColumnBoolean4 { get; set; }

		[SchemaProperty("ColumnBoolean3")]
		public bool ColumnBoolean3 { get; set; }

		[SchemaProperty("ColumnBoolean2")]
		public bool ColumnBoolean2 { get; set; }

		[SchemaProperty("ColumnBoolean1")]
		public bool ColumnBoolean1 { get; set; }

		[SchemaProperty("ColumnInteger10")]
		public int ColumnInteger10 { get; set; }

		[SchemaProperty("ColumnInteger9")]
		public int ColumnInteger9 { get; set; }

		[SchemaProperty("ColumnInteger8")]
		public int ColumnInteger8 { get; set; }

		[SchemaProperty("ColumnInteger7")]
		public int ColumnInteger7 { get; set; }

		[SchemaProperty("ColumnInteger6")]
		public int ColumnInteger6 { get; set; }

		[SchemaProperty("ColumnInteger5")]
		public int ColumnInteger5 { get; set; }

		[SchemaProperty("ColumnInteger4")]
		public int ColumnInteger4 { get; set; }

		[SchemaProperty("ColumnInteger3")]
		public int ColumnInteger3 { get; set; }

		[SchemaProperty("ColumnInteger2")]
		public int ColumnInteger2 { get; set; }

		[SchemaProperty("ColumnInteger1")]
		public int ColumnInteger1 { get; set; }

		[SchemaProperty("ColumnTime10")]
		public DateTime ColumnTime10 { get; set; }

		[SchemaProperty("ColumnTime9")]
		public DateTime ColumnTime9 { get; set; }

		[SchemaProperty("ColumnTime8")]
		public DateTime ColumnTime8 { get; set; }

		[SchemaProperty("ColumnTime7")]
		public DateTime ColumnTime7 { get; set; }

		[SchemaProperty("ColumnTime6")]
		public DateTime ColumnTime6 { get; set; }

		[SchemaProperty("ColumnTime5")]
		public DateTime ColumnTime5 { get; set; }

		[SchemaProperty("ColumnTime4")]
		public DateTime ColumnTime4 { get; set; }

		[SchemaProperty("ColumnTime3")]
		public DateTime ColumnTime3 { get; set; }

		[SchemaProperty("ColumnTime2")]
		public DateTime ColumnTime2 { get; set; }

		[SchemaProperty("ColumnTime1")]
		public DateTime ColumnTime1 { get; set; }

		[SchemaProperty("ColumnCurrency10")]
		public string ColumnCurrency10 { get; set; }

		[SchemaProperty("ColumnCurrency9")]
		public string ColumnCurrency9 { get; set; }

		[SchemaProperty("ColumnCurrency8")]
		public string ColumnCurrency8 { get; set; }

		[SchemaProperty("ColumnCurrency7")]
		public string ColumnCurrency7 { get; set; }

		[SchemaProperty("ColumnCurrency6")]
		public string ColumnCurrency6 { get; set; }

		[SchemaProperty("ColumnCurrency5")]
		public string ColumnCurrency5 { get; set; }

		[SchemaProperty("ColumnCurrency4")]
		public string ColumnCurrency4 { get; set; }

		[SchemaProperty("ColumnCurrency3")]
		public string ColumnCurrency3 { get; set; }

		[SchemaProperty("ColumnCurrency2")]
		public string ColumnCurrency2 { get; set; }

		[SchemaProperty("ColumnCurrency1")]
		public string ColumnCurrency1 { get; set; }

		[SchemaProperty("ColumnDateTime1")]
		public DateTime ColumnDateTime1 { get; set; }

		[SchemaProperty("ColumnDate10")]
		public DateTime ColumnDate10 { get; set; }

		[SchemaProperty("ColumnDate9")]
		public DateTime ColumnDate9 { get; set; }

		[SchemaProperty("ColumnDate8")]
		public DateTime ColumnDate8 { get; set; }

		[SchemaProperty("ColumnDate7")]
		public DateTime ColumnDate7 { get; set; }

		[SchemaProperty("ColumnDate6")]
		public DateTime ColumnDate6 { get; set; }

		[SchemaProperty("ColumnDate5")]
		public DateTime ColumnDate5 { get; set; }

		[SchemaProperty("ColumnDate4")]
		public DateTime ColumnDate4 { get; set; }

		[SchemaProperty("ColumnDate3")]
		public DateTime ColumnDate3 { get; set; }

		[SchemaProperty("ColumnDate2")]
		public DateTime ColumnDate2 { get; set; }

		[SchemaProperty("ColumnDate1")]
		public DateTime ColumnDate1 { get; set; }

		[SchemaProperty("ColumnDateTime10")]
		public DateTime ColumnDateTime10 { get; set; }

		[SchemaProperty("ColumnDateTime9")]
		public DateTime ColumnDateTime9 { get; set; }

		[SchemaProperty("ColumnDateTime8")]
		public DateTime ColumnDateTime8 { get; set; }

		[SchemaProperty("ColumnDateTime7")]
		public DateTime ColumnDateTime7 { get; set; }

		[SchemaProperty("ColumnDateTime6")]
		public DateTime ColumnDateTime6 { get; set; }

		[SchemaProperty("ColumnDateTime5")]
		public DateTime ColumnDateTime5 { get; set; }

		[SchemaProperty("ColumnDateTime4")]
		public DateTime ColumnDateTime4 { get; set; }

		[SchemaProperty("ColumnDateTime3")]
		public DateTime ColumnDateTime3 { get; set; }

		[SchemaProperty("ColumnDateTime2")]
		public DateTime ColumnDateTime2 { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
