using System.Text.Json.Serialization;

namespace SolidMatrix.ArtGrid.Models;

[JsonSerializable(typeof(ModelsLayout))]
public partial class ModelsLayoutJsonContext : JsonSerializerContext { }