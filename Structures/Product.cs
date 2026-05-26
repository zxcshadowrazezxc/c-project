using System;

namespace WarehouseSystem.Structures
{
    [Serializable]

    // ===== СТРУКТУРА ТОВАРА =====
    public struct Product
    {
        public int Id;
        public string Name;
        public string Unit;
        public double Price;
        public int Quantity;
        public int SupplierId;
    }
}
