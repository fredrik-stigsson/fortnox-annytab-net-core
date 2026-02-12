using System.Text.Json;
using System.Text.Json.Serialization;

namespace Annytab.Fortnox.Client.Models;

#region Accounts

public class AccountsRoot {

    public IList<Account>? Accounts { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class AccountRoot {
    
    public Account? Account { get; set; } = null;

} // End of the class

public class Account {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public bool? Active { get; set; } = null;
    public decimal? BalanceBroughtForward { get; set; } = null;
    public decimal? BalanceCarriedForward { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public string? CostCenterSettings { get; set; } = null;
    public string? Description { get; set; } = null;
    public int? Number { get; set; } = null;
    public string? Project { get; set; } = null;
    public string? ProjectSettings { get; set; } = null; // "ALLOWED", "MANDATORY", "NOTALLOWED"
    public int? SRU { get; set; } = null;
    public string? TransactionInformation { get; set; } = null;
    public string? TransactionInformationSettings { get; set; } = null; // "ALLOWED", "MANDATORY", "NOTALLOWED"
    public string? VATCode { get; set; } = null;
    public int? Year { get; set; } = null;
    public string? QuantitySettings { get; set; } = null; // "ALLOWED", "MANDATORY", "NOTALLOWED"
    public string? QuantityUnit { get; set; } = null;
    public IList<OpeningQuantity>? OpeningQuantities { get; set; } = null;

} // End of the class

#endregion

#region Articles

public class ArticlesRoot {

    public IList<Article>? Articles { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class ArticleRoot {

    public Article? Article { get; set; } = null;

} // End of the class

public class Article {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public bool? Active { get; set; } = null;
    public string? ArticleNumber { get; set; } = null;
    public bool? Bulky { get; set; } = null;
    public int? ConstructionAccount { get; set; } = null;
    public int? Depth { get; set; } = null; // millimeters
    public string? Description { get; set; } = null;
    public decimal? DisposableQuantity { get; set; } = null;
    public string? EAN { get; set; } = null;
    public int? EUAccount { get; set; } = null;
    public int? EUVATAccount { get; set; } = null;
    public int? ExportAccount { get; set; } = null;
    public int? Height { get; set; } = null; // millimeters
    public bool? Housework { get; set; } = null;
    public string? HouseworkType { get; set; } = null;
    public string? Manufacturer { get; set; } = null;
    public string? ManufacturerArticleNumber { get; set; } = null;
    public string? Note { get; set; } = null;
    public int? PurchaseAccount { get; set; } = null;
    public decimal? PurchasePrice { get; set; } = null;
    public decimal? QuantityInStock { get; set; } = null;
    public decimal? ReservedQuantity { get; set; } = null;
    public int? SalesAccount { get; set; } = null;
    public decimal? SalesPrice { get; set; } = null;
    public bool? StockGoods { get; set; } = null;
    public string? StockPlace { get; set; } = null;
    public decimal? StockValue { get; set; } = null;
    public decimal? StockWarning { get; set; } = null;
    public string? SupplierName { get; set; } = null;
    public string? SupplierNumber { get; set; } = null;
    public string? Type { get; set; } = null; // STOCK, SERVICE
    public string? Unit { get; set; } = null;
    public decimal? VAT { get; set; } = null; // Percent
    public bool? WebshopArticle { get; set; } = null;
    public int? Weight { get; set; } = null; // gram
    public int? Width { get; set; } = null; // millimeters
    public bool? Expired { get; set; } = null;
    public string? CostCalculationMethod { get; set; } = null; // MANUAL, LAST_RELEASED_INBOUND
    public int? StockAccount { get; set; } = null;
    public int? StockChangeAccount { get; set; } = null;
    public decimal? DirectCost { get; set; } = null;
    public decimal? FreightCost { get; set; } = null;
    public decimal? OtherCost { get; set; } = null;
    public string? DefaultStockPoint { get; set; } = null;
    public string? DefaultStockLocation { get; set; } = null;

} // End of the class

#endregion

#region Currencies

public class CurrenciesRoot {

    public IList<Currency>? Currencies { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class CurrencyRoot {

    public Currency? Currency { get; set; } = null;

} // End of the class

public class Currency {

    [JsonPropertyName("currency")]
    public string? Code { get; set; } = null;
    [JsonPropertyName("rate")]
    public decimal? Rate { get; set; } = null;
    [JsonPropertyName("unit")]
    public int? Unit { get; set; } = null;

} // End of the class

#endregion

#region Customers

public class CustomersRoot {

    public IList<Customer>? Customers { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class CustomerRoot {

    public Customer? Customer { get; set; } = null;

} // End of the class

public class Customer {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public bool? Active { get; set; } = null;
    public string? Address1 { get; set; } = null;
    public string? Address2 { get; set; } = null;
    public string? City { get; set; } = null;
    public string? Country { get; set; } = null;
    public string? Comments { get; set; } = null;
    public string? Currency { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public string? CountryCode { get; set; } = null;
    public string? CustomerNumber { get; set; } = null;
    public DefaultDeliveryTypes? DefaultDeliveryTypes { get; set; } = null;
    public DefaultTemplates? DefaultTemplates { get; set; } = null;
    public string? DeliveryAddress1 { get; set; } = null;
    public string? DeliveryAddress2 { get; set; } = null;
    public string? DeliveryCity { get; set; } = null;
    public string? DeliveryCountry { get; set; } = null;
    public string? DeliveryCountryCode { get; set; } = null;
    public string? DeliveryFax { get; set; } = null;
    public string? DeliveryName { get; set; } = null;
    public string? DeliveryPhone1 { get; set; } = null;
    public string? DeliveryPhone2 { get; set; } = null;
    public string? DeliveryZipCode { get; set; } = null;
    public string? Email { get; set; } = null;
    public string? EmailInvoice { get; set; } = null;
    public string? EmailInvoiceBCC { get; set; } = null;
    public string? EmailInvoiceCC { get; set; } = null;
    public string? EmailOffer { get; set; } = null;
    public string? EmailOfferBCC { get; set; } = null;
    public string? EmailOfferCC { get; set; } = null;
    public string? EmailOrder { get; set; } = null;
    public string? EmailOrderBCC { get; set; } = null;
    public string? EmailOrderCC { get; set; } = null;
    public string? ExternalReference { get; set; } = null;
    public string? Fax { get; set; } = null;
    public string? GLN { get; set; } = null;
    public string? GLNDelivery { get; set; } = null;
    public decimal? InvoiceAdministrationFee { get; set; } = null;
    public decimal? InvoiceDiscount { get; set; } = null;
    public decimal? InvoiceFreight { get; set; } = null;
    public string? InvoiceRemark { get; set; } = null;
    public string? Name { get; set; } = null;
    public string? OrganisationNumber { get; set; } = null;
    public string? OurReference { get; set; } = null;
    public string? Phone1 { get; set; } = null;
    public string? Phone2 { get; set; } = null;
    public string? PriceList { get; set; } = null;
    public string? Project { get; set; } = null;
    public int? SalesAccount { get; set; } = null; // string
    public bool? ShowPriceVATIncluded { get; set; } = null;
    public string? TermsOfDelivery { get; set; } = null;
    public string? TermsOfPayment { get; set; } = null;
    public string? Type { get; set; } = null; // PRIVATE, COMPANY
    public string? VATNumber { get; set; } = null;
    public string? VATType { get; set; } = null; // SEVAT, SEREVERSEDVAT, EUREVERSEDVAT, EUVAT, EXPORT
    public string? VisitingAddress { get; set; } = null;
    public string? VisitingCity { get; set; } = null;
    public string? VisitingCountry { get; set; } = null;
    public string? VisitingCountryCode { get; set; } = null;
    public string? VisitingZipCode { get; set; } = null;
    public string? WWW { get; set; } = null;
    public string? WayOfDelivery { get; set; } = null;
    public string? YourReference { get; set; } = null;
    public string? ZipCode { get; set; } = null;

} // End of the class

#endregion

#region Suppliers

public class SuppliersRoot {

    public IList<Supplier>? Suppliers { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class SupplierRoot {

    public Supplier? Supplier { get; set; } = null;

} // End of the class

public class Supplier {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public bool? Active { get; set; } = null;
    public string? Address1 { get; set; } = null;
    public string? Address2 { get; set; } = null;
    public string? Bank { get; set; } = null;
    public string? BankAccountNumber { get; set; } = null;
    public string? BG { get; set; } = null;
    public string? BIC { get; set; } = null;
    public string? BranchCode { get; set; } = null;
    public string? City { get; set; } = null;
    public string? ClearingNumber { get; set; } = null;
    public string? Comments { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public string? Country { get; set; } = null;
    public string? CountryCode { get; set; } = null;
    public string? Currency { get; set; } = null;
    public bool? DisablePaymentFile { get; set; } = null;
    public string? Email { get; set; } = null;
    public string? Fax { get; set; } = null;
    public string? IBAN { get; set; } = null;
    public string? Name { get; set; } = null;
    public string? OrganisationNumber { get; set; } = null;
    public string? OurReference { get; set; } = null;
    public string? OurCustomerNumber { get; set; } = null;
    public string? PG { get; set; } = null;
    public string? Phone1 { get; set; } = null;
    public string? Phone2 { get; set; } = null;
    public int? PreDefinedAccount { get; set; } = null; // string
    public string? Project { get; set; } = null;
    public string? SupplierNumber { get; set; } = null;
    public string? TermsOfPayment { get; set; } = null;
    public string? VATNumber { get; set; } = null;
    public string? VATType { get; set; } = null; // 25, 12, 6, 0, REVERSE, NORMAL, UIF
    public string? VisitingAddress { get; set; } = null;
    public string? VisitingCity { get; set; } = null;
    public string? VisitingCountry { get; set; } = null;
    public string? VisitingCountryCode { get; set; } = null;
    public string? VisitingZipCode { get; set; } = null;
    public string? WorkPlace { get; set; } = null;
    public string? WWW { get; set; } = null;
    public string? YourReference { get; set; } = null;
    public string? ZipCode { get; set; } = null;

} // End of the class

#endregion

#region Orders

public class OrdersRoot {

    public IList<Order>? Orders { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

// This is the root class for order
public class OrderRoot {

    public Order? Order { get; set; } = null;

} // End of the class

// This class represents an order
public class Order {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    [JsonPropertyName("@urlTaxReductionList")]
    public string? UrlTaxReductionList { get; set; } = null;
    public decimal? AdministrationFee { get; set; } = null;
    public decimal? AdministrationFeeVAT { get; set; } = null;
    public string? Address1 { get; set; } = null;
    public string? Address2 { get; set; } = null;
    public decimal? BasisTaxReduction { get; set; } = null;
    public bool? Cancelled { get; set; } = null;
    public string? City { get; set; } = null;
    public string? Comments { get; set; } = null;
    public decimal? ContributionPercent { get; set; } = null;
    public decimal? ContributionValue { get; set; } = null;
    public bool? CopyRemarks { get; set; } = null;
    public string? Country { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public string? Currency { get; set; } = null;
    public decimal? CurrencyRate { get; set; } = null;
    public decimal? CurrencyUnit { get; set; } = null;
    public string? CustomerName { get; set; } = null;
    public string? CustomerNumber { get; set; } = null;
    public string? DeliveryAddress1 { get; set; } = null;
    public string? DeliveryAddress2 { get; set; } = null;
    public string? DeliveryCity { get; set; } = null;
    public string? DeliveryCountry { get; set; } = null;
    public string? DeliveryDate { get; set; } = null; //DateTime
    public string? DeliveryName { get; set; } = null;
    public string? DeliveryZipCode { get; set; } = null;
    public string? DocumentNumber { get; set; } = null;
    public EmailInformation? EmailInformation { get; set; } = null;
    public string? ExternalInvoiceReference1 { get; set; } = null;
    public string? ExternalInvoiceReference2 { get; set; } = null;
    public decimal? Freight { get; set; } = null;
    public decimal? FreightVAT { get; set; } = null;
    public decimal? Gross { get; set; } = null;
    public bool? HouseWork { get; set; } = null;
    public string? InvoiceReference { get; set; } = null;
    public decimal? Net { get; set; } = null;
    public bool? NotCompleted { get; set; } = null;
    public string? OrderDate { get; set; } = null; // DateTime
    public int? OfferReference { get; set; } = null;
    public IList<OrderRow>? OrderRows { get; set; } = null;
    public string? OrderType { get; set; } = null; // Order, Backorder
    public string? OrganisationNumber { get; set; } = null;
    public string? OurReference { get; set; } = null;
    public string? Phone1 { get; set; } = null;
    public string? Phone2 { get; set; } = null;
    public string? PriceList { get; set; } = null;
    public string? PrintTemplate { get; set; } = null;
    public string? Project { get; set; } = null;
    public string? Remarks { get; set; } = null;
    public decimal? RoundOff { get; set; } = null;
    public bool? Sent { get; set; } = null;
    public decimal? TaxReduction { get; set; } = null;
    public string? TaxReductionType { get; set; } = null; // rot, rut, green, none
    public string? TermsOfDelivery { get; set; } = null;
    public string? TermsOfPayment { get; set; } = null;
    public decimal? Total { get; set; } = null;
    public decimal? TotalVAT { get; set; } = null;
    public bool? VATIncluded { get; set; } = null;
    public string? WayOfDelivery { get; set; } = null;
    public string? YourReference { get; set; } = null;
    public string? YourOrderNumber { get; set; } = null;
    public string? ZipCode { get; set; } = null;
    public string? StockPointCode { get; set; } = null;
    public string? StockPointId { get; set; } = null;
    public bool? WarehouseReady { get; set; } = null;
    public string? OutboundDate { get; set; } = null; // DateTime
    public string? DeliveryState { get; set; } = null; // delivery, registration, reservation
    public IList<Label>? Labels { get; set; } = null;
    public string? Language { get; set; } = null; // SV, EN
    public int? TimeBasisReference { get; set; } = null;
    public decimal? TotalToPay { get; set; } = null;
        
} // End of the class

public class OrderRow {

    public int? AccountNumber { get; set; } = null;
    public string? ArticleNumber { get; set; } = null;
    public decimal? ContributionPercent { get; set; } = null;
    public decimal? ContributionValue { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public decimal? DeliveredQuantity { get; set; } = null;
    public string? Description { get; set; } = null;
    public decimal? Discount { get; set; } = null;
    public string? DiscountType { get; set; } = null; // AMOUNT, PERCENT
    public bool? HouseWork { get; set; } = null;
    public int? HouseWorkHoursToReport { get; set; } = null;
    public string? HouseWorkType { get; set; } = null;
    public decimal? OrderedQuantity { get; set; } = null;
    public decimal? Price { get; set; } = null;
    public string? Project { get; set; } = null;
    public decimal? Total { get; set; } = null;
    public string? Unit { get; set; } = null;
    public decimal? VAT { get; set; } = null;
    public int? RowId { get; set; } = null;
    public string? StockPointCode { get; set; } = null;
    public string? StockPointId { get; set; } = null;
    public decimal? ReservedQuantity { get; set; } = null;

} // End of the class

#endregion

#region Invoices

public class InvoicesRoot {

    public IList<Invoice>? Invoices { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class InvoiceRoot {

    public Invoice? Invoice { get; set; } = null;

} // End of the class

public class Invoice {

    [JsonPropertyName("@url")]
    public string? Url { get; set; }  = null;
    [JsonPropertyName("@urlTaxReductionList")]
    public string? UrlTaxReductionList { get; set; }  = null;
    public string? AccountingMethod { get; set; } = null;// ACCRUAL, CASH
    public decimal? AdministrationFee { get; set; } = null;
    public decimal? AdministrationFeeVAT { get; set; } = null;
    public string? Address1 { get; set; } = null;
    public string? Address2 { get; set; } = null;
    public decimal? Balance { get; set; } = null;
    public decimal? BasisTaxReduction { get; set; } = null;
    public bool? Booked { get; set; } = null;
    public bool? Cancelled { get; set; } = null;
    public string? Credit { get; set; } = null;
    public int? CreditInvoiceReference { get; set; } = null;
    public string? City { get; set; } = null;
    public string? Comments { get; set; } = null;
    public int? ContractReference { get; set; } = null;
    public decimal? ContributionPercent { get; set; } = null;
    public decimal? ContributionValue { get; set; } = null;
    public string? Country { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public string? Currency { get; set; } = null;
    public decimal? CurrencyRate { get; set; } = null;
    public decimal? CurrencyUnit { get; set; } = null;
    public string? CustomerName { get; set; } = null;
    public string? CustomerNumber { get; set; } = null;
    public string? DeliveryAddress1 { get; set; } = null;
    public string? DeliveryAddress2 { get; set; } = null;
    public string? DeliveryCity { get; set; } = null;
    public string? DeliveryCountry { get; set; } = null;
    public string? DeliveryDate { get; set; } = null; // DateTime
    public string? DeliveryName { get; set; } = null;
    public string? DeliveryZipCode { get; set; } = null;
    public string? DocumentNumber { get; set; } = null;
    public string? DueDate { get; set; } = null; // DateTime
    public EDIInformation? EDIInformation { get; set; } = null;
    public EmailInformation? EmailInformation { get; set; } = null;
    public bool? EUQuarterlyReport { get; set; } = null;
    public string? ExternalInvoiceReference1 { get; set; } = null;
    public string? ExternalInvoiceReference2 { get; set; } = null;
    public string? FinalPayDate { get; set; } = null; // DateTime
    public decimal? Freight { get; set; } = null;
    public decimal? FreightVAT { get; set; } = null;
    public decimal? Gross { get; set; } = null;
    public bool? HouseWork { get; set; } = null;
    public string? InvoiceDate { get; set; } = null; // DateTime
    public string? InvoicePeriodStart { get; set; } = null; // DateTime
    public string? InvoicePeriodEnd { get; set; } = null; // DateTime
    public int? InvoiceReference { get; set; } = null;
    public IList<InvoiceRow>? InvoiceRows { get; set; } = null;
    public string? InvoiceType { get; set; } = null; // INVOICE, AGREEMENTINVOICE, INTRESTINVOICE, SUMMARYINVOICE, CASHINVOICE
    public IList<Label>? Labels { get; set; } = null;
    public string? Language { get; set; } = null; // SV, EN
    public string? LastRemindDate { get; set; } = null; // DateTime
    public decimal? Net { get; set; } = null;
    public bool? NotCompleted { get; set; } = null;
    public bool? NoxFinans { get; set; } = null;
    public string? OCR { get; set; } = null;
    public int? OfferReference { get; set; } = null;
    public int? OrderReference { get; set; } = null;
    public string? OrganisationNumber { get; set; } = null;
    public string? OurReference { get; set; } = null;
    public string? PaymentWay { get; set; } = null; // CASH, CARD, AG
    public string? Phone1 { get; set; } = null;
    public string? Phone2 { get; set; } = null;
    public string? PriceList { get; set; } = null;
    public string? PrintTemplate { get; set; } = null;
    public string? Project { get; set; } = null;
    public string? Remarks { get; set; } = null;
    public int? Reminders { get; set; } = null;
    public decimal? RoundOff { get; set; } = null;
    public bool? Sent { get; set; } = null;
    public decimal? TaxReduction { get; set; } = null;
    public string? TaxReductionType { get; set; } = null;
    public string? TermsOfDelivery { get; set; } = null;
    public string? TermsOfPayment { get; set; } = null;
    public decimal? Total { get; set; } = null;
    public decimal? TotalVAT { get; set; } = null;
    public bool? VATIncluded { get; set; } = null;
    public int? VoucherNumber { get; set; } = null;
    public string? VoucherSeries { get; set; } = null;
    public int? VoucherYear { get; set; } = null;
    public string? WayOfDelivery { get; set; } = null;
    public string? YourOrderNumber { get; set; } = null;
    public string? YourReference { get; set; } = null;
    public string? ZipCode { get; set; } = null;
    public bool? WarehouseReady { get; set; } = null;
    public string? OutboundDate { get; set; } = null; // DateTime
    public decimal? TotalToPay { get; set; } = null;
    public string? InvoicePeriodReference { get; set; } = null;
    public int? TimeBasisReference { get; set; } = null;

} // End of the class

public class InvoiceRow {

    public int? AccountNumber { get; set; } = null;
    public string? ArticleNumber { get; set; } = null;
    public decimal? ContributionPercent { get; set; } = null;
    public decimal? ContributionValue { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public decimal? DeliveredQuantity { get; set; } = null;
    public string? Description { get; set; } = null;
    public decimal? Discount { get; set; } = null;
    public string? DiscountType { get; set; } = null; // AMOUNT, PERCENT
    public bool? HouseWork { get; set; } = null;
    public int? HouseWorkHoursToReport { get; set; } = null;
    public string? HouseWorkType { get; set; } = null;
    public decimal? Price { get; set; } = null;
    public decimal? PriceExcludingVAT { get; set; } = null;
    public string? Project { get; set; } = null;
    public decimal? Total { get; set; } = null;
    public decimal? TotalExcludingVAT { get; set; } = null;
    public string? Unit { get; set; } = null;
    public decimal? VAT { get; set; } = null;
    public int? RowId { get; set; } = null;
    public string? StockPointCode { get; set; } = null;

} // End of the class

#endregion

#region Invoice Payments

public class InvoicePaymentsRoot {

    public IList<InvoicePayment>? InvoicePayments { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class InvoicePaymentRoot {

    public InvoicePayment? InvoicePayment { get; set; } = null;

} // End of the class

public class InvoicePayment {

    [JsonPropertyName("@url")]
    public string? Url { get; set; }  = null;
    public decimal? Amount { get; set; }  = null;
    public decimal? AmountCurrency { get; set; }  = null;
    public bool? Booked { get; set; } = null;
    public string? Currency { get; set; } = null;
    public decimal? CurrencyRate { get; set; } = null;
    public decimal? CurrencyUnit { get; set; } = null;
    public string? ExternalInvoiceReference1 { get; set; } = null;
    public string? ExternalInvoiceReference2 { get; set; } = null;
    public string? InvoiceCustomerName { get; set; } = null;
    public string? InvoiceCustomerNumber { get; set; } = null;
    public int? InvoiceNumber { get; set; } = null;
    public string? InvoiceDueDate { get; set; } = null; // DateTime
    public string? InvoiceOCR { get; set; } = null;
    public decimal? InvoiceTotal { get; set; } = null;
    public string? ModeOfPayment { get; set; } = null;
    public int? ModeOfPaymentAccount { get; set; } = null;
    public int? Number { get; set; } = null;
    public string? PaymentDate { get; set; } = null;
    public int? VoucherNumber { get; set; } = null;
    public string? VoucherSeries { get; set; } = null;
    public int? VoucherYear { get; set; } = null;
    public string? Source { get; set; } = null;
    public IList<WriteOff>? WriteOffs { get; set; } = null;

} // End of the class

#endregion

#region Terms Of Deliveries

public class TermsOfDeliveriesRoot {

    public IList<TermsOfDelivery>? TermsOfDeliveries { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class TermsOfDeliveryRoot {

    public TermsOfDelivery? TermsOfDelivery { get; set; } = null;

} // End of the class

public class TermsOfDelivery {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public string? Code { get; set; } = null;
    public string? Description { get; set; } = null;
    public string? DescriptionEnglish { get; set; } = null;

} // End of the class

#endregion

#region Terms Of Payments

public class TermsOfPaymentsRoot {

    public IList<TermsOfPayment>? TermsOfPayments { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class TermsOfPaymentRoot {

    public TermsOfPayment? TermsOfPayment { get; set; } = null;

} // End of the class

public class TermsOfPayment {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public string? Code { get; set; } = null;
    public string? Description { get; set; } = null;

} // End of the class

#endregion

#region Way Of Deliveries

public class WayOfDeliveriesRoot {

    public IList<WayOfDelivery>? WayOfDeliveries { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class WayOfDeliveryRoot {

    public WayOfDelivery? WayOfDelivery { get; set; } = null;

} // End of the class

public class WayOfDelivery {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public string? Code { get; set; } = null;
    public string? Description { get; set; } = null;
    public string? DescriptionEnglish { get; set; } = null;

} // End of the class

#endregion

#region Mode Of Payments

public class ModesOfPaymentsRoot {

    public IList<ModeOfPayment>? ModesOfPayments { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class ModeOfPaymentRoot {

    public ModeOfPayment? ModeOfPayment { get; set; } = null;

} // End of the class

public class ModeOfPayment {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public string? Code { get; set; } = null;
    public string? Description { get; set; } = null;
    public int? AccountNumber { get; set; } = null;

} // End of the class

#endregion

#region Prices

public class PricesRoot {

    public IList<Price>? Prices { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class PriceRoot {

    public Price? Price { get; set; } = null;

} // End of the class

public class Price {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public string? ArticleNumber { get; set; } = null;
    public string? Date { get; set; } = null; // DateTime
    public decimal? FromQuantity { get; set; } = null;
    public decimal? Percent { get; set; } = null;
    [JsonPropertyName("Price")]
    public decimal? Amount { get; set; } = null;
    public string? PriceList { get; set; } = null;

} // End of the class

#endregion

#region Price Lists

// This is the root class for price lists
public class PriceListsRoot {

    public IList<PriceList>? PriceLists { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class PriceListRoot {

    public PriceList? PriceList { get; set; } = null;

} // End of the class

public class PriceList {

    [JsonPropertyName("@url")]
    public string? Url { get; set; } = null;
    public string? Code { get; set; } = null;
    public string? Description { get; set; } = null;
    public string? Comments { get; set; } = null;
    public bool? PreSelected { get; set; } = null;

} // End of the class

#endregion

#region Units

public class UnitsRoot {

    public IList<Unit>? Units { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class UnitRoot {

    public Unit? Unit { get; set; } = null;

} // End of the class

public class Unit {

    [JsonPropertyName("@url")]
    public string? Url { get; set; }
    public string? Code { get; set; }
    public string? Description { get; set; }
    public string? CodeEnglish { get; set; }

} // End of the class

#endregion

#region Labels

public class LabelsRoot {

    public IList<Label>? Labels { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class LabelRoot {

    public Label? Label { get; set; } = null;

} // End of the class

public class Label {

    public int? Id { get; set; } = null;
    public string? Description { get; set; } = null;

} // End of the class

#endregion

#region Print Templates

public class PrintTemplatesRoot {

    public IList<PrintTemplate>? PrintTemplates { get; set; } = null;
    public MetaInformation? MetaInformation { get; set; } = null;

} // End of the class

public class PrintTemplateRoot {

    public PrintTemplate? PrintTemplate { get; set; } = null;

} // End of the class

public class PrintTemplate {

    public string? Template { get; set; } = null;
    public string? Name { get; set; } = null;

} // End of the class

#endregion

#region Shared

public class EmailInformation {

    public string? EmailAddressFrom { get; set; } = null;
    public string? EmailAddressTo { get; set; } = null;
    public string? EmailAddressCC { get; set; } = null;
    public string? EmailAddressBCC { get; set; } = null;
    public string? EmailSubject { get; set; } = null;
    public string? EmailBody { get; set; } = null;

} // End of the class

public class EDIInformation {

    public string? EDIGlobalLocationNumber { get; set; } = null;
    public string? EDIGlobalLocationNumberDelivery { get; set; } = null;
    public string? EDIInvoiceExtra1 { get; set; } = null;
    public string? EDIInvoiceExtra2 { get; set; } = null;
    public string? EDIOurElectronicReference { get; set; } = null;
    public string? EDIYourElectronicReference { get; set; } = null;

} // End of the class

public class DefaultDeliveryTypes {

    // PRINT, EMAIL, PRINTSERVICE, ELECTRONICINVOICE
    public string? Invoice { get; set; } = "PRINT";
    public string? Order { get; set; } = "PRINT";
    public string? Offer { get; set; } = "PRINT";

} // End of the class

public class DefaultTemplates {

    public string? CashInvoice { get; set; } = "DEFAULTTEMPLATE";
    public string? Invoice { get; set; } = "DEFAULTTEMPLATE";
    public string? Offer { get; set; } = "DEFAULTTEMPLATE";
    public string? Order { get; set; } = "DEFAULTTEMPLATE";

} // End of the class

public class OpeningQuantity {

    public string? Project { get; set; } = null;
    public decimal? Balance { get; set; } = null;

} // End of the class

public class WriteOff {

    public decimal? Amount { get; set; } = null;
    public int? AccountNumber { get; set; } = null;
    public string? CostCenter { get; set; } = null;
    public string? Currency { get; set; } = null;
    public string? Description { get; set; } = null;
    public string? TransactionInformation { get; set; } = null;
    public string? Project { get; set; } = null;

} // End of the class

public class MetaInformation {

    [JsonPropertyName("@CurrentPage")]
    public Int32? CurrentPage { get; set; } = null;
    [JsonPropertyName("@TotalPages")]
    public Int32? TotalPages { get; set; } = null;
    [JsonPropertyName("@TotalResources")]
    public Int32? TotalResources { get; set; } = null;

} // End of the class

#endregion




