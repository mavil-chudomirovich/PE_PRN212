using BLL.Abtraction;
using DAL.Abtraction;
using DAL.Entities;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class ResearchProjectService : IResearchProjectService
    {
        private readonly IResearchProjectRepository _repo;
        public ResearchProjectService()
        {
            _repo = new ResearchProjectRepository();
        }
        public async Task<IEnumerable<ResearchProject>> GetAllAsync()
        {
            return await _repo.GetAllAsync() ?? [];
        }


        public async Task<IEnumerable<ResearchProject>> SearchAsync(string key)
        {
            return await _repo.SearchAsync(key) ?? [];
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }

        public async Task AddAsync(string? leadResearcherId, string? projectTile, string? researchField,
           string? startDate, string? endDate, string? budget)
        {
            if (string.IsNullOrEmpty(leadResearcherId) || string.IsNullOrEmpty(projectTile) ||
                string.IsNullOrEmpty(researchField) || string.IsNullOrEmpty(startDate) ||
                string.IsNullOrEmpty(endDate) || string.IsNullOrEmpty(budget))
            {
                throw new ArgumentException("All fields are required.");
            }

            if (!DateOnly.TryParse(startDate, out var parsedStartDate))
                throw new ArgumentException("Invalid start date format.");

            if (!DateOnly.TryParse(endDate, out var parsedEndDate))
                throw new ArgumentException("Invalid end date format.");
            if(parsedStartDate > parsedEndDate)
            {
                throw new ArgumentException("Start date must be earlier than end date");
            }
            if (!decimal.TryParse(budget, out var parsedBudget))
                throw new ArgumentException("Invalid budget format.");

            if (parsedBudget < 0)
                throw new ArgumentException("Budget must be greater or equal zero");

            if (!IsValidTitle(projectTile))
                throw new ArgumentException("Invalid project title format.");

            if (!int.TryParse(leadResearcherId, out var parsedLeadResearcherId))
                throw new ArgumentException("Invalid researcher ID format.");

            var researchProjects = await _repo.GetAllAsync();

            var researchProject = new ResearchProject
            {
                ProjectId = researchProjects.Any() ? researchProjects.Max(mt => mt.ProjectId) + 1 : 1,
                ProjectTitle = projectTile,
                ResearchField = researchField,
                StartDate = parsedStartDate,
                EndDate = parsedEndDate,
                LeadResearcherId = parsedLeadResearcherId,
                Budget = parsedBudget
            };

            await _repo.AddAsync(researchProject);
        }

        public async Task UpdateAsync(string id, string? leadResearcherId, string? projectTile, string? researchField,
           string? startDate, string? endDate, string? budget)
        {
            if (string.IsNullOrEmpty(leadResearcherId) || string.IsNullOrEmpty(projectTile) ||
                string.IsNullOrEmpty(researchField) || string.IsNullOrEmpty(startDate) ||
                string.IsNullOrEmpty(endDate) || string.IsNullOrEmpty(budget))
            {
                throw new ArgumentException("All fields are required.");
            }

            if (!DateOnly.TryParse(startDate, out var parsedStartDate))
                throw new ArgumentException("Invalid start date format.");

            if (!DateOnly.TryParse(endDate, out var parsedEndDate))
                throw new ArgumentException("Invalid end date format.");
            if (parsedStartDate > parsedEndDate)
            {
                throw new ArgumentException("Start date must be earlier than end date");
            }
            if (!decimal.TryParse(budget, out var parsedBudget))
                throw new ArgumentException("Invalid budget format.");

            if (parsedBudget < 0)
                throw new ArgumentException("Budget must be greater or equal zero");

            if (!IsValidTitle(projectTile))
                throw new ArgumentException("Invalid project title format.");

            if (!int.TryParse(leadResearcherId, out var parsedLeadResearcherId))
                throw new ArgumentException("Invalid researcher ID format.");
            if (!int.TryParse(id, out var parsedId))
                throw new ArgumentException("Invalid Project ID format.");

            var researchProject = new ResearchProject
            {
                ProjectId = parsedId,
                ProjectTitle = projectTile,
                ResearchField = researchField,
                StartDate = parsedStartDate,
                EndDate = parsedEndDate,
                LeadResearcherId = parsedLeadResearcherId,
                Budget = parsedBudget
            };

            await _repo.UpdateAsync(researchProject);
        }
        private bool IsValidTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return false;

            if (title.Length < 5 || title.Length > 100)
                return false;

            if (Regex.IsMatch(title, @"[$%^@]"))
                return false;

            string[] words = title.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                char first = word[0];
                if (!char.IsUpper(first) && (first < '1' || first > '9'))
                    return false;
            }

            return true;
        }

    }
}
