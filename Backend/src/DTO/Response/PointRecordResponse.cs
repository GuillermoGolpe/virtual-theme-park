using System.Text.Json.Serialization;

namespace DTO.Response;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(PointIncomeRecordResponse), typeDiscriminator: "income")]
[JsonDerivedType(typeof(PointExpenseRecordResponse), typeDiscriminator: "expense")]
public record PointRecordResponse(
        DateTime Time,
        int Points);
