using InvoiceManager.Models.Entities;
using InvoiceManager.Models.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InvoiceManager.Services.Household
{
    public interface IHouseholdBusinessService
    {
        Task<HouseholdConfigCatalogViewModel> GetCatalogAsync();
        HouseholdGroupRecommendation RecommendGroup(decimal estimatedRevenue, decimal previousRevenue);
        Task<TaxAccount> CreateHouseholdBusinessAsync(HouseholdCreationRequest req, string userId);
        Task<HouseholdSummaryViewModel> BuildSummaryAsync(HouseholdCreationRequest req);
        Task<bool> ChangeHouseholdGroupAsync(ChangeHouseholdGroupRequest req, string userId);
        string SuggestTaxAuthorityByAddress(string address);
        Task<IReadOnlyList<LedgerAssignmentConfig>> GetLedgersForGroupAndMethodAsync(string groupCode, string methodCode, bool hasOtherTaxes);
    }
}

