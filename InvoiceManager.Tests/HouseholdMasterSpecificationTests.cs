using InvoiceManager.Models.Entities;
using InvoiceManager.Services.Household.Engines;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace InvoiceManager.Tests
{
    public class HouseholdMasterSpecificationTests
    {
        private readonly HouseholdVATEngine _vatEngine = new();
        private readonly HouseholdPITEngine _pitEngine = new();
        private readonly HouseholdTaxClassificationEngine _classificationEngine = new();
        private readonly HouseholdRevenueEngine _revenueEngine = new();
        private readonly HouseholdExpenseEngine _expenseEngine = new();
        private readonly HouseholdInventoryEngine _inventoryEngine = new();
        private readonly HouseholdAccountingEngine _accountingEngine = new();
        private readonly HouseholdTaxSubmissionEngine _submissionEngine = new();

        private Dictionary<string, decimal> GetSampleVatRates() => new()
        {
            { "PP_HANGHOA", 1.0m },
            { "DICHVU_XAYDUNG_KHONGBAOTHAU", 5.0m },
            { "SANXUAT_VANTAI_BAOTHAU", 3.0m },
            { "CHOTHUETAISAN_DAILY", 5.0m },
            { "THONGTINSO", 5.0m },
            { "HOATDONGKHAC", 2.0m }
        };

        private Dictionary<string, decimal> GetSamplePitRates() => new()
        {
            { "PP_HANGHOA", 0.5m },
            { "DICHVU_XAYDUNG_KHONGBAOTHAU", 2.0m },
            { "SANXUAT_VANTAI_BAOTHAU", 1.5m },
            { "CHOTHUETAISAN_DAILY", 5.0m },
            { "THONGTINSO", 5.0m },
            { "HOATDONGKHAC", 1.0m }
        };

        #region 1. BOUNDARY TESTS (Chính xác đến 1 đồng: 500tr, 3 tỷ, 50 tỷ)

        [Fact]
        public void BoundaryTest_499999999_IsExemptNhom1()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 499999999m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom1", res.RecommendedGroup);
            Assert.True(res.IsExempt);
        }

        [Fact]
        public void BoundaryTest_500000000_IsExemptNhom1()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 500000000m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom1", res.RecommendedGroup);
            Assert.True(res.IsExempt);
        }

        [Fact]
        public void BoundaryTest_500000001_IsNhom2()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 500000001m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom2", res.RecommendedGroup);
            Assert.False(res.IsExempt);
        }

        [Fact]
        public void BoundaryTest_2999999999_IsNhom2()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 2999999999m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom2", res.RecommendedGroup);
        }

        [Fact]
        public void BoundaryTest_3000000000_IsNhom2()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 3000000000m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom2", res.RecommendedGroup);
        }

        [Fact]
        public void BoundaryTest_3000000001_IsNhom3_17Percent()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 3000000001m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom3", res.RecommendedGroup);
            Assert.Equal(17m, res.ApplicablePitRate);
        }

        [Fact]
        public void BoundaryTest_49999999999_IsNhom3_17Percent()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 49999999999m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom3", res.RecommendedGroup);
            Assert.Equal(17m, res.ApplicablePitRate);
        }

        [Fact]
        public void BoundaryTest_50000000000_IsNhom3_17Percent()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 50000000000m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom3", res.RecommendedGroup);
            Assert.Equal(17m, res.ApplicablePitRate);
        }

        [Fact]
        public void BoundaryTest_50000000001_IsNhom4_20Percent()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 50000000001m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal("Nhom4", res.RecommendedGroup);
            Assert.Equal(20m, res.ApplicablePitRate);
        }

        [Fact]
        public void BoundaryTest_NewlyEstablished_ProratesThresholdAccurately()
        {
            // Bắt đầu từ 01/07/2026 -> 6 tháng hoạt động -> Ngưỡng miễn thuế = 500tr * 6 / 12 = 250tr
            var profile = new HouseholdBusinessProfile
            {
                DeductionThresholdAnnual = 500000000m,
                BusinessStartDate = new DateTime(2026, 7, 1)
            };

            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 250000000m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal(250000000m, res.AdjustedExemptionThreshold);
            Assert.True(res.IsExempt);
        }

        [Fact]
        public void BoundaryTest_NewlyEstablished_ExceedingProratedThreshold_BecomesTaxable()
        {
            var profile = new HouseholdBusinessProfile
            {
                DeductionThresholdAnnual = 500000000m,
                BusinessStartDate = new DateTime(2026, 7, 1)
            };

            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TaxableRevenue = 250000001m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.False(res.IsExempt);
            Assert.Equal("Nhom2", res.RecommendedGroup);
        }

        #endregion

        #region 2. MULTI-LOCATION TESTS (Tổng hợp toàn bộ hộ, không lấy 1 cửa hàng đại diện)

        [Fact]
        public void MultiLocation_IndividualStoresUnderThreshold_CombinedExceedsThreshold()
        {
            var profile = new HouseholdBusinessProfile { DeductionThresholdAnnual = 500000000m };
            // Cửa hàng 1: 200tr, Cửa hàng 2: 200tr, Kho bán sỉ: 200tr -> Tổng: 600tr > 500tr
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { LocationId = 1, TaxableRevenue = 200000000m },
                new() { LocationId = 2, TaxableRevenue = 200000000m },
                new() { LocationId = 3, TaxableRevenue = 200000000m }
            };

            var res = _classificationEngine.ClassifyHousehold(profile, revs, new DateTime(2026, 1, 1));
            Assert.Equal(600000000m, res.TotalAnnualRevenue);
            Assert.Equal("Nhom2", res.RecommendedGroup);
            Assert.False(res.IsExempt);
        }

        [Fact]
        public void MultiLocation_SummarizeRevenues_TracksByLocationCorrectly()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { LocationId = 10, GrossRevenue = 150000000m, TaxableRevenue = 150000000m },
                new() { LocationId = 10, GrossRevenue = 50000000m, TaxableRevenue = 50000000m },
                new() { LocationId = 20, GrossRevenue = 300000000m, TaxableRevenue = 300000000m }
            };

            var summary = _revenueEngine.SummarizeRevenues(revs);
            Assert.Equal(500000000m, summary.TotalTaxableRevenue);
            Assert.Equal(200000000m, summary.RevenueByLocation["Loc_10"]);
            Assert.Equal(300000000m, summary.RevenueByLocation["Loc_20"]);
        }

        #endregion

        #region 3. ANTI-DUPLICATE 2-LAYER TESTS (Chống trùng lặp 2 lớp)

        [Fact]
        public void AntiDuplicate_Layer1_BankCreditAlreadyInvoiced_IsNotCountedTwice()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                // Hóa đơn GTGT chính thức
                new()
                {
                    DocumentType = "Invoice",
                    DocumentNo = "00001234",
                    GrossRevenue = 50000000m,
                    TaxableRevenue = 50000000m,
                    IsFromInvoice = true
                },
                // Báo có ngân hàng cho hóa đơn trên (đã gắn cờ đối soát IsFromInvoice = true)
                new()
                {
                    DocumentType = "BankStatement",
                    DocumentNo = "FT26099112",
                    GrossRevenue = 50000000m,
                    TaxableRevenue = 50000000m,
                    IsFromInvoice = true
                }
            };

            var summary = _revenueEngine.SummarizeRevenues(revs);
            Assert.Equal(100000000m, summary.InvoicedRevenue);
            Assert.Equal(0m, summary.NonInvoicedRevenue);
        }

        [Fact]
        public void AntiDuplicate_Layer2_DeduplicationHash_IsConsistentAndUnique()
        {
            int profileId = 1;
            DateTime date = new(2026, 3, 15);
            string docNo = "HD-998877";
            decimal amount = 12500000m;
            string channel = "POS";

            string hash1 = _revenueEngine.GenerateDeduplicationHash(profileId, date, docNo, amount, channel);
            string hash2 = _revenueEngine.GenerateDeduplicationHash(profileId, date, " hd-998877 ", amount, "pos");

            Assert.Equal(hash1, hash2);
            Assert.Equal(64, hash1.Length);
        }

        [Fact]
        public void AntiDuplicate_Layer2_DuplicateHash_IsDetected()
        {
            var existing = new List<HouseholdRevenueEntry>
            {
                new() { HouseholdProfileId = 1, DeduplicationHash = "hash_abc_123" }
            };

            var candidate = new HouseholdRevenueEntry
            {
                HouseholdProfileId = 1,
                DeduplicationHash = "hash_abc_123"
            };

            bool isDup = _revenueEngine.IsDuplicateEntry(candidate, existing);
            Assert.True(isDup);
        }

        [Fact]
        public void AntiDuplicate_Layer2_DifferentTransactions_AreNotConsideredDuplicate()
        {
            var existing = new List<HouseholdRevenueEntry>
            {
                new()
                {
                    HouseholdProfileId = 1,
                    TransactionDate = new DateTime(2026, 5, 1),
                    DocumentNo = "HD01",
                    GrossRevenue = 10000000m,
                    DocumentType = "Invoice",
                    DeduplicationHash = "hash1"
                }
            };

            var candidate = new HouseholdRevenueEntry
            {
                HouseholdProfileId = 1,
                TransactionDate = new DateTime(2026, 5, 2),
                DocumentNo = "HD02",
                GrossRevenue = 10000000m,
                DocumentType = "Invoice",
                DeduplicationHash = "hash2"
            };

            bool isDup = _revenueEngine.IsDuplicateEntry(candidate, existing);
            Assert.False(isDup);
        }

        #endregion

        #region 4. EXPENSE 5-STATE LIFECYCLE TESTS

        [Fact]
        public void ExpenseLifecycle_ValidSmallCashExpense_IsQualified()
        {
            var exp = new HouseholdExpenseItem
            {
                Amount = 5000000m,
                PaymentMethod = "Cash",
                HasNonCashPaymentProof = false,
                InvoiceNumber = "00129",
                SellerTaxCode = "0100109106"
            };

            var res = _expenseEngine.VerifyExpense(exp);
            Assert.True(res.IsEligibleForApproval);
            Assert.Equal("Qualified", res.RecommendedStatus);
        }

        [Fact]
        public void ExpenseLifecycle_Over20M_PaidInCash_IsUnqualified()
        {
            var exp = new HouseholdExpenseItem
            {
                Amount = 25000000m,
                PaymentMethod = "Cash",
                HasNonCashPaymentProof = false,
                InvoiceNumber = "00130",
                SellerTaxCode = "0100109106"
            };

            var res = _expenseEngine.VerifyExpense(exp);
            Assert.False(res.IsEligibleForApproval);
            Assert.Equal("Unqualified", res.RecommendedStatus);
            Assert.Contains(res.ValidationErrors, e => e.Contains("20 triệu"));
        }

        [Fact]
        public void ExpenseLifecycle_Over20M_WithBankProof_IsQualified()
        {
            var exp = new HouseholdExpenseItem
            {
                Amount = 25000000m,
                PaymentMethod = "BankTransfer",
                HasNonCashPaymentProof = true,
                InvoiceNumber = "00131",
                SellerTaxCode = "0100109106"
            };

            var res = _expenseEngine.VerifyExpense(exp);
            Assert.True(res.IsEligibleForApproval);
            Assert.Equal("Qualified", res.RecommendedStatus);
        }

        [Fact]
        public void ExpenseLifecycle_MissingInvoiceDetails_NeedsSupplement()
        {
            var exp = new HouseholdExpenseItem
            {
                Amount = 8000000m,
                PaymentMethod = "BankTransfer",
                HasNonCashPaymentProof = true,
                InvoiceNumber = "", // Thiếu hóa đơn
                SellerTaxCode = ""
            };

            var res = _expenseEngine.VerifyExpense(exp);
            Assert.False(res.IsEligibleForApproval);
            Assert.Equal("NeedsSupplement", res.RecommendedStatus);
        }

        [Fact]
        public void ExpenseLifecycle_TransitionState_AuditsReviewerAndReason()
        {
            var exp = new HouseholdExpenseItem
            {
                VerificationStatus = "PendingVerification"
            };

            _expenseEngine.TransitionState(exp, "Approved", "Đã đối chiếu hóa đơn điện tử hợp lệ", "Kế toán Mai");

            Assert.Equal("Approved", exp.VerificationStatus);
            Assert.Equal("Kế toán Mai", exp.ReviewedBy);
            Assert.NotNull(exp.ReviewedAt);
            Assert.Contains("Approved", exp.ReviewerNote);
        }

        [Fact]
        public void ExpenseLifecycle_OnlyApprovedExpensesAreDeductedInPIT()
        {
            var exps = new List<HouseholdExpenseItem>
            {
                new() { Amount = 100000000m, VerificationStatus = "Approved" },
                new() { Amount = 50000000m, VerificationStatus = "Qualified" }, // Chưa approve
                new() { Amount = 30000000m, VerificationStatus = "PendingVerification" },
                new() { Amount = 20000000m, VerificationStatus = "Unqualified" }
            };

            var summary = _expenseEngine.SummarizeExpenses(exps);
            Assert.Equal(100000000m, summary.ApprovedExpenses);
            Assert.Equal(50000000m, summary.QualifiedExpenses);
            Assert.Equal(30000000m, summary.PendingExpenses);
            Assert.Equal(20000000m, summary.UnqualifiedExpenses);
            Assert.Equal(200000000m, summary.TotalExpenseAmount);
        }

        #endregion

        #region 5. VAT ENGINE TESTS (Thông tư 40/2021/TT-BTC & Thông tư 152/2025/TT-BTC)

        [Fact]
        public void VatEngine_DistributionGoods_1Percent()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { IndustryCode = "PP_HANGHOA", TaxableRevenue = 100000000m }
            };

            var res = _vatEngine.CalculateVat(revs, GetSampleVatRates());
            Assert.Equal(1000000m, res.TotalVatPayable); // 1% của 100tr = 1tr
        }

        [Fact]
        public void VatEngine_ServicesWithoutMaterials_5Percent()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { IndustryCode = "DICHVU_XAYDUNG_KHONGBAOTHAU", TaxableRevenue = 200000000m }
            };

            var res = _vatEngine.CalculateVat(revs, GetSampleVatRates());
            Assert.Equal(10000000m, res.TotalVatPayable); // 5% của 200tr = 10tr
        }

        [Fact]
        public void VatEngine_Manufacturing_3Percent()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { IndustryCode = "SANXUAT_VANTAI_BAOTHAU", TaxableRevenue = 300000000m }
            };

            var res = _vatEngine.CalculateVat(revs, GetSampleVatRates());
            Assert.Equal(9000000m, res.TotalVatPayable); // 3% của 300tr = 9tr
        }

        [Fact]
        public void VatEngine_DeductsWithheldTaxByThirdParty()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                new()
                {
                    IndustryCode = "PP_HANGHOA",
                    TaxableRevenue = 500000000m,
                    IsThirdPartyWithheld = true,
                    WithheldVatAmount = 3000000m
                }
            };

            var res = _vatEngine.CalculateVat(revs, GetSampleVatRates());
            Assert.Equal(5000000m, res.TotalVatPayable); // 1% = 5tr
            Assert.Equal(3000000m, res.TotalWithheldVat);
            Assert.Equal(2000000m, res.RemainingVatToPay); // Còn phải nộp: 2tr
        }

        [Fact]
        public void VatEngine_ExemptHousehold_ReturnsZeroVat()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { IndustryCode = "PP_HANGHOA", GrossRevenue = 400000000m, TaxableRevenue = 400000000m }
            };

            var res = _vatEngine.CalculateVat(revs, GetSampleVatRates(), isExempt: true);
            Assert.Equal(0m, res.TotalVatPayable);
            Assert.Equal(0m, res.RemainingVatToPay);
        }

        #endregion

        #region 6. PIT ENGINE TESTS (2 Phương pháp & Ngưỡng trừ không trùng)

        [Fact]
        public void PitEngine_Method1_Allocates500MExemptionNonOverlapping()
        {
            // Doanh thu Dịch vụ (thuế suất 2%): 600tr
            // Doanh thu Bán lẻ (thuế suất 0.5%): 400tr
            // Tổng: 1 tỷ. Mức trừ 500tr được ưu tiên trừ vào ngành thuế suất cao nhất (Dịch vụ)
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { IndustryCode = "DICHVU_XAYDUNG_KHONGBAOTHAU", GrossRevenue = 600000000m, TaxableRevenue = 600000000m, PitRate = 2.0m },
                new() { IndustryCode = "PP_HANGHOA", GrossRevenue = 400000000m, TaxableRevenue = 400000000m, PitRate = 0.5m }
            };

            var res = _pitEngine.CalculatePitByRevenueMethod(revs, GetSamplePitRates(), 500000000m, 0m);

            // Dịch vụ 600tr trừ 500tr còn 100tr * 2% = 2.000.000 đ
            // Bán lẻ 400tr * 0.5% = 2.000.000 đ
            // Tổng thuế TNCN = 4.000.000 đ
            Assert.Equal(500000000m, res.ExemptionDeductionUsed);
            Assert.Equal(4000000m, res.TotalPitPayable);
        }

        [Fact]
        public void PitEngine_Method2_NetIncome_15Percent()
        {
            decimal revenue = 2000000000m; // 2 tỷ
            decimal approvedExpenses = 1200000000m; // 1.2 tỷ
            // Thu nhập tính thuế = 800tr * 15% = 120.000.000 đ

            var res = _pitEngine.CalculatePitByNetIncomeMethod(revenue, approvedExpenses, 15m);
            Assert.Equal(800000000m, res.NetTaxableIncome);
            Assert.Equal(120000000m, res.TotalPitPayable);
        }

        [Fact]
        public void PitEngine_Method3_NetIncome_17Percent_Over3Billion()
        {
            decimal revenue = 5000000000m; // 5 tỷ
            decimal approvedExpenses = 3000000000m; // 3 tỷ
            // Thu nhập tính thuế = 2 tỷ * 17% = 340.000.000 đ

            var res = _pitEngine.CalculatePitByNetIncomeMethod(revenue, approvedExpenses, 17m);
            Assert.Equal(2000000000m, res.NetTaxableIncome);
            Assert.Equal(340000000m, res.TotalPitPayable);
        }

        [Fact]
        public void PitEngine_Method4_NetIncome_20Percent_Over50Billion()
        {
            decimal revenue = 60000000000m; // 60 tỷ
            decimal approvedExpenses = 50000000000m; // 50 tỷ
            // Thu nhập tính thuế = 10 tỷ * 20% = 2.000.000.000 đ

            var res = _pitEngine.CalculatePitByNetIncomeMethod(revenue, approvedExpenses, 20m);
            Assert.Equal(10000000000m, res.NetTaxableIncome);
            Assert.Equal(2000000000m, res.TotalPitPayable);
        }

        [Fact]
        public void PitEngine_ExpensesExceedRevenue_ZeroPitPayable()
        {
            decimal revenue = 1000000000m;
            decimal approvedExpenses = 1500000000m; // Chi phí lớn hơn doanh thu (lỗ)

            var res = _pitEngine.CalculatePitByNetIncomeMethod(revenue, approvedExpenses, 15m);
            Assert.Equal(0m, res.NetTaxableIncome);
            Assert.Equal(0m, res.TotalPitPayable);
        }

        #endregion

        #region 7. INVENTORY ENGINE TESTS (Sổ S2d Thông tư 152/2025/TT-BTC)

        [Fact]
        public void InventoryEngine_CalculatesOpeningImportExportClosingAccurately()
        {
            var item = new HouseholdInventoryItem
            {
                Id = 1,
                ItemCode = "SP01",
                ItemName = "Sản phẩm A",
                Unit = "Hộp",
                OpeningQuantity = 10,
                OpeningValue = 1000000m
            };

            var txs = new List<HouseholdInventoryTransaction>
            {
                // Nhập 50 cái, trị giá 5.000.000 đ
                new() { InventoryItemId = 1, TransactionType = "Import", Quantity = 50, TotalAmount = 5000000m, TransactionDate = new DateTime(2026, 2, 1) },
                // Xuất 20 cái, trị giá 2.000.000 đ
                new() { InventoryItemId = 1, TransactionType = "Export", Quantity = 20, TotalAmount = 2000000m, TransactionDate = new DateTime(2026, 2, 10) }
            };

            var res = _inventoryEngine.CalculateItemMovement(item, txs, new DateTime(2026, 1, 1), new DateTime(2026, 3, 31));

            Assert.Equal(10, res.OpeningQuantity);
            Assert.Equal(1000000m, res.OpeningValue);
            Assert.Equal(50, res.TotalImportQuantity);
            Assert.Equal(5000000m, res.TotalImportValue);
            Assert.Equal(20, res.TotalExportQuantity);
            Assert.Equal(2000000m, res.TotalExportValue);
            Assert.Equal(40, res.ClosingQuantity); // 10 + 50 - 20 = 40
            Assert.Equal(4000000m, res.ClosingValue); // 1tr + 5tr - 2tr = 4tr
        }

        #endregion

        #region 8. ACCOUNTING ENGINE TESTS (7 Sổ kế toán Thông tư 152/2025/TT-BTC)

        [Fact]
        public void AccountingEngine_GeneratesS1aLedger_Successfully()
        {
            var profile = new HouseholdBusinessProfile { OwnerName = "Nguyễn Văn A" };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TransactionDate = new DateTime(2026, 1, 15), DocumentNo = "0001", GrossRevenue = 50000000m, TaxableRevenue = 50000000m }
            };

            var book = _accountingEngine.BuildLedgerBook("S1a-HKD", profile, revs, new List<HouseholdExpenseItem>(), new List<HouseholdInventoryItem>(), new List<HouseholdInventoryTransaction>(), new DateTime(2026, 1, 1), new DateTime(2026, 3, 31));

            Assert.Equal("S1a-HKD", book.LedgerCode);
            Assert.Single(book.Rows);
            Assert.Equal(50000000m, book.TotalDebitInPeriod);
        }

        [Fact]
        public void AccountingEngine_GeneratesS2cLedger_MergedRevenueAndExpenses()
        {
            var profile = new HouseholdBusinessProfile { OwnerName = "Trần Thị B" };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TransactionDate = new DateTime(2026, 1, 10), DocumentNo = "INV01", TaxableRevenue = 100000000m }
            };
            var exps = new List<HouseholdExpenseItem>
            {
                new() { ExpenseDate = new DateTime(2026, 1, 15), Amount = 40000000m, VerificationStatus = "Approved" }
            };

            var book = _accountingEngine.BuildLedgerBook("S2c-HKD", profile, revs, exps, new List<HouseholdInventoryItem>(), new List<HouseholdInventoryTransaction>(), new DateTime(2026, 1, 1), new DateTime(2026, 3, 31));

            Assert.Equal("S2c-HKD", book.LedgerCode);
            Assert.Equal(2, book.Rows.Count);
            Assert.Equal(100000000m, book.TotalDebitInPeriod);
            Assert.Equal(40000000m, book.TotalCreditInPeriod);
            Assert.Equal(60000000m, book.TotalClosingBalance);
        }

        [Fact]
        public void AccountingEngine_GeneratesS2eCashAndBankLedger()
        {
            var profile = new HouseholdBusinessProfile { OwnerName = "Lê Văn C" };
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { TransactionDate = new DateTime(2026, 2, 1), DocumentType = "BankStatement", GrossRevenue = 80000000m }
            };
            var exps = new List<HouseholdExpenseItem>
            {
                new() { ExpenseDate = new DateTime(2026, 2, 5), PaymentMethod = "Cash", Amount = 15000000m, VerificationStatus = "Approved" }
            };

            var book = _accountingEngine.BuildLedgerBook("S2e-HKD", profile, revs, exps, new List<HouseholdInventoryItem>(), new List<HouseholdInventoryTransaction>(), new DateTime(2026, 1, 1), new DateTime(2026, 3, 31));

            Assert.Equal("S2e-HKD", book.LedgerCode);
            Assert.Equal(2, book.Rows.Count);
            Assert.Equal(80000000m, book.TotalDebitInPeriod);
            Assert.Equal(15000000m, book.TotalCreditInPeriod);
            Assert.Equal(65000000m, book.TotalClosingBalance);
        }

        #endregion

        #region 9. DECLARATION & XML SUBMISSION TESTS

        [Fact]
        public void DeclarationEngine_BuildsQuarterly01CNKD_Accurately()
        {
            var profile = new HouseholdBusinessProfile
            {
                OwnerName = "Võ Văn D",
                SelectedGroup = "Nhom2",
                SelectedMethod = "PP1_TyLe"
            };

            var revs = new List<HouseholdRevenueEntry>
            {
                new() { IndustryCode = "PP_HANGHOA", GrossRevenue = 800000000m, TaxableRevenue = 800000000m, VatRate = 1.0m, PitRate = 0.5m }
            };

            var dec = new HouseholdDeclarationEngine(_vatEngine, _pitEngine, _classificationEngine);
            var model = dec.BuildDeclaration(profile, revs, new List<HouseholdExpenseItem>(), "01/CNKD", "Quarter", 1, 2026, GetSampleVatRates(), GetSamplePitRates());

            Assert.Equal("01/CNKD", model.FormCode);
            Assert.Equal(800000000m, model.TotalGrossRevenue);
            Assert.Equal(8000000m, model.TotalVatPayable); // 1% = 8tr
        }

        [Fact]
        public void SubmissionEngine_GeneratesValidXmlDocument()
        {
            var model = new HouseholdDeclarationModel
            {
                FormCode = "01/CNKD",
                TaxCode = "0317668491",
                HouseholdName = "HỘ KINH DOANH AN KHANG",
                TaxAuthority = "Chi cục Thuế Quận 5",
                Year = 2026,
                PeriodNumber = 1,
                TotalGrossRevenue = 600000000m,
                TotalTaxableRevenue = 600000000m,
                TotalVatPayable = 6000000m,
                TotalPitPayable = 3000000m
            };

            string xml = _submissionEngine.GenerateDeclarationXml(model);

            Assert.Contains("<HSoThueDTu>", xml);
            Assert.Contains("<MaTKhai>01/CNKD</MaTKhai>", xml);
            Assert.Contains("<MST>0317668491</MST>", xml);
            Assert.Contains("<TongDoanhThuGop>600000000</TongDoanhThuGop>", xml);

            bool isValid = _submissionEngine.ValidateXmlStructure(xml, out string err);
            Assert.True(isValid, err);
        }

        [Fact]
        public void SubmissionEngine_SubmitsSuccessfully_ReturnsReferenceCode()
        {
            var model = new HouseholdDeclarationModel
            {
                FormCode = "01/CNKD",
                TaxCode = "0317668491",
                TaxAuthority = "Chi cục Thuế Quận 5",
                Year = 2026,
                PeriodNumber = 1
            };

            string xml = _submissionEngine.GenerateDeclarationXml(model);
            var subRes = _submissionEngine.SubmitDeclaration(xml, model.TaxCode, model.TaxAuthority);

            Assert.True(subRes.IsSuccess);
            Assert.StartsWith("TCT-", subRes.ReferenceCode);
            Assert.StartsWith("TB-", subRes.ReceiptNumber);
        }

        [Fact]
        public void SubmissionEngine_RejectsInvalidXml()
        {
            string invalidXml = "<InvalidXmlRoot>Missing required tags</InvalidXmlRoot>";
            var subRes = _submissionEngine.SubmitDeclaration(invalidXml, "0317668491", "Chi cục Thuế Quận 5");

            Assert.False(subRes.IsSuccess);
            Assert.Contains("không đúng chuẩn", subRes.Message);
        }

        #endregion

        #region 10. ADVANCED RULES & STABILITY & SPECIAL OBLIGATION TESTS

        [Fact]
        public void SpecialObligations_ECommerceSeller_ActivatesComplianceWarning()
        {
            var profile = new HouseholdBusinessProfile
            {
                HasECommerce = true,
                DeductionThresholdAnnual = 500000000m
            };

            var res = _classificationEngine.ClassifyHousehold(profile, new List<HouseholdRevenueEntry>(), new DateTime(2026, 1, 1));
            Assert.Contains(res.SpecialObligations, o => o.Contains("TMĐT"));
        }

        [Fact]
        public void SpecialObligations_CeasedBusiness_SuppressesDeclaration()
        {
            var profile = new HouseholdBusinessProfile
            {
                BusinessStatus = "TemporarilyCeased",
                DeductionThresholdAnnual = 500000000m
            };

            var res = _classificationEngine.ClassifyHousehold(profile, new List<HouseholdRevenueEntry>(), new DateTime(2026, 1, 1));
            Assert.Contains(res.SpecialObligations, o => o.Contains("tạm ngừng"));
        }

        [Fact]
        public void SpecialObligations_ThirdPartyWithholding_PromptsCreditProof()
        {
            var profile = new HouseholdBusinessProfile
            {
                HasThirdPartyWithholding = true,
                DeductionThresholdAnnual = 500000000m
            };

            var res = _classificationEngine.ClassifyHousehold(profile, new List<HouseholdRevenueEntry>(), new DateTime(2026, 1, 1));
            Assert.Contains(res.SpecialObligations, o => o.Contains("khấu trừ"));
        }

        [Fact]
        public void SpecialObligations_OtherTaxes_RequiresS3aLedger()
        {
            var profile = new HouseholdBusinessProfile
            {
                HasOtherTaxes = true,
                DeductionThresholdAnnual = 500000000m
            };

            var res = _classificationEngine.ClassifyHousehold(profile, new List<HouseholdRevenueEntry>(), new DateTime(2026, 1, 1));
            Assert.Contains("S3a-HKD", res.RequiredLedgerCodes);
        }

        [Fact]
        public void MethodStability_WithinTwoYears_LocksMethodChange()
        {
            var profile = new HouseholdBusinessProfile
            {
                MethodEffectiveFrom = new DateTime(2026, 1, 1),
                MethodStabilityYears = 2
            };

            var res = _classificationEngine.ClassifyHousehold(profile, new List<HouseholdRevenueEntry>(), new DateTime(2026, 6, 1));
            Assert.True(res.IsMethodLockedByStabilityRule);
            Assert.Equal(2, res.RemainingStabilityYears);
        }

        [Fact]
        public void MethodStability_AfterTwoYears_AllowsMethodChange()
        {
            var profile = new HouseholdBusinessProfile
            {
                MethodEffectiveFrom = new DateTime(2024, 1, 1),
                MethodStabilityYears = 2
            };

            var res = _classificationEngine.ClassifyHousehold(profile, new List<HouseholdRevenueEntry>(), new DateTime(2026, 1, 1));
            Assert.False(res.IsMethodLockedByStabilityRule);
        }

        [Fact]
        public void MixedIndustries_ComputesThreeIndustriesSimultaneously()
        {
            var revs = new List<HouseholdRevenueEntry>
            {
                new() { IndustryCode = "PP_HANGHOA", TaxableRevenue = 100000000m },             // 1% VAT = 1tr
                new() { IndustryCode = "DICHVU_XAYDUNG_KHONGBAOTHAU", TaxableRevenue = 50000000m }, // 5% VAT = 2.5tr
                new() { IndustryCode = "SANXUAT_VANTAI_BAOTHAU", TaxableRevenue = 200000000m }    // 3% VAT = 6tr
            };

            var res = _vatEngine.CalculateVat(revs, GetSampleVatRates());
            Assert.Equal(350000000m, res.TotalTaxableRevenue);
            Assert.Equal(9500000m, res.TotalVatPayable); // 1tr + 2.5tr + 6tr = 9.5tr
            Assert.Equal(3, res.IndustryBreakdowns.Count);
        }

        [Fact]
        public void AntiDuplicate_DifferentDates_SameAmount_IsAllowed()
        {
            var existing = new List<HouseholdRevenueEntry>
            {
                new() { HouseholdProfileId = 1, TransactionDate = new DateTime(2026, 1, 1), DocumentNo = "BILL01", GrossRevenue = 2000000m, DocumentType = "POS" }
            };

            var candidate = new HouseholdRevenueEntry
            {
                HouseholdProfileId = 1,
                TransactionDate = new DateTime(2026, 1, 2), // Ngày khác
                DocumentNo = "BILL01",
                GrossRevenue = 2000000m,
                DocumentType = "POS"
            };

            Assert.False(_revenueEngine.IsDuplicateEntry(candidate, existing));
        }

        [Fact]
        public void XmlSubmission_EscapesSpecialCharactersProperly()
        {
            var model = new HouseholdDeclarationModel
            {
                FormCode = "01/CNKD",
                TaxCode = "0317668491",
                HouseholdName = "CỬA HÀNG A & B <CÔNG NGHỆ>",
                TaxAuthority = "Chi cục Thuế Quận 1",
                Year = 2026,
                PeriodNumber = 1
            };

            string xml = _submissionEngine.GenerateDeclarationXml(model);
            Assert.Contains("CỬA HÀNG A &amp; B &lt;CÔNG NGHỆ&gt;", xml);
            Assert.True(_submissionEngine.ValidateXmlStructure(xml, out _));
        }

        [Fact]
        public void DeclarationEngine_ZeroRevenueQuarter_GeneratesZeroTaxCorrectly()
        {
            var profile = new HouseholdBusinessProfile
            {
                OwnerName = "Hoàng Văn E",
                SelectedGroup = "Nhom1",
                SelectedMethod = "MienThue"
            };

            var dec = new HouseholdDeclarationEngine(_vatEngine, _pitEngine, _classificationEngine);
            var model = dec.BuildDeclaration(profile, new List<HouseholdRevenueEntry>(), new List<HouseholdExpenseItem>(), "01/CNKD", "Quarter", 1, 2026, GetSampleVatRates(), GetSamplePitRates());

            Assert.Equal(0m, model.TotalGrossRevenue);
            Assert.Equal(0m, model.TotalVatPayable);
            Assert.Equal(0m, model.TotalPitPayable);
            Assert.Equal(0m, model.RemainingVatToPay);
        }

        #endregion
    }
}
