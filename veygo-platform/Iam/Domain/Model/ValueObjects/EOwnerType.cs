namespace Veygo.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Kind of owner that publishes vehicles (exposed as <c>individual</c> or <c>small-agency</c>).
/// </summary>
public enum EOwnerType
{
    Individual = 0,
    SmallAgency = 1
}