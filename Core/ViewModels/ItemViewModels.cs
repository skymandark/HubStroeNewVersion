using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.ItemViewModels
{
    // View Models
    public class ItemViewModel
    {
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public int? ParentItemId { get; set; }
        public bool IsParent { get; set; }
        public string MainUnitCode { get; set; }
        public string BaseUnitCode { get; set; }
        public string ExternalBarcode { get; set; }
        public string InternalBarcode { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public int SectionId { get; set; }
        public string SectionName { get; set; }
        public int MainItemId { get; set; }
        public string MainItemName { get; set; }
        public int SubItemId { get; set; }
        public string SubItemName { get; set; }
        public int? BrandId { get; set; }
        public string BrandName { get; set; }
        public int? ItemTypeId { get; set; }
        public string ItemTypeName { get; set; }
        public int BuyMainPackageId { get; set; }
        public string BuyMainPackageName { get; set; }
        public int? PackageCount { get; set; }
        public int? BuySubPackageCount { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; }
        public string Caution { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ItemUnitViewModel
    {
        public int ItemUnitId { get; set; }
        public int ItemId { get; set; }
        public string UnitCode { get; set; }
        public string UnitName { get; set; }
        public decimal ConversionToBase { get; set; }
        public int? ParentUnitId { get; set; }
        public bool IsDefaultForDisplay { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }

    public class ItemHierarchyViewModel
    {
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public List<ItemHierarchyViewModel> ChildItems { get; set; } = new List<ItemHierarchyViewModel>();
    }

    public class UnitConversionHistoryViewModel
    {
        public int ItemUnitHistoryId { get; set; }
        public int ItemId { get; set; }
        public string UnitCode { get; set; }
        public decimal OldConversionToBase { get; set; }
        public decimal NewConversionToBase { get; set; }
        public DateTime ChangedDate { get; set; }
        public string ChangedByUser { get; set; }
        public string Notes { get; set; }
    }

    // Create/Update DTOs
    public class CreateItemViewModel
    {
        // Basic Info
        public string ItemCode { get; set; }
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public string Description { get; set; }
        public string ItemName { get; set; }
        
        // Classifications
        public int? BranchId { get; set; }
        public int? SectionId { get; set; }
        public int? MainItemId { get; set; }
        public int? SubItemId { get; set; }
        public int? BrandId { get; set; }
        public int? ItemTypeId { get; set; }
        public int? ItemCategoryId { get; set; }
        public int? VendorId { get; set; }
        public int? MedicineFormId { get; set; }
        public int? ScientificGroupId { get; set; }
        public int? HowToUseId { get; set; }
        public int? ImportTypeId { get; set; }
        
        // Hierarchy
        public int? ParentItemId { get; set; }
        public bool IsParent { get; set; }
        
        // Packages & Units
        public int? SellMainPackageId { get; set; }
        public int? SellSubPackageId { get; set; }
        public int? SellSubPackageCount { get; set; }
        public int? BuyMainPackageId { get; set; }
        public int? BuySubPackageId { get; set; }
        public int? PackageCount { get; set; }
        public int? BuySubPackageCount { get; set; }
        public string MainUnitCode { get; set; }
        public string BaseUnitCode { get; set; }
        
        // Barcodes
        public string ExternalBarcode { get; set; }
        public string InternalBarcode { get; set; }
        
        // Pricing
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Cost { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? CustomerPrice { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? BasicPrice { get; set; }
        
        public bool NoVat { get; set; }
        
        // Trade Types
        public int? BuyTradeTypeId { get; set; }
        public int? SellTradeTypeId { get; set; }
        
        // Limits
        [Column(TypeName = "decimal(18,6)")]
        public decimal? SafeQuantity { get; set; }
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal? MaxQuantity { get; set; }
        
        [Column(TypeName = "decimal(18,6)")]
        public decimal? MinQuantity { get; set; }
        
        // Boolean Properties
        public bool IsActive { get; set; } = true;
        public bool IsNoStock { get; set; }
        public bool IsService { get; set; }
        public bool IsRawMaterial { get; set; }
        public bool IsFinishedGood { get; set; }
        public bool IsDiscontinued { get; set; }
        
        // Notes
        public string Notes { get; set; }
        public string Caution { get; set; }
        
        // System
        public string CreatedBy { get; set; }
    }

    public class UpdateItemViewModel
    {
        public string NameArab { get; set; }
        public string NameEng { get; set; }
        public int SectionId { get; set; }
        public int MainItemId { get; set; }
        public int SubItemId { get; set; }
        public int? BrandId { get; set; }
        public int? ItemTypeId { get; set; }
        public int BuyMainPackageId { get; set; }
        public int? PackageCount { get; set; }
        public int? BuySubPackageCount { get; set; }
        public string MainUnitCode { get; set; }
        public string BaseUnitCode { get; set; }
        public string ExternalBarcode { get; set; }
        public string InternalBarcode { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; }
        public string Caution { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class CreateItemUnitViewModel
    {
        public string UnitCode { get; set; }
        public string UnitName { get; set; }
        public decimal ConversionToBase { get; set; }
        public int? ParentUnitId { get; set; }
        public bool IsDefaultForDisplay { get; set; }
        public string CreatedBy { get; set; }
    }

    public class UpdateItemUnitViewModel
    {
        public string UnitName { get; set; }
        public decimal ConversionToBase { get; set; }
        public bool IsDefaultForDisplay { get; set; }
        public bool IsActive { get; set; }
        public string ModifiedBy { get; set; }
    }

    // Filters
    public class ItemFilterViewModel
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsParent { get; set; }
        public string Barcode { get; set; }
        public int? BranchId { get; set; }
    }
}
