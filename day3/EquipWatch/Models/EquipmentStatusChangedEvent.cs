namespace EquipWatch.Models;

public sealed record EquipmentStatusChangedEvent(
    string EquipmentId,
    string EquipmentName,
    EquipmentStatus PreviousStatus,
    EquipmentStatus NewStatus,
    DateTime Timestamp);