using System;
using ATF.Repository;
using ATF.Repository.Attributes;

namespace UrlLab.IntegrationTests.Models;

[Schema("UsrProduct")]
public class UsrProduct : BaseModel {
	[SchemaProperty("UsrName")]
	public string UsrName { get; set; }

	[SchemaProperty("UsrUser")]
	public Guid UsrUserId { get; set; }
}
