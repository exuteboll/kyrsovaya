namespace Pharmacy_chain.Models.Enums;

public enum OrderStatus
{
    Pending = 0,    // Ожидает подтверждения
    Confirmed = 1,  // Подтверждён фармацевтом
    Completed = 2,  // Выдан
    Cancelled = 3   // Отменён
}
