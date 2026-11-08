using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdInventoryEngine
    {
        HouseholdInventoryItemSummary CalculateItemMovement(
            HouseholdInventoryItem item,
            IEnumerable<HouseholdInventoryTransaction> transactions,
            DateTime fromDate,
            DateTime toDate);

        HouseholdInventorySummary CalculateTotalInventory(
            IEnumerable<HouseholdInventoryItem> items,
            IEnumerable<HouseholdInventoryTransaction> transactions,
            DateTime fromDate,
            DateTime toDate);
    }

    public class HouseholdInventoryItemSummary
    {
        public int ItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal OpeningQuantity { get; set; }
        public decimal OpeningValue { get; set; }
        public decimal TotalImportQuantity { get; set; }
        public decimal TotalImportValue { get; set; }
        public decimal TotalExportQuantity { get; set; }
        public decimal TotalExportValue { get; set; }
        public decimal ClosingQuantity { get; set; }
        public decimal ClosingValue { get; set; }
    }

    public class HouseholdInventorySummary
    {
        public int TotalItems { get; set; }
        public decimal TotalOpeningValue { get; set; }
        public decimal TotalImportValue { get; set; }
        public decimal TotalExportValue { get; set; }
        public decimal TotalClosingValue { get; set; }
        public List<HouseholdInventoryItemSummary> Details { get; set; } = new();
    }

    /// <summary>
    /// Engine quản lý nhập - xuất - tồn kho phục vụ Sổ S2d-HKD theo Thông tư 152/2025/TT-BTC
    /// </summary>
    public class HouseholdInventoryEngine : IHouseholdInventoryEngine
    {
        public HouseholdInventoryItemSummary CalculateItemMovement(
            HouseholdInventoryItem item,
            IEnumerable<HouseholdInventoryTransaction> transactions,
            DateTime fromDate,
            DateTime toDate)
        {
            var summary = new HouseholdInventoryItemSummary
            {
                ItemId = item.Id,
                ItemCode = item.ItemCode,
                ItemName = item.ItemName,
                Unit = item.Unit,
                Category = item.Category
            };

            var itemTxs = transactions
                .Where(t => t.InventoryItemId == item.Id)
                .OrderBy(t => t.TransactionDate)
                .ToList();

            // Tính tồn đầu kỳ
            decimal openQty = item.OpeningQuantity;
            decimal openVal = item.OpeningValue;

            var priorTxs = itemTxs.Where(t => t.TransactionDate < fromDate);
            foreach (var tx in priorTxs)
            {
                if (string.Equals(tx.TransactionType, "Import", StringComparison.OrdinalIgnoreCase))
                {
                    openQty += tx.Quantity;
                    openVal += tx.TotalAmount;
                }
                else if (string.Equals(tx.TransactionType, "Export", StringComparison.OrdinalIgnoreCase))
                {
                    openQty -= tx.Quantity;
                    openVal -= tx.TotalAmount;
                }
            }

            summary.OpeningQuantity = openQty;
            summary.OpeningValue = Math.Max(0, openVal);

            // Tính phát sinh trong kỳ
            var periodTxs = itemTxs.Where(t => t.TransactionDate >= fromDate && t.TransactionDate <= toDate);
            decimal importQty = 0, importVal = 0;
            decimal exportQty = 0, exportVal = 0;

            foreach (var tx in periodTxs)
            {
                if (string.Equals(tx.TransactionType, "Import", StringComparison.OrdinalIgnoreCase))
                {
                    importQty += tx.Quantity;
                    importVal += tx.TotalAmount;
                }
                else if (string.Equals(tx.TransactionType, "Export", StringComparison.OrdinalIgnoreCase))
                {
                    exportQty += tx.Quantity;
                    exportVal += tx.TotalAmount;
                }
            }

            summary.TotalImportQuantity = importQty;
            summary.TotalImportValue = importVal;
            summary.TotalExportQuantity = exportQty;
            summary.TotalExportValue = exportVal;

            summary.ClosingQuantity = openQty + importQty - exportQty;
            summary.ClosingValue = Math.Max(0, openVal + importVal - exportVal);

            return summary;
        }

        public HouseholdInventorySummary CalculateTotalInventory(
            IEnumerable<HouseholdInventoryItem> items,
            IEnumerable<HouseholdInventoryTransaction> transactions,
            DateTime fromDate,
            DateTime toDate)
        {
            var summary = new HouseholdInventorySummary();
            var txList = transactions.ToList();

            foreach (var item in items)
            {
                var itemMov = CalculateItemMovement(item, txList, fromDate, toDate);
                summary.Details.Add(itemMov);
                summary.TotalOpeningValue += itemMov.OpeningValue;
                summary.TotalImportValue += itemMov.TotalImportValue;
                summary.TotalExportValue += itemMov.TotalExportValue;
                summary.TotalClosingValue += itemMov.ClosingValue;
            }

            summary.TotalItems = summary.Details.Count;
            return summary;
        }
    }
}

