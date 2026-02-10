using System;
using System.Collections.Generic;

namespace Core.ViewModels.ItemViewModels
{
    // ===== Item Balance View Models =====
    public class ItemCurrentBalanceViewModel
    {
        public int ItemCurrentBalanceId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int? WarehouseId { get; set; }
        public decimal CurrentQuantity { get; set; }
        public decimal? CurrentCost { get; set; }
        public decimal? CurrentPrice { get; set; }
        public decimal? TotalValue { get; set; }
        public DateTime? LastMovementDate { get; set; }
    }

    public class ItemBalanceVM
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
    }

    public class ItemOpenBalanceVm
    {
        public int ItemId { get; set; }
        public decimal OpeningQuantity { get; set; }
        public decimal OpeningCost { get; set; }
    }

    public class ItemBackageBalanceVm
    {
        public int ItemId { get; set; }
        public decimal BackageQuantity { get; set; }
    }

    public class ItemPackageBalanceVM
    {
        public int ItemId { get; set; }
        public int PackageId { get; set; }
        public decimal Quantity { get; set; }
    }

    public class ItemTransactionVM
    {
        public int TransactionId { get; set; }
        public int ItemId { get; set; }
        public string TransactionType { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Reference { get; set; }
    }

    // ===== Item Price History View Models =====
    public class ItemPriceHistoryViewModel
    {
        public int ItemPriceHistoryId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal? OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public decimal? OldCost { get; set; }
        public decimal? NewCost { get; set; }
        public string PriceType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }

    // ===== Item Cost View Models =====
    public class ItemCostViewModel
    {
        public int ItemCostId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal? DirectCost { get; set; }
        public decimal? IndirectCost { get; set; }
        public decimal? TotalCost { get; set; }
        public decimal? CostWithoutVat { get; set; }
        public decimal? StandardCost { get; set; }
        public string CostingMethod { get; set; }
        public DateTime EffectiveDate { get; set; }
    }

    // ===== Item Flag View Models =====
    public class ItemFlagViewModel
    {
        public int ItemFlagId { get; set; }
        public int ItemId { get; set; }
        public int FlagId { get; set; }
        public string FlagName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ItemFlagsVm
    {
        public int ItemId { get; set; }
        public List<ItemFlagViewModel> Flags { get; set; }
    }

    public class ItemFlagDetailViewModel
    {
        public int ItemFlagDetailId { get; set; }
        public int ItemFlagDefId { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
        public int? DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class ItemFlagMasterViewModel
    {
        public int ItemFlagMasterId { get; set; }
        public int ItemFlagDefId { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }

    // ===== Item Active Ingredient View Models =====
    public class ItemActiveIngredientViewModel
    {
        public int ItemActiveIngredId { get; set; }
        public int ItemId { get; set; }
        public string IngredientNameArab { get; set; }
        public string IngredientNameEng { get; set; }
        public decimal? Concentration { get; set; }
        public string ConcentrationUnit { get; set; }
        public string ConcentrationFormat { get; set; }
        public int? DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
    }

    // ===== Item Discount View Models =====
    public class ItemDiscountViewModel
    {
        public int ItemDiscountId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
    }

    // ===== Item Package View Models =====
    public class ItemPackageViewModel
    {
        public int ItemPackageId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public decimal Quantity { get; set; }
    }

    // ===== Supplier Item Price View Models =====
    public class SupplierItemPriceViewModel
    {
        public int SupplierItemPriceId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Tax { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int MinOrderQuantity { get; set; }
        public string Currency { get; set; }
    }

    // ===== Item Purchase Order View Models =====
    public class ItemPoViewModel
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int MinimumOrderQuantity { get; set; }
    }

    // ===== Classification View Models =====
    public class MainItemViewModel
    {
        public int MainItemId { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SubItemViewModel
    {
        public int SubItemId { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ===== Report View Models =====
    public class ItemSheetVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public string InternalBarcode { get; set; }
        public string ExternalBarcode { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal CurrentCost { get; set; }
        public decimal Stock { get; set; }
    }

    public class ItemSheetPrintVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public string InternalBarcode { get; set; }
        public string ExternalBarcode { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal CurrentCost { get; set; }
        public decimal Stock { get; set; }
        public List<ItemTransactionVM> Transactions { get; set; }
    }

    // ===== Specialized View Models =====
    public class SellOrderRequestVm
    {
        public int ItemId { get; set; }
        public int? ClientId { get; set; }
        public decimal RequestedQuantity { get; set; }
        public decimal AvailableQuantity { get; set; }
        public decimal Price { get; set; }
    }

    public class TransferOrderRequestDto
    {
        public int ItemId { get; set; }
        public int FromBranchId { get; set; }
        public int ToBranchId { get; set; }
        public decimal Quantity { get; set; }
    }

    // ===== Alternative Sheet DTO =====
    public class AlternativeSheetDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int ActiveIngredientId { get; set; }
        public int MedicineFormId { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
    }

    // ===== Item Vms (from documentation) =====
    public class ItemVm
    {
        public int ItemId { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public int SectionId { get; set; }
        public int MainItemId { get; set; }
        public int SubItemId { get; set; }
        public int? VendorId { get; set; }
        public int? MedicineFormId { get; set; }
        public int? ScientificGroupId { get; set; }
        public int? HowToUseId { get; set; }
        public int? ImportTypeId { get; set; }
        public decimal? TotalCost { get; set; }
        public decimal? CustomerPrice { get; set; }
        public decimal? BasicPrice { get; set; }
        public decimal? CostWithoutVat { get; set; }
        public decimal? ProfitAmount { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? MainDiscount { get; set; }
        public bool NoVat { get; set; }
        public int SellMainPackageId { get; set; }
        public int? SellSubPackageId { get; set; }
        public int? SellSubPackageCount { get; set; }
        public int BuyMainPackageId { get; set; }
        public int? BuySubPackageId { get; set; }
        public int? BuySubPackageCount { get; set; }
        public int? PackageCount { get; set; }
    }

    public class ItemPoVm
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int MeasurementUnitId { get; set; }
        public decimal MinimumOrderQuantity { get; set; }
    }

    public class ItemDto
    {
        public int ItemId { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public decimal Discount { get; set; }
    }

    public class UpdateItemDto
    {
        public int ItemId { get; set; }
        public DateTime LastUpdateDate { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public decimal? Price { get; set; }
        public decimal? Cost { get; set; }
    }

    public class ItemDetailsDto
    {
        public int ItemId { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public string InternalBarcode { get; set; }
        public string ExternalBarcode { get; set; }
        public decimal? CurrentPrice { get; set; }
        public decimal? CurrentCost { get; set; }
        public decimal CurrentStock { get; set; }
        public List<ItemTransactionVM> Transactions { get; set; }
        public List<ItemFlagViewModel> Flags { get; set; }
        public List<ItemActiveIngredientViewModel> ActiveIngredients { get; set; }
    }

    public class SuccessMessageDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
