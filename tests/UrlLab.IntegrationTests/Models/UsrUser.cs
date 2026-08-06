using ATF.Repository;
using ATF.Repository.Attributes;

namespace UrlLab.IntegrationTests.Models;

[Schema("UsrUser")]
public class UsrUser : BaseModel {
	[SchemaProperty("UsrName")]
	public string UsrName { get; set; }

	[SchemaProperty("UsrProductCount")]
	public int UsrProductCount { get; set; }
}
